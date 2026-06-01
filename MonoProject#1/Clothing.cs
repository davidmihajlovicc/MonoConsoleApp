using System;
using System.Collections.Generic;
using System.Text;

namespace MonoProject_1
{
    public class Clothing : Product
    {

        public override int Id { get; }
        public override string Name { get; set; }
        public override decimal Price { get; set; }
        public override int StockQuantity { get; set; }

        public string Size { get; set; }

        public string Color { get; set; }

        public Clothing() { }
        public Clothing(int id,string name, decimal price, int stockQuantity, string size, string color)
        {
            Id = id;
            Name = name;
            Price = price;
            StockQuantity = stockQuantity;
            Size = size;
            Color = color;
        }

        public override string DisplayInfo()
        {
            return $"ID: {Id} Clothing: {Name}, Price: {Price}, Stock: {StockQuantity}, Size: {Size}, Color: {Color}";
        }
    }
}
