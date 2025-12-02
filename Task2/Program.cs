using System;

namespace Task2
{
    class Program
    {
        static void Main(string[] args)
        {
            // \ Arithmetic Delegate 
            Arithmetic arithmetic = new Arithmetic();
            Calculation calc;

            Console.WriteLine("Using Arithmetic");

            calc = arithmetic.Add;
            Console.WriteLine("Add: " + calc(5, 3));

            calc = arithmetic.Sub;
            Console.WriteLine("Sub: " + calc(10, 4));

            //  Discount Delegate 
            Discount discount = new Discount();
            DiscountStrategy disc;

            double price = 1000;
            Console.WriteLine("\nDiscount Calculation");
            Console.WriteLine("Original Price: Rs. " + price);

            disc = discount.FestivalDiscount;
            Console.WriteLine("Festival Discount: Rs. " + discount.CalculateFinalPrice(price, disc));

            disc = discount.SeasonalDiscount;
            Console.WriteLine("Seasonal Discount: Rs. " + discount.CalculateFinalPrice(price, disc));

            disc = discount.NoDiscount;
            Console.WriteLine("No Discount: Rs. " + discount.CalculateFinalPrice(price, disc));

            Console.WriteLine("Lambda 30% Discount: Rs. " +
                discount.CalculateFinalPrice(price, p => p * 0.7));

            Console.ReadLine();
        }
    }
}
