using System.Globalization;

namespace Ecommerce_Cart_Practice
{
    internal class Program
    {
        static readonly decimal freeShippingLimit = 500m;
        static readonly decimal standardShippingFee = 49.90m;
        static void Main(string[] args)
        {

            Console.WriteLine("Enter the cart total:");

            if (decimal.TryParse(Console.ReadLine(), System.Globalization.NumberStyles.Number, CultureInfo.InvariantCulture,
                out decimal cartTotal) && cartTotal > 0)
            {
                decimal shippingFee = CalculateShippingFee(cartTotal);
                decimal totalAmount = shippingFee + cartTotal;
                Console.WriteLine($"Your shipping fee is {shippingFee} TL. Total amount: {totalAmount}.");
            }
            else
            {
                Console.WriteLine("Invalid input!");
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
