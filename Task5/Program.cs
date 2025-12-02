namespace Task5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //List of Cashier Sales
            List<CashierSales> cashierSalesList = new List<CashierSales>
        {
            new CashierSales { Name = "Asha", Sales = 4500 },
            new CashierSales { Name = "Bimal", Sales = 5200 },
            new CashierSales { Name = "Kiran", Sales = 6100 },
            new CashierSales { Name = "Riya", Sales = 3000 }
        };

            // Aggregation using LINQ
            int totalCashiers = cashierSalesList.Count();
            double totalSales = cashierSalesList.Sum(c => c.Sales);
            double highest = cashierSalesList.Max(c => c.Sales);
            double lowest = cashierSalesList.Min(c => c.Sales);
            double average = cashierSalesList.Average(c => c.Sales);

            Console.WriteLine("====Supermarket Sales=====:");
            Console.WriteLine($"Total Cashiers: {totalCashiers}");
            Console.WriteLine($"Total Sales: Rs. {totalSales}");
            Console.WriteLine($"Highest Sale: Rs. {highest}");
            Console.WriteLine($"Lowest Sale: Rs. {lowest}");
            Console.WriteLine($"Average Sale: Rs. {average}");


            //Applicant Check using Quantifier Operators
            List<Applicant> applicants = new List<Applicant>
        {
            new Applicant { Name = "Hari", Age = 19 },
            new Applicant { Name = "Sita", Age = 22 },
            new Applicant { Name = "Bikash", Age = 17 },
            new Applicant { Name = "Mina", Age = 20 }
        };

            bool anyUnder18 = applicants.Any(a => a.Age < 18);
            bool allAbove16 = applicants.All(a => a.Age > 16);

            Console.WriteLine("=====Election Commission Office====:");
            Console.WriteLine($"Any applicant under 18? {anyUnder18}");
            Console.WriteLine($"Are all applicants above 16? {allAbove16}");

            List<Music> songs = new List<Music>
        {
            new Music { Title = "Let Down", DurationInSeconds = 298 },
            new Music { Title = "All Too Well", DurationInSeconds = 329 },
            new Music { Title = "Ditto", DurationInSeconds = 184 },
            new Music { Title = "Ghost Town", DurationInSeconds = 270 }
        };

            // First and Last songs
            var firstSong = songs.First();
            var lastSong = songs.Last();

            // First song above 4 minutes (4 min = 240 sec)
            var firstAbove4Min = songs.First(s => s.DurationInSeconds > 240);

            // Safe search: song longer than 10 minutes (600 sec)
            var longerThan10Min = songs.FirstOrDefault(s => s.DurationInSeconds > 600);

            Console.WriteLine("====Music App====:");
            Console.WriteLine($"First Song: {firstSong.Title}");
            Console.WriteLine($"Last Song: {lastSong.Title}");
            Console.WriteLine($"First Song above 4 minutes: {firstAbove4Min.Title}");

            if (longerThan10Min == null)
                Console.WriteLine("No song longer than 10 minutes found.");
            else
                Console.WriteLine($"Song longer than 10 mins: {longerThan10Min.Title}");
        }
    }
}
