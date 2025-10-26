using Microsoft.EntityFrameworkCore;
using LibHub.Users.API.Models;

namespace LibHub.Users.API.Data;
public class UsersDbContext(DbContextOptions<UsersDbContext> opt) : DbContext(opt)
{
    public DbSet<User> Users => Set<User>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>(e => {
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.Role).HasConversion<int>();
        });
    }
}
