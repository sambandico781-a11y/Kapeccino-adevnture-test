using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Kapeccino_test;

public sealed class SupabaseCustomerRow
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("stamps")]
    public int Stamps { get; set; }

    [JsonPropertyName("total_slots")]
    public int? TotalSlots { get; set; }
}

public sealed class SupabaseCustomerSync : IDisposable
{
    private const string RestBaseUrl = "https://jkctezlaiqcwaasjrxcb.supabase.co/rest/v1";
    private const string PublishableKey = "sb_publishable_mg6eW5bU3F-hQAR9Y2hNUA_9gkwu8Ix";
    private const int DefaultSlots = 30;
    private const int MaxSlots = 9999;

    private readonly HttpClient _http;

    public SupabaseCustomerSync()
    {
        _http = new HttpClient();
        _http.DefaultRequestHeaders.Add("apikey", PublishableKey);
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", PublishableKey);
    }

    public async Task<SupabaseCustomerRow?> GetCustomerAsync(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return null;
        }

        string cleanId = id.Trim();
        string url = $"{RestBaseUrl}/customers?id=eq.{Uri.EscapeDataString(cleanId)}&select=id,name,stamps,total_slots";
        using HttpResponseMessage resp = await _http.GetAsync(url);
        if (!resp.IsSuccessStatusCode)
        {
            return null;
        }

        string json = await resp.Content.ReadAsStringAsync();
        List<SupabaseCustomerRow>? rows = JsonSerializer.Deserialize<List<SupabaseCustomerRow>>(json);
        return rows is { Count: > 0 } ? rows[0] : null;
    }

    public async Task<(bool Ok, string Error)> UpsertCustomerAsync(
        string id,
        string name,
        int stamps,
        int totalSlots = DefaultSlots)
    {
        string cleanId = id.Trim();
        int validSlots = Math.Clamp(totalSlots, 1, MaxSlots);
        int clampedStamps = Math.Clamp(stamps, 0, validSlots);
        string url = $"{RestBaseUrl}/customers?on_conflict=id";

        var payload = new[]
        {
            new SupabaseCustomerRow
            {
                Id = cleanId,
                Name = name.Trim(),
                Stamps = clampedStamps,
                TotalSlots = validSlots
            }
        };

        using var req = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
        };
        req.Headers.Add("Prefer", "resolution=merge-duplicates,return=representation");

        using HttpResponseMessage resp = await _http.SendAsync(req);
        if (resp.IsSuccessStatusCode)
        {
            return (true, string.Empty);
        }

        string body = await resp.Content.ReadAsStringAsync();
        return (false, $"HTTP {(int)resp.StatusCode}: {body}");
    }

    public async Task<(bool Ok, string Error)> UpdateStampsAsync(
        string id,
        int stamps,
        int? totalSlots = null)
    {
        string cleanId = id.Trim();
        int maxAllowed = totalSlots.HasValue ? Math.Clamp(totalSlots.Value, 1, MaxSlots) : MaxSlots;
        int clamped = Math.Clamp(stamps, 0, maxAllowed);
        string url = $"{RestBaseUrl}/customers?id=eq.{Uri.EscapeDataString(cleanId)}";

        var bodyObj = new Dictionary<string, int>
        {
            ["stamps"] = clamped
        };
        if (totalSlots.HasValue)
        {
            bodyObj["total_slots"] = maxAllowed;
        }

        using var req = new HttpRequestMessage(HttpMethod.Patch, url)
        {
            Content = new StringContent(JsonSerializer.Serialize(bodyObj), Encoding.UTF8, "application/json")
        };
        req.Headers.Add("Prefer", "return=representation");

        using HttpResponseMessage resp = await _http.SendAsync(req);
        if (resp.IsSuccessStatusCode)
        {
            return (true, string.Empty);
        }

        string body = await resp.Content.ReadAsStringAsync();
        return (false, $"HTTP {(int)resp.StatusCode}: {body}");
    }

    public async Task<(bool Ok, string Error)> UpdateAllCustomersTotalSlotsAsync(int totalSlots)
    {
        int validSlots = Math.Clamp(totalSlots, 1, MaxSlots);
        string url = $"{RestBaseUrl}/customers?id=not.is.null";

        using var req = new HttpRequestMessage(HttpMethod.Patch, url)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new { total_slots = validSlots }),
                Encoding.UTF8,
                "application/json")
        };
        req.Headers.Add("Prefer", "return=minimal");

        using HttpResponseMessage resp = await _http.SendAsync(req);
        if (resp.IsSuccessStatusCode)
        {
            return (true, string.Empty);
        }

        string body = await resp.Content.ReadAsStringAsync();
        return (false, $"HTTP {(int)resp.StatusCode}: {body}");
    }

    public async Task<(bool Ok, string Error)> ReplaceMilestonesAsync(
        IEnumerable<(int Slot, string BadgeText, string Title)> milestones)
    {
        using var deleteReq = new HttpRequestMessage(HttpMethod.Delete, $"{RestBaseUrl}/milestones?slot=gte.1");
        deleteReq.Headers.Add("Prefer", "return=minimal");
        using HttpResponseMessage deleteResp = await _http.SendAsync(deleteReq);
        if (!deleteResp.IsSuccessStatusCode)
        {
            string delBody = await deleteResp.Content.ReadAsStringAsync();
            return (false, $"HTTP {(int)deleteResp.StatusCode}: {delBody}");
        }

        var rows = milestones
            .Select(m => new
            {
                slot = m.Slot,
                badge_text = m.BadgeText,
                title = m.Title
            })
            .ToList();

        if (rows.Count == 0)
        {
            return (true, string.Empty);
        }

        using var insertReq = new HttpRequestMessage(HttpMethod.Post, $"{RestBaseUrl}/milestones")
        {
            Content = new StringContent(JsonSerializer.Serialize(rows), Encoding.UTF8, "application/json")
        };
        insertReq.Headers.Add("Prefer", "return=minimal");

        using HttpResponseMessage insertResp = await _http.SendAsync(insertReq);
        if (insertResp.IsSuccessStatusCode)
        {
            return (true, string.Empty);
        }

        string insBody = await insertResp.Content.ReadAsStringAsync();
        return (false, $"HTTP {(int)insertResp.StatusCode}: {insBody}");
    }

    public void Dispose() => _http.Dispose();
}