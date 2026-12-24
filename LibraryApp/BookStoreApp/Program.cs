using System;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LibraryContext ctx = new LibraryContext();

            ctx.Database.Migrate();

            Console.WriteLine("Enter book title:");
            string bookName = Console.ReadLine();
            Console.WriteLine("Enter book author:");
            string authorName = Console.ReadLine();
            Console.WriteLine("Enter category ID:");
            int categoryId = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter publisher ID:");
            int publisherId = int.Parse(Console.ReadLine());
            Book newBook = new Book()
            {
                Title = bookName,
                Author = authorName,
                CategoryId = categoryId,
                PublisherId = publisherId
            };
            AddBook(newBook);
        }

        public static void AddBook(Book newBook)
        {
            try
            {
                using (LibraryContext ctx = new())
                {
                    ctx.Books.Add(newBook);
                    int rows = ctx.SaveChanges();
                    Console.WriteLine($"{rows} lines modified");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
        }
        public static void DeleteBook(Book? newBook = null, int bookId = 0)
        {
            if (newBook == null && bookId == 0)
            {
                Console.WriteLine("Error: No book or book ID was provided");
                return;
            }
            if (bookId != 0)
            {
                using (LibraryContext ctx = new())
                {
                    Book book = ctx.Books.Find(bookId);
                    if (book == null)
                        Console.WriteLine("Error: Book not found");
                    else
                    {
                        ctx.Books.Remove(book);
                        int rows = ctx.SaveChanges();
                        Console.WriteLine($"{rows} lines modified");
                    }
                }
            }
            else if (newBook != null)
            {
                using (LibraryContext ctx = new())
                {
                    ctx.Books.Remove(newBook);
                    int rows = ctx.SaveChanges();
                    Console.WriteLine($"{rows} lines modified");
                }
            }
        }
        public static void ShowComicBooks()
        {
            using (LibraryContext ctx = new())
            {
                var books = ctx.Books
                    .Include(b => b.Category)
                    .Include(b => b.Publisher)
                    .Where(b => b.Category.Name == "Comics")
                    .ToList();

                foreach (Book book in books)
                {
                    Console.WriteLine($"{book.Title} | {book.Category.Name} | {book.Publisher.Name}");
                }
            }
        }
    }
}
