using BookApi.DTOs;

namespace BookApi.Services.Interfaces;

public interface IAuthorService
{
    Task<IEnumerable<AuthorReadDto>> GetAllAsync();
    Task<AuthorReadDto?> GetAsync(int id);
    Task<AuthorReadDto> CreateAsync(AuthorCreateDto dto);
    Task<AuthorReadDto?> UpdateAsync(int id, AuthorUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}