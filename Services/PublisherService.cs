using AutoMapper;
using BookApi.DTOs;
using BookApi.Entities;
using BookApi.Repositories;
using BookApi.Services.Interfaces;

namespace BookApi.Services;

public class PublisherService : IPublisherService
{
    private readonly IGenericRepository<Publisher> _repo;
    private readonly IMapper _mapper;

    public PublisherService(IGenericRepository<Publisher> repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PublisherReadDto>> GetAllAsync()
    {
        var all = await _repo.GetAllAsync();
        return all.Select(p => _mapper.Map<PublisherReadDto>(p)).ToList();
    }

    public async Task<PublisherReadDto?> GetAsync(int id)
    {
        var p = await _repo.GetByIdAsync(id);
        return p is null ? null : _mapper.Map<PublisherReadDto>(p);
    }

    public async Task<PublisherReadDto> CreateAsync(PublisherCreateDto dto)
    {
        var entity = _mapper.Map<Publisher>(dto);
        await _repo.AddAsync(entity);
        await _repo.SaveChangesAsync();
        return _mapper.Map<PublisherReadDto>(entity);
    }

    public async Task<PublisherReadDto?> UpdateAsync(int id, PublisherUpdateDto dto)
    {
        var p = await _repo.GetByIdAsync(id);
        if (p is null) return null;

        _mapper.Map(dto, p);
        _repo.Update(p);
        await _repo.SaveChangesAsync();

        return _mapper.Map<PublisherReadDto>(p);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var p = await _repo.GetByIdAsync(id);
        if (p is null) return false;

        _repo.Remove(p);
        await _repo.SaveChangesAsync();
        return true;
    }
}