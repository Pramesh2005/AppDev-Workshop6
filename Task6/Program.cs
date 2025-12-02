namespace Task6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Booking> bookings = new List<Booking>
        {
            new Booking { CustomerName = "Aman", Destination = "Bangkok", Price = 15000, DurationInDay = 5, IsInternational = true },
            new Booking { CustomerName = "Riya", Destination = "Pokhara", Price = 8000, DurationInDay = 3, IsInternational = false },
            new Booking { CustomerName = "Suman", Destination = "Dubai", Price = 45000, DurationInDay = 7, IsInternational = true },
            new Booking { CustomerName = "Kriti", Destination = "Lumbini", Price = 12000, DurationInDay = 2, IsInternational = false },
            new Booking { CustomerName = "Bimal", Destination = "Chitwan", Price = 11000, DurationInDay = 5, IsInternational = false }
        };

            var filtered = bookings
                .Where(b => b.Price > 10000 && b.DurationInDay > 4);

            var transformed = filtered
                .Select(b => new
                {
                    b.CustomerName,
                    b.Destination,
                    Category = b.IsInternational ? "International" : "Domestic",
                    b.Price
                });

            var sorted = transformed
                .OrderBy(t => t.Category == "International" ? 1 : 0)
                .ThenBy(t => t.Price);

            foreach (var t in sorted)
            {
                Console.WriteLine("TOUR DETAILS");
                Console.WriteLine($"Customer:     {t.CustomerName}");
                Console.WriteLine($"Destination:  {t.Destination}");
                Console.WriteLine($"Category:     {t.Category}");
                Console.WriteLine($"Price:        Rs. {t.Price}");
                Console.WriteLine();
            }
        }
    }
}
