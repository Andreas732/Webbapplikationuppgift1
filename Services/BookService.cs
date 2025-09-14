using AutoMapper;
using BookApi.DTOs;
using BookApi.Entities;
using BookApi.Repositories;
using BookApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookApi.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _repo;
    private readonly IGenericRepository<Book> _generic;
    private readonly IGenericRepository<Author> _authorRepo;
    private readonly IGenericRepository<Publisher> _publisherRepo;
    private readonly IOpenLibraryClient _ol;
    private readonly IMapper _mapper;

    public BookService(
        IBookRepository repo,
        IGenericRepository<Book> generic,
        IGenericRepository<Author> authorRepo,
        IGenericRepository<Publisher> publisherRepo,
        IOpenLibraryClient ol,
        IMapper mapper)
    {
        _repo = repo;
        _generic = generic;
        _authorRepo = authorRepo;
        _publisherRepo = publisherRepo;
        _ol = ol;
        _mapper = mapper;
    }

    public async Task<(IEnumerable<BookReadDto> Items, int? Total)> GetAllAsync(BookListQuery q)
    {
        var query = _repo.QueryWithIncludes();

        // Tag: author:Name
        if (!string.IsNullOrWhiteSpace(q.Tag) && q.Tag.StartsWith("author:", StringComparison.OrdinalIgnoreCase))
        {
            var name = q.Tag.Substring("author:".Length).Trim();
            query = query.Where(b => b.BookAuthors.Any(ba =>
                (ba.Author.FirstName + " " + ba.Author.LastName).Contains(name)));
        }

        // Filter
        if (!string.IsNullOrWhiteSpace(q.Filter))
        {
            var f = q.Filter;
            if (f.StartsWith("title:", StringComparison.OrdinalIgnoreCase))
            {
                var term = f[6..].Trim();
                query = query.Where(b => b.Title.Contains(term));
            }
            else if (f.StartsWith("publisher:", StringComparison.OrdinalIgnoreCase))
            {
                var term = f[10..].Trim();
                query = query.Where(b => b.Publisher != null && b.Publisher.Name.Contains(term));
            }
            else if (f.StartsWith("year>", StringComparison.OrdinalIgnoreCase) && int.TryParse(f[5..], out var ygt))
                query = query.Where(b => b.PublishedYear != null && b.PublishedYear > ygt);
            else if (f.StartsWith("year<", StringComparison.OrdinalIgnoreCase) && int.TryParse(f[5..], out var ylt))
                query = query.Where(b => b.PublishedYear != null && b.PublishedYear < ylt);
            else if (f.StartsWith("year=", StringComparison.OrdinalIgnoreCase) && int.TryParse(f[5..], out var yeq))
                query = query.Where(b => b.PublishedYear == yeq);
        }

        // Sort on Title
        query = (q.Sort?.Equals("desc", StringComparison.OrdinalIgnoreCase) ?? false)
            ? query.OrderByDescending(b => b.Title)
            : query.OrderBy(b => b.Title);

        int? total = null;
        if (q.Page is not null && q.PageSize is not null && q.Page > 0 && q.PageSize > 0)
        {
            total = await query.CountAsync();
            var skip = (q.Page.Value - 1) * q.PageSize.Value;
            query = query.Skip(skip).Take(q.PageSize.Value);
        }

        var books = await query.ToListAsync();
        var items = books.Select(b => _mapper.Map<BookReadDto>(b)).ToList();

        return (items, total);
    }

    public async Task<BookReadDto?> GetAsync(int id)
    {
        var book = await _repo.QueryWithIncludes().FirstOrDefaultAsync(b => b.Id == id);
        return book is null ? null : _mapper.Map<BookReadDto>(book);
    }

    public async Task<BookReadDto> CreateAsync(BookCreateDto dto)
    {
        var entity = _mapper.Map<Book>(dto);

        entity.BookAuthors.Clear();
        if (dto.AuthorIds != null)
        {
            foreach (var aid in dto.AuthorIds)
                entity.BookAuthors.Add(new BookAuthor { AuthorId = aid, Book = entity });
        }

        await _generic.AddAsync(entity);
        await _generic.SaveChangesAsync();

        return await GetAsync(entity.Id) ?? throw new InvalidOperationException("Book not found after create");
    }

    public async Task<BookReadDto?> UpdateAsync(int id, BookUpdateDto dto)
    {
        var entity = await _repo.QueryWithIncludes().FirstOrDefaultAsync(b => b.Id == id);
        if (entity is null) return null;

        _mapper.Map(dto, entity);

        entity.BookAuthors.Clear();
        if (dto.AuthorIds != null)
        {
            foreach (var aid in dto.AuthorIds)
                entity.BookAuthors.Add(new BookAuthor { AuthorId = aid, BookId = id });
        }

        _generic.Update(entity);
        await _generic.SaveChangesAsync();

        return await GetAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var e = await _generic.GetByIdAsync(id);
        if (e is null) return false;

        _generic.Remove(e);
        await _generic.SaveChangesAsync();
        return true;
    }

    public async Task<BookReadDto> CreateFromIsbnAsync(string isbn)
    {
        var ext = await _ol.GetByIsbnAsync(isbn);
        var title = ext.Title ?? $"Unknown {isbn}";

        int? publisherId = null;
        if (!string.IsNullOrWhiteSpace(ext.Publisher))
        {
            var existing = (await _publisherRepo.GetAllAsync())
                .FirstOrDefault(p => p.Name == ext.Publisher);

            if (existing is null)
            {
                existing = new Publisher { Name = ext.Publisher };
                await _publisherRepo.AddAsync(existing);
                await _publisherRepo.SaveChangesAsync();
            }
            publisherId = existing.Id;
        }

        var authorIds = new List<int>();
        foreach (var full in ext.Authors ?? Array.Empty<string>())
        {
            var parts = full.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var fn = parts.Length > 1 ? string.Join(' ', parts[..^1]) : full;
            var ln = parts.Length > 1 ? parts[^1] : "";

            var existed = (await _authorRepo.GetAllAsync())
                .FirstOrDefault(a => a.FirstName == fn && a.LastName == ln);

            if (existed is null)
            {
                existed = new Author { FirstName = fn, LastName = ln };
                await _authorRepo.AddAsync(existed);
                await _authorRepo.SaveChangesAsync();
            }
            authorIds.Add(existed.Id);
        }

        var created = await CreateAsync(new BookCreateDto(title, isbn, ext.Year, publisherId, authorIds));
        return created;
    }
}