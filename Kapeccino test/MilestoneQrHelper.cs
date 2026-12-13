using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Kapeccino_test
{
    public sealed class CustomerMilestoneInfo
    {
        public string CustomerId { get; set; } = string.Empty;
        public string CustomerName { get; set; } = "Guest";
        public int Stamps { get; set; }
        public string MilestoneUrl { get; set; } = string.Empty;
        public string QrImageUrl { get; set; } = string.Empty;
        public bool IsLiveFromSupabase { get; set; }
        public string StatusText { get; set; } = "Fallback";
    }

    public sealed class MilestoneQrHelper : IDisposable
    {
        private const string SupabaseRestUrl = "https://jkctezlaiqcwaasjrxcb.supabase.co/rest/v1/customers";
        private const string PublishableKey = "sb_publishable_mg6eW5bU3F-hQAR9Y2hNUA_9gkwu8Ix";

        private readonly HttpClient _httpClient;
        private readonly bool _ownsHttpClient;

        public string MilestoneBaseUrl { get; set; }
        public int QrSizePixels { get; set; } = 220;

        public MilestoneQrHelper(string milestoneBaseUrl, HttpClient? sharedHttpClient = null)
        {
            MilestoneBaseUrl = milestoneBaseUrl ?? string.Empty;
            _ownsHttpClient = sharedHttpClient == null;
            _httpClient = sharedHttpClient ?? new HttpClient();

            if (!_httpClient.DefaultRequestHeaders.Contains("apikey"))
            {
                _httpClient.DefaultRequestHeaders.Add("apikey", PublishableKey);
            }
        }

        public string BuildMilestoneUrl(string customerId)
        {
            string cleanId = (customerId ?? string.Empty).Trim();
            string baseUrl = (MilestoneBaseUrl ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                return string.Empty;
            }

            if (string.IsNullOrWhiteSpace(cleanId))
            {
                return baseUrl;
            }

            string encodedId = Uri.EscapeDataString(cleanId);
            string separator = baseUrl.Contains("?") ? "&" : "?";
            return $"{baseUrl}{separator}id={encodedId}";
        }

        public string BuildMilestoneUrl(string customerId, int stamps)
        {
            string baseMilestoneUrl = BuildMilestoneUrl(customerId);
            if (string.IsNullOrWhiteSpace(baseMilestoneUrl))
            {
                return string.Empty;
            }

            int safeStamps = ClampStamps(stamps);
            string separator = baseMilestoneUrl.Contains("?") ? "&" : "?";
            return $"{baseMilestoneUrl}{separator}stamps={safeStamps}";
        }

        public string BuildMilestoneUrl(string customerId, int stamps, IEnumerable<int>? claimedSlots)
        {
            string baseMilestoneUrl = BuildMilestoneUrl(customerId, stamps);
            if (string.IsNullOrWhiteSpace(baseMilestoneUrl) || claimedSlots is null)
            {
                return baseMilestoneUrl;
            }

            string claimedCsv = string.Join(",",
                claimedSlots
                    .Where(slot => slot >= 1 && slot <= 20)
                    .Distinct()
                    .OrderBy(slot => slot));

            if (string.IsNullOrWhiteSpace(claimedCsv))
            {
                return baseMilestoneUrl;
            }

            string separator = baseMilestoneUrl.Contains("?") ? "&" : "?";
            return $"{baseMilestoneUrl}{separator}claimed={Uri.EscapeDataString(claimedCsv)}";
        }

        public string BuildQrImageUrl(string milestoneUrl)
        {
            if (string.IsNullOrWhiteSpace(milestoneUrl))
            {
                return string.Empty;
            }

            int size = QrSizePixels < 80 ? 80 : QrSizePixels;
            string encodedTarget = Uri.EscapeDataString(milestoneUrl);
            return $"https://api.qrserver.com/v1/create-qr-code/?size={size}x{size}&data={encodedTarget}";
        }

        public Bitmap GenerateQrBitmap(string milestoneUrl)
        {
            int size = QrSizePixels < 80 ? 80 : QrSizePixels;
            string qrImageUrl = BuildQrImageUrl(milestoneUrl);

            if (!string.IsNullOrWhiteSpace(qrImageUrl))
            {
                try
                {
                    byte[] imageBytes = _httpClient.GetByteArrayAsync(qrImageUrl).GetAwaiter().GetResult();
                    using var ms = new MemoryStream(imageBytes);
                    using var downloaded = Image.FromStream(ms);
                    return new Bitmap(downloaded);
                }
                catch
                {
                    // Fall back to a local placeholder bitmap when offline or unavailable
                }
            }

            var fallback = new Bitmap(size, size);
            using var g = Graphics.FromImage(fallback);
            g.Clear(Color.White);
            using var pen = new Pen(Color.DarkSlateGray, 2);
            g.DrawRectangle(pen, 4, 4, size - 8, size - 8);
            using var font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            using var brush = new SolidBrush(Color.DarkSlateGray);
            var format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            g.DrawString("QR Offline\nCheck URL", font, brush, new RectangleF(8, 8, size - 16, size - 16), format);
            return fallback;
        }

        public async Task<CustomerMilestoneInfo> GetReadOnlyMilestoneAsync(
            string customerId,
            string fallbackName = "Guest",
            int fallbackStamps = 0)
        {
            string cleanId = (customerId ?? string.Empty).Trim();
            int safeFallbackStamps = ClampStamps(fallbackStamps);
            string milestoneUrl = BuildMilestoneUrl(cleanId);
            string qrImageUrl = BuildQrImageUrl(milestoneUrl);

            var result = new CustomerMilestoneInfo
            {
                CustomerId = cleanId,
                CustomerName = string.IsNullOrWhiteSpace(fallbackName) ? "Guest" : fallbackName.Trim(),
                Stamps = safeFallbackStamps,
                MilestoneUrl = milestoneUrl,
                QrImageUrl = qrImageUrl,
                IsLiveFromSupabase = false,
                StatusText = "Fallback"
            };

            if (string.IsNullOrWhiteSpace(cleanId))
            {
                return result;
            }

            try
            {
                string encodedId = Uri.EscapeDataString(cleanId);
                string requestUri = $"{SupabaseRestUrl}?id=eq.{encodedId}&select=id,name,stamps";

                using (var request = new HttpRequestMessage(HttpMethod.Get, requestUri))
                {
                    request.Headers.Add("Authorization", $"Bearer {PublishableKey}");

                    using (HttpResponseMessage response = await _httpClient.SendAsync(request).ConfigureAwait(false))
                    {
                        if (!response.IsSuccessStatusCode)
                        {
                            return result;
                        }

                        string json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                        if (string.IsNullOrWhiteSpace(json) || json.Trim() == "[]")
                        {
                            result.StatusText = "Not in Supabase (Fallback)";
                            return result;
                        }

                        string? parsedName = ExtractJsonString(json, "name");
                        int? parsedStamps = ExtractJsonInt(json, "stamps");

                        if (!string.IsNullOrWhiteSpace(parsedName))
                        {
                            result.CustomerName = parsedName;
                        }

                        if (parsedStamps.HasValue)
                        {
                            result.Stamps = ClampStamps(parsedStamps.Value);
                        }

                        result.IsLiveFromSupabase = true;
                        result.StatusText = "Live Supabase";
                        return result;
                    }
                }
            }
            catch
            {
                result.StatusText = "Offline / Fallback";
                return result;
            }
        }

        private static int ClampStamps(int stamps)
        {
            if (stamps < 0) return 0;
            if (stamps > 20) return 20;
            return stamps;
        }

        private static string? ExtractJsonString(string json, string propertyName)
        {
            Match match = Regex.Match(json, $"\"{Regex.Escape(propertyName)}\"\\s*:\\s*\"((?:\\\\.|[^\"\\\\])*)\"");
            if (!match.Success)
            {
                return null;
            }

            return Regex.Unescape(match.Groups[1].Value);
        }

        private static int? ExtractJsonInt(string json, string propertyName)
        {
            Match match = Regex.Match(json, $"\"{Regex.Escape(propertyName)}\"\\s*:\\s*(-?\\d+)");
            if (!match.Success)
            {
                return null;
            }

            if (int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
            {
                return value;
            }

            return null;
        }

        public void Dispose()
        {
            if (_ownsHttpClient)
            {
                _httpClient.Dispose();
            }
        }
    }
}