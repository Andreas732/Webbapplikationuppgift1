using AutoMapper;
using BookApi.DTOs;
using BookApi.Entities;
using BookApi.Repositories;
using BookApi.Services.Interfaces;

namespace BookApi.Services;

public class AuthorService : IAuthorService
{
    private readonly IGenericRepository<Author> _repo;
    private readonly IMapper _mapper;

    public AuthorService(IGenericRepository<Author> repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AuthorReadDto>> GetAllAsync()
    {
        var all = await _repo.GetAllAsync();
        return all.Select(a => _mapper.Map<AuthorReadDto>(a)).ToList();
    }

    public async Task<AuthorReadDto?> GetAsync(int id)
    {
        var a = await _repo.GetByIdAsync(id);
        return a is null ? null : _mapper.Map<AuthorReadDto>(a);
    }

    public async Task<AuthorReadDto> CreateAsync(AuthorCreateDto dto)
    {
        var entity = _mapper.Map<Author>(dto);
        await _repo.AddAsync(entity);
        await _repo.SaveChangesAsync();
        return _mapper.Map<AuthorReadDto>(entity);
    }

    public async Task<AuthorReadDto?> UpdateAsync(int id, AuthorUpdateDto dto)
    {
        var a = await _repo.GetByIdAsync(id);
        if (a is null) return null;

        _mapper.Map(dto, a);
        _repo.Update(a);
        await _repo.SaveChangesAsync();

        return _mapper.Map<AuthorReadDto>(a);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var a = await _repo.GetByIdAsync(id);
        if (a is null) return false;

        _repo.Remove(a);
        await _repo.SaveChangesAsync();
        return true;
    }
}