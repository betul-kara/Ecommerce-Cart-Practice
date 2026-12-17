using System.Globalization;

namespace Ecommerce_Cart_Practice
{
    internal class Program
    {
        static readonly decimal freeShippingLimit = 500m;
        static readonly decimal standardShippingFee = 49.90m;
        static void Main(string[] args)
        {
            List<decimal> prices = new List<decimal> { 120.50m, 85.00m, 310.00m };
            decimal totalPrices = 0;
            foreach (decimal price in prices)
            {
                totalPrices += price;

            }

            if (totalPrices > 0)
            {
                decimal shippingFee = CalculateShippingFee(totalPrices);
                decimal totalAmount = shippingFee + totalPrices;
                Console.WriteLine($"Your shipping fee is {shippingFee} TL. Total amount: {totalAmount}.");
            }
            else
            {
                Console.WriteLine("Cart is empty or invalid total!");
            }
        }
        public static decimal CalculateShippingFee(decimal totalAmount)
        {
            if (totalAmount >= freeShippingLimit)
            {
                return 0;
            }
            return standardShippingFee;
        }
    }
}
