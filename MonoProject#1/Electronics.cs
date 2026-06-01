using System;
using System.Collections.Generic;
using System.Text;

namespace MonoProject_1
{
    public class Electronics : Product
    {
        public override int Id { get; }
        public override string Name { get; set; }
        public override decimal Price { get; set; }
        public override int StockQuantity { get; set; }

        public int WarrantyYears { get; set; }
        
        public Electronics() { }
        public Electronics(int id,string name, decimal price, int stockQuantity, int warrantyYears)
        {
            Id = id;
            Name = name;
            Price = price;
            StockQuantity = stockQuantity;
            WarrantyYears = warrantyYears;
        }   

        public override string DisplayInfo()
        {
            return $"ID: {Id} Electronics: {Name}, Price: {Price}, Stock: {StockQuantity}, Warranty: {WarrantyYears} years";
        }
    }
}
