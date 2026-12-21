using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce_Cart_Practice
{
    internal class CartItem
    {
        public int ItemID { get; set; }
        public required string ItemName { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
    }
}
