using BookApi.DTOs;

namespace BookApi.Services.Interfaces;

public interface IPublisherService
{
    Task<IEnumerable<PublisherReadDto>> GetAllAsync();
    Task<PublisherReadDto?> GetAsync(int id);
    Task<PublisherReadDto> CreateAsync(PublisherCreateDto dto);
    Task<PublisherReadDto?> UpdateAsync(int id, PublisherUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}