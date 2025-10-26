using LibHub.Users.API.Data;
using LibHub.Users.API.DTOs;
using LibHub.Users.API.Models;
using LibHub.Users.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibHub.Users.API.Controllers;

[ApiController, Route("api/[controller]")]
public class AuthController(UsersDbContext db, IJwtService jwt) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest req)
    {
        if (await db.Users.AnyAsync(x => x.Email == req.Email.ToLower())) return BadRequest("Email already exists");
        var u = new User
        {
            Name = req.Name.Trim(),
            Email = req.Email.ToLower().Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            Role = UserRole.Customer
        };
        db.Users.Add(u); await db.SaveChangesAsync();
        var token = jwt.Create(u);
        return new AuthResponse(u.Id, u.Name, u.Email, u.Role.ToString(), token);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest req)
    {
        var u = await db.Users.FirstOrDefaultAsync(x => x.Email == req.Email.ToLower().Trim());
        if (u is null || !BCrypt.Net.BCrypt.Verify(req.Password, u.PasswordHash)) return Unauthorized("Invalid email or password");
        var token = jwt.Create(u);
        return new AuthResponse(u.Id, u.Name, u.Email, u.Role.ToString(), token);
    }
}
