using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    // TourBooking class for the travel company
    public class TourBooking
    {
        public string CustomerName { get; set; }
        public string Destination { get; set; }
        public double Price { get; set; }
        public int DurationInDays { get; set; }
        public bool IsInternational { get; set; }
    }

    // Projected class for report
    public class TourSummary
    {
        public string CustomerName { get; set; }
        public string Destination { get; set; }
        public string Category { get; set; } // "Domestic" or "International"
        public double Price { get; set; }   // Include price for sorting
    }

    static void Main()
    {
        // Sample list of tour bookings with new names and destinations
        List<TourBooking> bookings = new List<TourBooking>
        {
            new TourBooking { CustomerName = "Anita", Destination = "America", Price = 28000, DurationInDays = 7, IsInternational = true },
            new TourBooking { CustomerName = "Kiran", Destination = "Itahari", Price = 9000, DurationInDays = 3, IsInternational = false },
            new TourBooking { CustomerName = "Deepak", Destination = "Darjeeling", Price = 13000, DurationInDays = 5, IsInternational = false },
            new TourBooking { CustomerName = "Neha", Destination = "Japan", Price = 32000, DurationInDays = 6, IsInternational = true },
            new TourBooking { CustomerName = "Ramesh", Destination = "Dharan", Price = 14000, DurationInDays = 5, IsInternational = false },
            new TourBooking { CustomerName = "Priya", Destination = "London", Price = 25000, DurationInDays = 8, IsInternational = true }
        };

        // LINQ query: filter, project, and sort
        var report = bookings
            .Where(b => b.Price > 10000 && b.DurationInDays > 4) // Filter
            .Select(b => new TourSummary
            {
                CustomerName = b.CustomerName,
                Destination = b.Destination,
                Category = b.IsInternational ? "International" : "Domestic",
                Price = b.Price
            })
            .OrderBy(r => r.Category)   // Domestic first
            .ThenBy(r => r.Price)       // Then by price
            .ToList();

        // Display the report
        Console.WriteLine("Tour Summary Report:\n");
        foreach (var tour in report)
        {
            Console.WriteLine($"Customer: {tour.CustomerName}");
            Console.WriteLine($"Destination: {tour.Destination}");
            Console.WriteLine($"Category: {tour.Category}");
            Console.WriteLine($"Price: Rs.{tour.Price}");
            Console.WriteLine(new string('-', 30));
        }
    }
}