using LibHub.Books.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LibHub.Books.API.Data;
public class BooksDbContext(DbContextOptions<BooksDbContext> opt) : DbContext(opt)
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<BookCopy> BookCopies => Set<BookCopy>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Book>(e => e.HasIndex(x => x.ISBN).IsUnique());
        b.Entity<BookCopy>(e => e.Property(x => x.Status).HasConversion<int>());
        b.Entity<BookCopy>().HasOne(x => x.Book).WithMany(x => x.Copies).HasForeignKey(x => x.BookId).OnDelete(DeleteBehavior.Cascade);
    }
}
