using System.Globalization;

namespace Ecommerce_Cart_Practice
{
    internal class Program
    {
        static readonly decimal freeShippingLimit = 500m;
        static readonly decimal standardShippingFee = 49.90m;
        static void Main(string[] args)
        {

            ECommerceCartProgress();

        }

        private static void ECommerceCartProgress()
        {
            List<decimal> prices = new List<decimal> { };
            while (true)
            {
                Console.WriteLine("Sepete ürün ekleyiniz: (Çıkmak için 'done' yazın!)");
                var enteredPrice = Console.ReadLine();
                if (enteredPrice.Trim().ToLower() != "done")
                {
                    if (decimal.TryParse(enteredPrice, System.Globalization.NumberStyles.Number,
                        CultureInfo.InvariantCulture, out decimal newPrice) && newPrice > 0)
                    {
                        prices.Add(newPrice);
                    }
                    else
                    {
                        Console.WriteLine("Please do right!");
                    }
                }
                else
                { break; }
            }
            decimal totalPrice = CalculateCartTotal(prices);
            decimal shippingFee = CalculateShippingFee(totalPrice);
            decimal totalAmount = GetTotalAmount(totalPrice, shippingFee);
            DisplayTotalAmount(totalPrice, shippingFee, totalAmount);
        }

        private static void DisplayTotalAmount(decimal totalPrice, decimal shippingFee, decimal totalAmount)
        {
            if (totalPrice <= 0)
            {
                Console.WriteLine("Cart is empty or invalid total!");
                return;
            }

            Console.WriteLine($"Your shipping fee is {shippingFee} TL. Total amount: {totalAmount}.");
        }

        private static decimal GetTotalAmount(decimal totalPrice, decimal shippingFee)
        {
            return shippingFee + totalPrice;
        }

        public static decimal CalculateShippingFee(decimal totalAmount)
        {
            if (totalAmount >= freeShippingLimit)
            {
                return 0;
            }
            return standardShippingFee;
        }

        public static decimal CalculateCartTotal(List<decimal> prices)
        {
            decimal totalPrices = 0;
            foreach (decimal price in prices)
            {
                totalPrices += price;
            }
            return totalPrices;

        }
    }
}
