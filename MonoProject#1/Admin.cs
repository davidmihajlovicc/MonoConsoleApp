using System;
using System.Collections.Generic;
using System.Text;

namespace MonoProject_1
{
    public class Admin: User
    {

        private List<Product> products;

        public Admin() { }
        public Admin(string name, decimal balance, List<Product> products, Role role) : base(name, balance, role)
        {
            this.products = products;
        }

        public void AddProduct(Product product)
        {
            products.Add(product);
        }
        public void RemoveProduct(Product product)
        {
            products.Remove(product);
        }

        public void SetDiscount(Product product, IDiscountable discount)
        {
            discount.ApplyDiscount(product);
        }
    }
}
