using System.Net.Http.Json;
using System.Text.Json;
using BookApi.Services.Interfaces;

namespace BookApi.Services;

public class OpenLibraryClient : IOpenLibraryClient
{
    private readonly HttpClient _http;
    public OpenLibraryClient(HttpClient http)
    {
        _http = http;
        _http.BaseAddress = new Uri("https://openlibrary.org/");
    }

    public async Task<(string? Title, int? Year, string[] Authors, string? Publisher)> GetByIsbnAsync(string isbn)
    {
        // Using the /isbn/{isbn}.json endpoint (no API key)
        var resp = await _http.GetAsync($"isbn/{isbn}.json");
        if (!resp.IsSuccessStatusCode) return (null, null, Array.Empty<string>(), null);

        using var s = await resp.Content.ReadAsStreamAsync();
        using var doc = await JsonDocument.ParseAsync(s);

        string? title = doc.RootElement.TryGetProperty("title", out var t) ? t.GetString() : null;

        int? year = null;
        if (doc.RootElement.TryGetProperty("publish_date", out var pd))
        {
            var str = pd.GetString();
            if (!string.IsNullOrWhiteSpace(str))
            {
                var y = new string(str!.Where(char.IsDigit).ToArray());
                if (int.TryParse(y.Length >= 4 ? y[^4..] : y, out var yy)) year = yy;
            }
        }

        // Authors are linked; fallback to empty list
        var authors = new List<string>();
        if (doc.RootElement.TryGetProperty("authors", out var authArr) && authArr.ValueKind == JsonValueKind.Array)
        {
            foreach (var a in authArr.EnumerateArray())
            {
                if (a.TryGetProperty("name", out var name)) authors.Add(name.GetString() ?? "");
            }
        }

        string? publisher = null;
        if (doc.RootElement.TryGetProperty("publishers", out var pubs) && pubs.ValueKind == JsonValueKind.Array)
        {
            var first = pubs.EnumerateArray().FirstOrDefault();
            publisher = first.ValueKind == JsonValueKind.String ? first.GetString() :
                        first.TryGetProperty("name", out var pn) ? pn.GetString() : null;
        }

        return (title, year, authors.Where(a => !string.IsNullOrWhiteSpace(a)).ToArray(), publisher);
    }
}