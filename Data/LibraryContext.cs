using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Data;

public class LibraryContext : DbContext
{
    public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Copy> Copies => Set<Copy>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Author>().HasMany(a => a.Books).WithOne(x => x.Author)
            .HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<Book>().HasMany(x => x.Copies).WithOne(c => c.Book)
            .HasForeignKey(c => c.BookId).OnDelete(DeleteBehavior.Cascade);
    }
}