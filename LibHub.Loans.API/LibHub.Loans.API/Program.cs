using System.Text;
using LibHub.Loans.API.Data;
using LibHub.Loans.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<LoansDbContext>(opt =>
    opt.UseMySql(builder.Configuration.GetConnectionString("Default"),
      ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("Default"))));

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

builder.Services.AddHttpClient<IBooksClient, BooksClient>(http =>
{
    http.BaseAddress = new Uri(builder.Configuration["Services:BooksBase"]!);
});
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer(); builder.Services.AddSwaggerGen();

var app = builder.Build();
using (var s = app.Services.CreateScope())
{
    var db = s.ServiceProvider.GetRequiredService<LoansDbContext>();
    await db.Database.MigrateAsync();
}

app.UseSwagger(); app.UseSwaggerUI();
app.UseCors("FE");
app.UseAuthentication(); app.UseAuthorization();
app.MapControllers();
app.Run();
