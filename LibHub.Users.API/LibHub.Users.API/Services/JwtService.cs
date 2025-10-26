using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LibHub.Users.API.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace LibHub.Users.API.Services;
public class JwtOptions { public string Issuer { get; set; } = null!; public string Audience { get; set; } = null!; public string Key { get; set; } = null!; }
public interface IJwtService { string Create(User u); }
public class JwtService(IOptions<JwtOptions> opt) : IJwtService
{
    private readonly JwtOptions _o = opt.Value;
    public string Create(User u)
    {
        var claims = new[] {
            new Claim(ClaimTypes.NameIdentifier, u.Id.ToString()),
            new Claim(ClaimTypes.Name, u.Name),
            new Claim(ClaimTypes.Email, u.Email),
            new Claim(ClaimTypes.Role, u.Role.ToString())
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_o.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(_o.Issuer, _o.Audience, claims, expires: DateTime.UtcNow.AddHours(12), signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
