using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_7_OOP002
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cinema cinema = new Cinema();

            // إدخال 3 تذاكر
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nEnter data for Ticket {i + 1}:");

                Console.Write("Movie Name: ");
                string name = Console.ReadLine();

                Console.Write("Ticket Type (0=Standard, 1=VIP, 2=IMAX): ");
                TicketType type = (TicketType)int.Parse(Console.ReadLine());

                Console.Write("Seat Row (A-Z): ");
                char row = char.Parse(Console.ReadLine());

                Console.Write("Seat Number: ");
                int number = int.Parse(Console.ReadLine());

                Console.Write("Price: ");
                double price = double.Parse(Console.ReadLine());

                Ticket t = new Ticket(name, type, new SeatLocation(row, number), price);
                cinema.AddTicket(t);
            }

            // عرض التذاكر
            Console.WriteLine("\n======= All Tickets =======");

            for (int i = 0; i < 3; i++)
            {
                var t = cinema[i];
                if (t != null)
                {
                    Console.WriteLine(
                        $"Ticket #{t.TicketId} | {t.MovieName} | {t.Type} | Seat: {t.Seat} | Price: {t.Price} EGP | After Tax: {t.PriceAfterTax} EGP"
                    );
                }
            }

            // البحث
            Console.WriteLine("\n======= Search =======");
            Console.Write("Enter movie name: ");
            string search = Console.ReadLine();

            var found = cinema.GetMovie(search);

            if (found != null)
                Console.WriteLine($"Found: {found.MovieName} | Seat: {found.Seat} | Price: {found.Price}");
            else
                Console.WriteLine("Movie not found");

            // إجمالي التذاكر
            Console.WriteLine("\n======= Statistics =======");
            Console.WriteLine($"Total Tickets Sold: {Ticket.GetTotalTicketsSold()}");

            // Booking references
            Console.WriteLine("\nBooking Reference 1: " + BookingHelper.GenerateBookingReference());
            Console.WriteLine("Booking Reference 2: " + BookingHelper.GenerateBookingReference());

            // Discount
            double total = BookingHelper.CalcGroupDiscount(5, 80);
            Console.WriteLine($"\nGroup Discount (5 tickets × 80): {total} EGP");
        }
    }
}
