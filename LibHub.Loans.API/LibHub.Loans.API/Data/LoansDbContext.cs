using LibHub.Loans.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LibHub.Loans.API.Data;
public class LoansDbContext(DbContextOptions<LoansDbContext> opt) : DbContext(opt)
{
    public DbSet<Loan> Loans => Set<Loan>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Loan>(e => e.Property(x => x.Status).HasConversion<int>());
        b.Entity<Loan>().HasIndex(x => new { x.UserId, x.Status });
    }
}
