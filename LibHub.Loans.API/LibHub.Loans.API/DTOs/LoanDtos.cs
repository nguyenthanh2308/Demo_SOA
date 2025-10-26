namespace LibHub.Loans.API.DTOs;
public record BorrowRequest(int BookId);
public record ReturnRequest(int LoanId);
