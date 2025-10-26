namespace LibHub.Books.API.Models;
public enum CopyStatus { Available = 0, OnLoan = 1 }
public class BookCopy
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public CopyStatus Status { get; set; } = CopyStatus.Available;
    public Book Book { get; set; } = null!;
}
