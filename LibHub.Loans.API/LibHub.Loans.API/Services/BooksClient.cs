using System.Net.Http.Headers;
using System.Text.Json;

namespace LibHub.Loans.API.Services;
public interface IBooksClient
{
    Task<int> AllocateCopyAsync(int bookId);
    Task ReleaseCopyAsync(int copyId);
    Task<string?> GetBookTitleAsync(int bookId);
}
public class BooksClient(HttpClient http, IConfiguration cfg) : IBooksClient
{
    public async Task<int> AllocateCopyAsync(int bookId)
    {
        using var req = new HttpRequestMessage(HttpMethod.Post, $"/api/internal/copies/allocate/{bookId}");
        req.Headers.Add("X-Service-Key", cfg["Services:BooksServiceKey"]);
        using var res = await http.SendAsync(req);
        res.EnsureSuccessStatusCode();
        var json = await res.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(json);
        return doc.RootElement.TryGetProperty("copyId", out var v) ? v.GetInt32() : 0;
    }
    public async Task ReleaseCopyAsync(int copyId)
    {
        using var req = new HttpRequestMessage(HttpMethod.Post, $"/api/internal/copies/release/{copyId}");
        req.Headers.Add("X-Service-Key", cfg["Services:BooksServiceKey"]);
        using var res = await http.SendAsync(req);
        res.EnsureSuccessStatusCode();
    }
    public async Task<string?> GetBookTitleAsync(int bookId)
    {
        using var res = await http.GetAsync($"/api/books/{bookId}");
        if (!res.IsSuccessStatusCode) return null;

        using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return doc.RootElement.TryGetProperty("title", out var t) ? t.GetString() : null;
    }
}
