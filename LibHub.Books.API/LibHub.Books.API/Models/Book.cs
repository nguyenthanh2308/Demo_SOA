namespace LibHub.Books.API.Models;
public class Book
{
    public int Id { get; set; }
    public string ISBN { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Author { get; set; } = null!;
    public string? Genre { get; set; }
    public string? Description { get; set; }
    public ICollection<BookCopy> Copies { get; set; } = new List<BookCopy>();
}
