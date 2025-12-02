namespace Task3
{
    internal class Program
    {
        // Method that accepts an array and a condition delegate
        static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
        {
            foreach (var number in numbers)
            {
                if (condition(number))
                {
                    Console.Write(number + " ");
                }
            }
            Console.WriteLine();
        }

        static void Main()
        {
            int[] numbers = { 3, 4, 7, 12, 15, 18, 20,85,24,25 };

            // Print only even numbers
            Console.WriteLine("Even Numbers:");
            ProcessNumbers(numbers, n => n % 2 == 0);

            // Print numbers greater than 10
            Console.WriteLine("Numbers greater than 10:");
            ProcessNumbers(numbers, n => n > 10);

           
        }
    }
}
