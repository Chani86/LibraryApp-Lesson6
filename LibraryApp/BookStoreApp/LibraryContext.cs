using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApp
{
    internal class LibraryContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Publisher> Publishers { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Loan> Loans { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlServer("Data Source=DESKTOP-MB4C5JL;Initial Catalog=LibraryApp;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 4, Name = "Reference Books" }
            );

            modelBuilder.Entity<Publisher>().HasData(
                new Publisher { PublisherId = 4, Name = "Seed Publisher" }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    BookId = 5,
                    Title = "Introduction to Programming",
                    Author = "John Smith",
                    CategoryId = 4,
                    PublisherId = 4
                }
            );
        }
    }
}
