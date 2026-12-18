using Microsoft.EntityFrameworkCore;
using Book_Tracker.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
namespace Book_Tracker.Data.Data;

public class AppDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<BookAuthor> BookAuthors => Set<BookAuthor>();
    
    public AppDbContext(DbContextOptions options) : base(options){}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder
            .Entity<User>().ToTable("user")
            .HasKey(u => u.Id);
        
        modelBuilder.Entity<Book>()
            .ToTable("book")
            .HasKey(b => b.Id);
        
        modelBuilder.Entity<Author>()
            .ToTable("author")
            .HasKey(a => a.Id);
        
       modelBuilder.Entity<BookAuthor>()
           .ToTable("book_author")
           .HasOne(ba => ba.Book)
           .WithMany(b => b.BookAuthors);
       
       modelBuilder.Entity<BookAuthor>()
           .ToTable("book_author")
           .HasOne(ba => ba.Author)
           .WithMany(a => a.BookAuthors);

       modelBuilder.Entity<User>()
           .HasIndex("Email")
           .IsUnique();

       modelBuilder.Entity<User>()
           .HasIndex("PhoneNumber")
           .IsUnique();
    }
}

