using Bogus;
using BookApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookApi.Data;

public static class SeedData
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Books.AnyAsync()) return;

        var faker = new Faker("sv");
        var publishers = new List<Publisher>();
        for (int i = 0; i < 5; i++)
        {
            publishers.Add(new Publisher
            {
                Name = faker.Company.CompanyName(),
                Country = faker.Address.Country()
            });
        }

        var authors = new List<Author>();
        for (int i = 0; i < 15; i++)
        {
            authors.Add(new Author
            {
                FirstName = faker.Name.FirstName(),
                LastName = faker.Name.LastName(),
                BirthDate = faker.Date.Past(70, DateTime.Now.AddYears(-20))
            });
        }

        var books = new List<Book>();
        for (int i = 0; i < 60; i++)
        {
            var book = new Book
            {
                Title = faker.Lorem.Sentence(3, 3),
                Isbn = faker.Random.ReplaceNumbers("978#########"),
                PublishedYear = faker.Date.Past(30).Year,
                Publisher = faker.PickRandom(publishers)
            };
            var authorCount = faker.Random.Int(1, 3);
            var chosenAuthors = faker.PickRandom(authors, authorCount).ToList();
            foreach (var a in chosenAuthors)
                book.BookAuthors.Add(new BookAuthor { Author = a, Book = book });

            books.Add(book);
        }

        await db.Publishers.AddRangeAsync(publishers);
        await db.Authors.AddRangeAsync(authors);
        await db.Books.AddRangeAsync(books);
        await db.SaveChangesAsync();
    }
}