using Library.Domain.Entities;
using Microsoft.EntityFrameworkCore;


using Library.Domain.Entities.Common;

namespace Library.Persistence.Contexts
{
   internal class AppDbContext : DbContext
    {
        public DbSet<Author> Authors => Set<Author>();
        public DbSet<Book> Books => Set<Book>();
        public DbSet<ReservedItem> ReservedItems => Set<ReservedItem>();

        public object DeleteBehavior { get; private set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Burada SQL Server connection string-i yaziriq en son recorddaki kimi
            optionsBuilder.UseSqlServer("Server=localhost;Database=LibraryDb;Trusted_Connection=True;Encrypt=false");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Author>()
                .HasMany(a => a.Books)
                .WithOne(b => b.Author)
                .HasForeignKey(b => b.AuthorId);

            modelBuilder.Entity<Book>()
                .HasMany(b => b.ReservedItems)
                .WithOne(r => r.Book)
                .HasForeignKey(r => r.BookId);
        }
    }
}


