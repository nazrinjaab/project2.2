
using Library.Domain.Entities.Common;
using Library.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Persistence.Services
{
    public class ReservationService
    {
        private readonly AppDbContext _context = new AppDbContext();

        public void ReserveBook()
        {
            Console.Write("Enter Book ID: ");
            int id = int.Parse(Console.ReadLine());
            var book = _context.Books.Find(id);
           

            if (book == null)
            {
                Console.WriteLine(" Book not found!");
                return;
            }


            Console.Write("Enter FinCode: ");
            string fin = Console.ReadLine();

            Console.Write("Enter start date (yyyy-MM-dd): ");
            DateTime start = DateTime.Parse(Console.ReadLine());

            Console.Write("Enter end date (yyyy-MM-dd): ");
            DateTime end = DateTime.Parse(Console.ReadLine());

            if (end <= start)
            {
                Console.WriteLine("End date must be after start date!");
                return;
            }

            // optional: a user can only reserve max 3 books
            int activeCount = _context.ReservedItems.Count(r => r.FinCode == fin && r.Status != Status.Completed && r.Status != Status.Canceled);
            if (activeCount >= 3)
            {
                Console.WriteLine("You cannot reserve more than 3 books at the same time!");
                return;
            }

            var reserved = new ReservedItem
            {
                FinCode = fin,
                BookId = id,
                StartDate = start,
                EndDate = end,
                Status = Status.Confirmed
            };

            _context.ReservedItems.Add(reserved);
            _context.SaveChanges();
            Console.WriteLine("Reservation successfully created!");

        }

        public void ShowReservations()
        {
            var list = _context.ReservedItems.Include(r => r.Book).OrderBy(r => r.Status).ToList();
            if (!list.Any())
            {
                Console.WriteLine("No reservations found.");
                return;
            }

            Console.WriteLine("\n--- Reservation List ---");
            foreach (var item in list)
            {
                Console.WriteLine($"{item.Id} | {item.FinCode} | {item.Book?.Name} | {item.Status} | {item.StartDate:yyyy-MM-dd} → {item.EndDate:yyyy-MM-dd}");
            }
        }

        public void ChangeStatus()
        {
            Console.Write("Enter Reservation ID: ");
            int id = int.Parse(Console.ReadLine());
            var res = _context.ReservedItems.Find(id);

            if (res == null)
            {
                Console.WriteLine(" Reservation not found!");
                return;
            }

            Console.Write("Select new status (0-Confirmed,1-Started,2-Completed,3-Canceled): ");
            Status status = (Status)int.Parse(Console.ReadLine());

            res.Status = status;
            _context.SaveChanges();
            Console.WriteLine("Reservation status successfully updated!");
        }

        public void ShowUserReservations()
        {
            Console.Write("Enter FinCode: ");
            string fin = Console.ReadLine();

            var list = _context.ReservedItems.Include(r => r.Book).Where(r => r.FinCode == fin).ToList();
            if (!list.Any())
            {
                Console.WriteLine("No reservations found for this user.");
                return;
            }

            Console.WriteLine($"\nReservations for {fin}:");
            foreach (var item in list)
            {
                Console.WriteLine($"{item.Id} | {item.Book?.Name} | {item.Status} | {item.StartDate:yyyy-MM-dd} - {item.EndDate:yyyy-MM-dd}");
            }
        }
    }
}
