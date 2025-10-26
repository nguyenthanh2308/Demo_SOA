using LibHub.Books.API.Data;
using LibHub.Books.API.DTOs;
using LibHub.Books.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibHub.Books.API.Controllers;

[ApiController, Route("api/[controller]")]
public class BooksController(BooksDbContext db) : ControllerBase
{
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? q)
    {
        var query = db.Books.Include(b => b.Copies).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim().ToLower();
            query = query.Where(b => b.Title.ToLower().Contains(q) || b.Author.ToLower().Contains(q) || b.ISBN.ToLower().Contains(q));
        }
        var list = await query.OrderBy(b => b.Title).Select(b => new {
            b.Id,
            b.ISBN,
            b.Title,
            b.Author,
            Available = b.Copies.Count(c => c.Status == CopyStatus.Available),
            Total = b.Copies.Count
        }).ToListAsync();
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Detail(int id)
    {
        var b = await db.Books.Include(x => x.Copies).FirstOrDefaultAsync(x => x.Id == id);
        return b is null ? NotFound() : Ok(new
        {
            b.Id,
            b.ISBN,
            b.Title,
            b.Author,
            b.Genre,
            b.Description,
            Copies = b.Copies.Select(c => new { c.Id, Status = c.Status.ToString() })
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(BookCreateDto dto)
    {
        if (await db.Books.AnyAsync(x => x.ISBN == dto.ISBN)) return BadRequest("ISBN exists");
        var b = new Book { ISBN = dto.ISBN, Title = dto.Title, Author = dto.Author, Genre = dto.Genre, Description = dto.Description };
        db.Books.Add(b); await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Detail), new { id = b.Id }, new { b.Id });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, BookUpdateDto dto)
    {
        var b = await db.Books.FindAsync(id); if (b is null) return NotFound();
        (b.Title, b.Author, b.Genre, b.Description) = (dto.Title, dto.Author, dto.Genre, dto.Description);
        await db.SaveChangesAsync(); return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id:int}/copies")]
    public async Task<IActionResult> ChangeCopies(int id, CopyChangeDto dto)
    {
        var b = await db.Books.Include(x => x.Copies).FirstOrDefaultAsync(x => x.Id == id);
        if (b is null) return NotFound();
        if (dto.Count > 0) for (int i = 0; i < dto.Count; i++) b.Copies.Add(new BookCopy { BookId = b.Id, Status = CopyStatus.Available });
        if (dto.Count < 0)
        {
            var remove = b.Copies.Where(c => c.Status == CopyStatus.Available).Take(-dto.Count).ToList();
            db.BookCopies.RemoveRange(remove);
        }
        await db.SaveChangesAsync(); return NoContent();
    }
}
