using Microsoft.EntityFrameworkCore;
using LibraryEntities;

namespace LibraryDAL
{
    public class LibraryContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Publisher> Publishers { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Loan> Loans { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Data Source=DESKTOP-MB4C5JL;Initial Catalog=LibraryApp;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=True");
            }
        }
    }
}