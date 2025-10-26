namespace LibHub.Loans.API.Models;
public enum LoanStatus { Active = 0, Returned = 1, Overdue = 2 }
public class Loan
{
    public int Id { get; set; }
    public int UserId { get; set; }        // từ token
    public int BookId { get; set; }        // để tiện tra cứu
    public int BookCopyId { get; set; }    // được Books allocate
    public DateTime BorrowDate { get; set; } = DateTime.UtcNow;
    public DateTime DueDate { get; set; } = DateTime.UtcNow.AddDays(14);
    public LoanStatus Status { get; set; } = LoanStatus.Active;
}
