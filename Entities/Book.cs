namespace BookApi.Entities;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = default!;
    public string? Isbn { get; set; }
    public int? PublishedYear { get; set; }

    public int? PublisherId { get; set; }
    public Publisher? Publisher { get; set; }

    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
}