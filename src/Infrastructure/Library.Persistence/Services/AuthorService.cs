using Library.Domain.Entities.Common;
using Library.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Library.Persistence.Services
{
    public class AuthorService
    {
        private readonly AppDbContext _context = new AppDbContext();

        public void CreateAuthor()
        {
            //Console.Write("Enter author name: ");
            //string name = Console.ReadLine();

            //Console.Write("Enter surname (optional): ");
            //string surname = Console.ReadLine();

            //Console.Write("Select gender (1-Female, 2-Male, 3-Other, 4-Unknown): ");
            //Gender gender = (Gender)int.Parse(Console.ReadLine());

            //var author = new Author { Name = name, Surname = surname, Gender = gender };
            //_context.Authors.Add(author);
            //_context.SaveChanges();
            //Console.WriteLine("Author successfully created!");
            string name;
            do
            {
                Console.Write("Enter author name: ");
                name = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("Name cannot be empty.");
                    continue;
                }

                if (!Regex.IsMatch(name, @"^[\p{L}'\- ]+$"))
                {
                    Console.WriteLine("Name must contain only letters.");
                    name = null;
                }

            } while (string.IsNullOrWhiteSpace(name));

            string surname;
            do
            {
                Console.Write("Enter author surname: ");
                surname = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(surname))
                {
                    Console.WriteLine("Surname cannot be empty.");
                    continue;
                }

                if (!Regex.IsMatch(surname, @"^[\p{L}'\- ]+$"))
                {
                    Console.WriteLine("Surname must contain only letters.");
                    surname = null;
                }

            } while (string.IsNullOrWhiteSpace(surname));

            Console.Write("Enter gender (Male/Female): ");
            string genderInput = Console.ReadLine();
            Enum.TryParse<Gender>(genderInput, true, out var gender);

            Author author = new Author
            {
                Name = name,
                Surname = surname,
                Gender = gender
            };

            _context.Authors.Add(author);
            _context.SaveChanges();

            Console.WriteLine($"Author '{author.Name} {author.Surname}' successfully added!");
        }
        

        public void ShowAllAuthors()
        {
            var authors = _context.Authors.ToList();
            if (!authors.Any())
            {
                Console.WriteLine("No authors found.");
                return;
            }

            Console.WriteLine("\n--- Author List ---");
            foreach (var author in authors)
            {
                Console.WriteLine($"{author.Id}. {author.Name} {author.Surname} - Books: {author.Books.Count}");
            }
        }

        public void ShowAuthorBooks()
        {
            Console.Write("Enter Author ID: ");
            int id = int.Parse(Console.ReadLine());
            var author = _context.Authors.FirstOrDefault(a => a.Id == id);

            if (author == null)
            {
                Console.WriteLine("Author not found.");
                return;
            }

            _context.Entry(author).Collection(a => a.Books).Load();

            Console.WriteLine($"\nBooks by {author.Name}:");
            if (!author.Books.Any())
            {
                Console.WriteLine("No books found for this author.");
                return;
            }

            foreach (var book in author.Books)
            {
                Console.WriteLine($"- {book.Id}. {book.Name} ({book.PageCount} pages)");
            }
        }
    }
}
