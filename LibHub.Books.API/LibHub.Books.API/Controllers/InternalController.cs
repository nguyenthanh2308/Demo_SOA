using LibHub.Books.API.Data;
using LibHub.Books.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibHub.Books.API.Controllers;

[ApiController, Route("api/internal")]
public class InternalController(BooksDbContext db, IConfiguration cfg) : ControllerBase
{
    private bool Authorized()
        => Request.Headers.TryGetValue("X-Service-Key", out var k) && k == cfg["Internal:ServiceKey"];

    // allocate 1 copy for a book (return copyId or 0)
    [HttpPost("copies/allocate/{bookId:int}")]
    public async Task<IActionResult> Allocate(int bookId)
    {
        if (!Authorized()) return Unauthorized();
        var copy = await db.BookCopies.Where(c => c.BookId == bookId && c.Status == CopyStatus.Available).FirstOrDefaultAsync();
        if (copy is null) return Ok(new { copyId = 0 });
        copy.Status = CopyStatus.OnLoan; await db.SaveChangesAsync();
        return Ok(new { copyId = copy.Id });
    }

    // release a copy (set Available)
    [HttpPost("copies/release/{copyId:int}")]
    public async Task<IActionResult> Release(int copyId)
    {
        if (!Authorized()) return Unauthorized();
        var copy = await db.BookCopies.FindAsync(copyId);
        if (copy is null) return NotFound();
        copy.Status = CopyStatus.Available; await db.SaveChangesAsync();
        return NoContent();
    }
}
