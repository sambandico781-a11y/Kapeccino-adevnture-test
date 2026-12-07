using System;
using System.Collections.Generic;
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
}

public sealed class SupabaseCustomerSync : IDisposable
{
    private const string RestBaseUrl = "https://jkctezlaiqcwaasjrxcb.supabase.co/rest/v1";
    private const string PublishableKey = "sb_publishable_mg6eW5bU3F-hQAR9Y2hNUA_9gkwu8Ix";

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
        string url = $"{RestBaseUrl}/customers?id=eq.{Uri.EscapeDataString(cleanId)}&select=id,name,stamps";
        using HttpResponseMessage resp = await _http.GetAsync(url);
        if (!resp.IsSuccessStatusCode)
        {
            return null;
        }

        string json = await resp.Content.ReadAsStringAsync();
        List<SupabaseCustomerRow>? rows = JsonSerializer.Deserialize<List<SupabaseCustomerRow>>(json);
        return rows is { Count: > 0 } ? rows[0] : null;
    }

    public async Task<(bool Ok, string Error)> UpsertCustomerAsync(string id, string name, int stamps)
    {
        string cleanId = id.Trim();
        string url = $"{RestBaseUrl}/customers?on_conflict=id";

        var payload = new[]
        {
            new SupabaseCustomerRow
            {
                Id = cleanId,
                Name = name.Trim(),
                Stamps = Math.Clamp(stamps, 0, 20)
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

    public async Task<(bool Ok, string Error)> UpdateStampsAsync(string id, int stamps)
    {
        string cleanId = id.Trim();
        string clamped = Math.Clamp(stamps, 0, 20).ToString();
        string url = $"{RestBaseUrl}/customers?id=eq.{Uri.EscapeDataString(cleanId)}";

        using var req = new HttpRequestMessage(HttpMethod.Patch, url)
        {
            Content = new StringContent($"{{\"stamps\":{clamped}}}", Encoding.UTF8, "application/json")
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

    public void Dispose() => _http.Dispose();
}