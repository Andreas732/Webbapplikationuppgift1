using BookApi.DTOs;

namespace BookApi.Services.Interfaces;

public interface IBookService
{
    Task<(IEnumerable<BookReadDto> Items, int? Total)> GetAllAsync(BookListQuery query);
    Task<BookReadDto?> GetAsync(int id);
    Task<BookReadDto> CreateAsync(BookCreateDto dto);
    Task<BookReadDto?> UpdateAsync(int id, BookUpdateDto dto);
    Task<bool> DeleteAsync(int id);
    Task<BookReadDto> CreateFromIsbnAsync(string isbn);
}