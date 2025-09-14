namespace BookApi.DTOs;

public record BookListQuery(
    string? Filter = null, // e.g. "title:magic" or "publisher:penguin" or "year>2010"
    string? Tag = null,    // e.g. "author:Jansson"
    string? Sort = "asc",  // "asc" | "desc" on Title
    int? Page = null,
    int? PageSize = null
);

public record BookReadDto(
    int Id, string Title, string? Isbn, int? PublishedYear,
    int? PublisherId, string? PublisherName,
    IEnumerable<AuthorMiniDto> Authors);

public record AuthorMiniDto(int Id, string FullName);

public record BookCreateDto(
    string Title,
    string? Isbn,
    int? PublishedYear,
    int? PublisherId,
    IEnumerable<int>? AuthorIds
);

public record BookUpdateDto(
    string Title,
    string? Isbn,
    int? PublishedYear,
    int? PublisherId,
    IEnumerable<int>? AuthorIds
);

public record BookFromIsbnDto(string Isbn);