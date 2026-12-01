using Library.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Data;

public class LibraryDbContext(DbContextOptions<LibraryDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(book =>
        {
            book.Property(b => b.Code).HasMaxLength(5);
            book.HasIndex(b => b.Code).IsUnique();
            book.Property(b => b.Title).HasMaxLength(200);
            book.Property(b => b.Author).HasMaxLength(100);
            book.Property(b => b.Category).HasMaxLength(50);
        });

        modelBuilder.Entity<Member>(member =>
        {
            member.Property(m => m.Code).HasMaxLength(5);
            member.HasIndex(m => m.Code).IsUnique();
            member.Property(m => m.FullName).HasMaxLength(100);
            member.Property(m => m.Email).HasMaxLength(254);
            member.HasIndex(m => m.Email).IsUnique().HasFilter("\"IsDeleted\" = false");
        });

        modelBuilder.Entity<Loan>(loan =>
        {
            loan.Property(l => l.Code).HasMaxLength(5);
            loan.HasIndex(l => l.Code).IsUnique();
            loan.HasOne(l => l.Member).WithMany().HasForeignKey(l => l.MemberId).OnDelete(DeleteBehavior.Restrict);
            loan.HasOne(l => l.Book).WithMany().HasForeignKey(l => l.BookId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
