
using Library.Domain.Entities;
using Library.Domain.Entities.Common;
using Library.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Library.Persistence.Services
{
    public class BookService
    {
        private readonly AppDbContext _context = new AppDbContext();
        private object reservedItems;

        public void CreateBook()
        {
            //Console.Write("Enter book name: ");
            //string name = Console.ReadLine();

            //Console.Write("Enter page count: ");
            //int pageCount = int.Parse(Console.ReadLine());

            //Console.Write("Enter Author ID: ");
            //int authorId = int.Parse(Console.ReadLine());

            //var author = _context.Authors.Find(authorId);
            //if (author == null)
            //{
            //    Console.WriteLine("Author not found!");
            //    return;
            //}

            //var book = new Book { Name = name, PageCount = pageCount, AuthorId = authorId };
            //_context.Books.Add(book);
            //_context.SaveChanges();
            //Console.WriteLine(" Book successfully created!");
            string name;
            do
            {
                Console.Write("Enter book name: ");
                name = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("Book name cannot be empty.");
                    continue;
                }

                if (!Regex.IsMatch(name, @"^[\p{L}'\- ]+$"))
                {
                    Console.WriteLine("Book name must contain only letters.");
                    name = null;
                }

            } while (string.IsNullOrWhiteSpace(name));

            int pageCount;
            do
            {
                Console.Write("Enter page count: ");
                string pageInput = Console.ReadLine();

                if (!int.TryParse(pageInput, out pageCount) || pageCount <= 0)
                {
                    Console.WriteLine("Page count must be a positive number greater than 0.");
                }

            } while (pageCount <= 0);

            DateTime publishDate;
            do
            {
                Console.Write("Enter publish date (yyyy-MM-dd): ");
                string dateInput = Console.ReadLine();

                if (!DateTime.TryParse(dateInput, out publishDate))
                {
                    Console.WriteLine("Invalid date format.");
                    continue;
                }

                if (publishDate < DateTime.Today)
                {
                    Console.WriteLine("Publish date cannot be in the past.");
                    publishDate = DateTime.MinValue;
                }

            } while (publishDate == DateTime.MinValue);

            Console.Write("Enter author id: ");
            int authorId;
            while (!int.TryParse(Console.ReadLine(), out authorId) || !_context.Authors.Any(a => a.Id == authorId))
            {
                Console.Write("Invalid author id. Please enter an existing author id: ");
            }

            Book book = new Book
            {
                Name = name,
                PageCount = pageCount,
                ReservedItem = reservedItems,
                AuthorId = authorId
            };

            _context.Books.Add(book);
            _context.SaveChanges();

            Console.WriteLine($"Book '{book.Name}' added successfully!");
        }
        

        public void DeleteBook()
        {
            Console.Write("Enter Book ID to delete: ");
            int id = int.Parse(Console.ReadLine());

            var book = _context.Books.Include(b => b.ReservedItems).FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                Console.WriteLine(" Book not found!");
                return;
            }

            bool inUse = book.ReservedItems.Any(r => r.Status == Status.Started);
            if (inUse)
            {
                Console.WriteLine(" This book is currently in use and cannot be deleted!");
                return;
            }

            _context.Books.Remove(book);
            _context.SaveChanges();
            Console.WriteLine(" Book deleted successfully!");
        }

        public void GetBookById()
        {
            Console.Write("Enter Book ID: ");
            int id = int.Parse(Console.ReadLine());

            var book = _context.Books
                .Include(b => b.Author)
                .Include(b => b.ReservedItems)
                .FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                Console.WriteLine("Book not found!");
                return;
            }

            Console.WriteLine($"\nBook Info:");
            Console.WriteLine($"ID: {book.Id}");
            Console.WriteLine($"Name: {book.Name}");
            Console.WriteLine($"Page Count: {book.PageCount}");
            Console.WriteLine($"Author: {book.Author?.Name}");

            if (book.ReservedItems.Any())
            {
                Console.WriteLine("\nReservation History:");
                foreach (var res in book.ReservedItems)
                {
                    Console.WriteLine($" - {res.FinCode} | {res.Status} | {res.StartDate:yyyy-MM-dd} - {res.EndDate:yyyy-MM-dd}");
                }
            }
            else
            {
                Console.WriteLine("No reservation history for this book.");
            }
        }

        public void ShowAllBooks()
        {
            var books = _context.Books.Include(b => b.Author).ToList();
            if (!books.Any())
            {
                Console.WriteLine("No books found.");
                return;
            }

            Console.WriteLine("\n--- Book List ---");
            foreach (var book in books)
            {
                Console.WriteLine($"{book.Id}. {book.Name} ({book.PageCount} pages) - Author: {book.Author?.Name}");
            }
        }
    }
}
