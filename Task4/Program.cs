namespace Task4
{
    internal class Program
    {
        static void Main()
        {
            /*Selecting/Projection
            List of Integrers*/
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

            //Using LINQ Select to Square each number
            var squaredNumbers = numbers.Select(n => n * n);

            //Printing the values
            Console.WriteLine("Squared numbers:");
            foreach (var num in squaredNumbers)
            {
                Console.WriteLine(num);
            }

            //Filtering where
            List<Book> books = new List<Book>
        {
            new Book { Title = "C#", Price = 600 },
            new Book { Title = "Python", Price = 1800 },
            new Book { Title = "Java", Price = 900 },
            new Book { Title = "Database", Price = 2000 },
        };

            //Filter books with price over 1000
            var premiumBooks = books.Where(b => b.Price > 1000);

            // Print premium books
            Console.WriteLine("Premium Books:");
            foreach (var book in premiumBooks)
            {
                Console.WriteLine($"{book.Title} - Rs. {book.Price}");
            }
            ;

            //Sorting (OrderBy/OrderByDescending)
            List<Student> students = new List<Student>
        {
            new Student { Name = "Nishant" },
            new Student { Name = "Saurav" },
            new Student { Name = "Anusha" },
            new Student { Name = "Aayush" },
            new Student { Name = "David" },
            new Student { Name = "Roshan" },
            new Student { Name = "Arjun" },
            new Student { Name = "Binita" },
            new Student { Name = "Gaurav" },
            new Student { Name = "Anuj" },
        };

            //Sorting names alphabetically
            var sortedStudents = students.OrderBy(s => s.Name);
            Console.WriteLine("Sorted Students:");
            foreach (var student in sortedStudents)
            {
                Console.WriteLine(student.Name);
            }
        }
    }
}
