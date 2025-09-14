using BookApi.Entities;

namespace BookApi.Repositories;

public interface IBookRepository : IGenericRepository<Book>
{
    IQueryable<Book> QueryWithIncludes();
}