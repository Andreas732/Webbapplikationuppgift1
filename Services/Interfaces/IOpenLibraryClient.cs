namespace BookApi.Services.Interfaces;

public record OpenLibraryBook(string? title, int? publish_date_year, string? publishers, string[]? authors);

public interface IOpenLibraryClient
{
    Task<(string? Title, int? Year, string[] Authors, string? Publisher)> GetByIsbnAsync(string isbn);
}