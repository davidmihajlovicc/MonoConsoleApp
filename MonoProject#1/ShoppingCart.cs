using System;
using System.Collections.Generic;
using System.Text;

namespace MonoProject_1
{
    public class ShoppingCart
    {

        List<Product> products;
        

        public ShoppingCart()
        {
            products = new List<Product>();
        }

        public void AddProduct(Product product, int quantity)
        {
            for (int i = 0; i < quantity; i++)
            {
                products.Add(product);
            }
            product.StockQuantity -= quantity;
        }


        public void RemoveProduct(Product product, int quantity)
        {
            for (int i = 0; i < quantity; i++)
            {
                products.Remove(product);
            }
            product.StockQuantity += quantity;
        }

        public decimal GetTotalPrice()
        {
            decimal total = 0;
            foreach (var product in products)
            {
                total += product.Price;
            }
            return total;
        }

        public string DisplayInfo()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Shopping Cart:");
            foreach (var product in products)
            {
                sb.AppendLine(product.DisplayInfo());
            }
            sb.AppendLine($"Total Price: {GetTotalPrice()}");
            return sb.ToString();
        }
    }
}
