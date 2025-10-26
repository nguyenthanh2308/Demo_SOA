var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// phục vụ index.html trong wwwroot
app.UseDefaultFiles();                  // tìm index.html
app.UseStaticFiles();                   // serve wwwroot

app.Run();
