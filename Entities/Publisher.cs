namespace BookApi.Entities;

public class Publisher
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Country { get; set; }

    public ICollection<Book> Books { get; set; } = new List<Book>();
}