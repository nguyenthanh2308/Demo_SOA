using System.Security.Claims;
using LibHub.Loans.API.Data;
using LibHub.Loans.API.DTOs;
using LibHub.Loans.API.Models;
using LibHub.Loans.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibHub.Loans.API.Controllers;

[ApiController, Route("api/[controller]")]
public class LoansController(LoansDbContext db, IBooksClient books) : ControllerBase
{
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // UC-C1: Borrow (allocate copy từ Books)
    [Authorize, HttpPost("borrow")]
    public async Task<IActionResult> Borrow(BorrowRequest req)
    {
        var activeCount = await db.Loans.CountAsync(l => l.UserId == CurrentUserId && l.Status == LoanStatus.Active);
        if (activeCount >= 5) return BadRequest("You have reached your borrowing limit (5).");

        var copyId = await books.AllocateCopyAsync(req.BookId);
        if (copyId <= 0) return BadRequest("No available copies.");

        var loan = new Loan { UserId = CurrentUserId, BookId = req.BookId, BookCopyId = copyId };
        db.Loans.Add(loan); await db.SaveChangesAsync();

        return Ok(new { loan.Id, loan.DueDate });
    }

    // UC-C2: Return (release copy về Books)
    [Authorize, HttpPost("return")]
    public async Task<IActionResult> Return(ReturnRequest req)
    {
        var loan = await db.Loans.FirstOrDefaultAsync(l => l.Id == req.LoanId && l.UserId == CurrentUserId && l.Status == LoanStatus.Active);
        if (loan is null) return NotFound("Active loan not found.");

        loan.Status = LoanStatus.Returned;
        await db.SaveChangesAsync();
        await books.ReleaseCopyAsync(loan.BookCopyId);
        return NoContent();
    }

    // UC-C3: My history
    [Authorize, HttpGet("my")]
    public async Task<IActionResult> My()
    {
        var userName = User.FindFirstValue(ClaimTypes.Name) ?? "Me";  // <--- Lấy tên từ JWT
        var items = await db.Loans
            .Where(l => l.UserId == CurrentUserId)
            .OrderByDescending(l => l.BorrowDate)
            .ToListAsync();

        // Gọi Books để lấy tiêu đề cho mỗi loan
        var result = new List<object>();
        foreach (var l in items)
        {
            var title = await books.GetBookTitleAsync(l.BookId) ?? $"Book #{l.BookId}";
            result.Add(new
            {
                l.Id,
                BorrowerName = userName,                    // <--- THÊM
                BookTitle = title,                          // <--- THÊM
                l.BorrowDate,
                l.DueDate,
                Status = l.Status.ToString()
            });
        }
        return Ok(result);
    }

    // UC-C4: Admin – active + flag overdue (đơn giản)
    [Authorize(Roles = "Admin"), HttpGet("active")]
    public async Task<IActionResult> Active()
    {
        var now = DateTime.UtcNow;
        var list = await db.Loans.Where(l => l.Status == LoanStatus.Active)
            .Select(l => new { l.Id, l.UserId, l.BookId, l.BorrowDate, l.DueDate, Overdue = l.DueDate < now })
            .ToListAsync();

        foreach (var overdue in await db.Loans.Where(x => x.Status == LoanStatus.Active && x.DueDate < now).ToListAsync())
            overdue.Status = LoanStatus.Overdue;
        await db.SaveChangesAsync();

        return Ok(list);
    }
}
