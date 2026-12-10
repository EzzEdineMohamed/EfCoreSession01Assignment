using Microsoft.EntityFrameworkCore;

namespace EfCoreSession01Assignment.Data
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new ApplicationDbContext();

            // Ensure the database is created
            if (context.Database.EnsureCreated())
            {
                Console.WriteLine("Database created successfully.");
            }
            else {
                Console.WriteLine("Database Creation Failed");
            }
        }
    }
}
