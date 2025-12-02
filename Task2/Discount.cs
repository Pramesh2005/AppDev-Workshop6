using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    public class Discount
    {
        public double FestivalDiscount(double price)
        {
            return price * 0.8; // 20% discount
        }

        public double SeasonalDiscount(double price)
        {
            return price * 0.9; // 10% discount
        }

        public double NoDiscount(double price)
        {
            return price;
        }

        public double CalculateFinalPrice(double price, DiscountStrategy strategy)
        {
            return strategy(price);
        }
    }
}
