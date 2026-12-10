using EfCoreSession01Assignment.Entities;
using Microsoft.EntityFrameworkCore;


namespace EfCoreSession01Assignment.Data
{
    public  class ApplicationDbContext : DbContext
    {
        // connection With Sql Server
         protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=BooksDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        // DBsets
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}
