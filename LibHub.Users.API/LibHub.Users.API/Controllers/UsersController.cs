using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibHub.Users.API.Data;

namespace LibHub.Users.API.Controllers;

[ApiController, Route("api/[controller]"), Authorize(Roles = "Admin")]
public class UsersController(UsersDbContext db) : ControllerBase
{
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string q)
        => Ok(await db.Users.Where(u => u.Name.Contains(q) || u.Email.Contains(q))
              .Select(u => new { u.Id, u.Name, u.Email, Role = u.Role.ToString(), u.IsActive })
              .ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var u = await db.Users.FindAsync(id);
        return u is null ? NotFound() : Ok(new { u.Id, u.Name, u.Email, Role = u.Role.ToString(), u.IsActive });
    }
}
