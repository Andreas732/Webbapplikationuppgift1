using System.Linq.Expressions;
using BookApi.Data;
using Microsoft.EntityFrameworkCore;

namespace BookApi.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly AppDbContext _db;
    protected readonly DbSet<T> _set;

    public GenericRepository(AppDbContext db)
    {
        _db = db;
        _set = db.Set<T>();
    }

    public async Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> q = _set;
        foreach (var inc in includes)
        {
            q = q.Include(inc);
        }

        // Använd EF.Property för att matcha "Id"-fältet generiskt
        return await q.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);
    }

    public async Task<IEnumerable<T>> GetAllAsync(params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> q = _set;
        foreach (var inc in includes)
        {
            q = q.Include(inc);
        }

        return await q.ToListAsync();
    }

    public async Task AddAsync(T entity) => await _set.AddAsync(entity);
    public void Update(T entity) => _set.Update(entity);
    public void Remove(T entity) => _set.Remove(entity);
    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
}