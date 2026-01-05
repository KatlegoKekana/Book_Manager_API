using Book_Manager_API.Models;
using Microsoft.EntityFrameworkCore;

namespace Book_Manager_API.Data
{
    public class BookDbContext : DbContext
    {
        public BookDbContext(DbContextOptions<BookDbContext> options) : base(options)
        { }
        public DbSet<Book> Books { get; set; }

        //Seed data
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "1984", Author = "George Orwell", YearPublished = 1949, Genre = "Dystopian" },
                new Book { Id = 2, Title = "To Kill a Mockingbird", Author = "Harper Lee", YearPublished = 1960, Genre = "Classic" }
            );
        }
    }
}
