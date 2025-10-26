using System.Text;
using LibHub.Users.API.Data;
using LibHub.Users.API.Models;
using LibHub.Users.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// EF
builder.Services.AddDbContext<UsersDbContext>(opt =>
    opt.UseMySql(builder.Configuration.GetConnectionString("Default"),
      ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("Default"))));

// JWT
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    var key = builder.Configuration["Jwt:Key"]!;
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true
    };
});

builder.Services.AddAuthorization();
builder.Services.AddCors(o => o.AddPolicy("FE", p => p.WithOrigins(builder.Configuration["Cors:Frontend"]!).AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// DB init + seed admin
using (var s = app.Services.CreateScope())
{
    var db = s.ServiceProvider.GetRequiredService<UsersDbContext>();
    await db.Database.MigrateAsync();
    if (!db.Users.Any())
    {
        db.Users.Add(new User
        {
            Name = "Lib Admin",
            Email = "admin@libhub.local",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Role = UserRole.Admin,
            IsActive = true
        });
        await db.SaveChangesAsync();
    }
}

app.UseSwagger(); app.UseSwaggerUI();
app.UseCors("FE");
app.UseAuthentication(); app.UseAuthorization();
app.MapControllers();
app.Run();
