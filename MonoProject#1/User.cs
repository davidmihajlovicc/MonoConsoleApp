using System;
using System.Collections.Generic;
using System.Text;

namespace MonoProject_1
{
    public class User
    {
        public ShoppingCart ShoopingCart { get; private set; }

        public string Name { get; set; }
        public decimal Balance { get; private set; }

        public Role Role { get; set; }

        public User()
        {
            Name = string.Empty;
            Balance = 0;
            ShoopingCart = new ShoppingCart();
            Role = Role.User;
        }
        public User(string name, decimal balance, Role role)
        {
            Name = name;
            if(balance < 0)
            {
                Balance = 0;
            }
            Balance = balance;
            ShoopingCart = new ShoppingCart();
            Role = role;
        }


        public void SetBalance(decimal amount)
        {
            if (amount < 0)
            {
                Balance = 0;
            }
            Balance = amount;
        }

        public string DisplayInfo()
        {
            return $"User: {Name}, Balance: {Balance}";
        }
        public void AddToCart(Product product, int quantity)
        {
            ShoopingCart.AddProduct(product, quantity);
        }

        public void RemoveFromCart(Product product, int quantity)
        {
            ShoopingCart.RemoveProduct(product, quantity);
        }

        public void Checkout()
        {
            decimal totalPrice = ShoopingCart.GetTotalPrice();
            if (Balance >= totalPrice)
            {
                Balance -= totalPrice;
                Console.WriteLine($"Checkout successful! Total price: {totalPrice}. Remaining balance: {Balance}");
            }
            else
            {
                Console.WriteLine($"Insufficient balance. Total price: {totalPrice}, Your balance: {Balance}");
            }
        }

    }
}
