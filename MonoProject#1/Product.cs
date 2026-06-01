using System;
using System.Collections.Generic;
using System.Text;

namespace MonoProject_1
{
    public abstract class Product
    {

        public abstract int Id { get; }
        public abstract string Name { get; set; }
        public abstract decimal Price { get; set; }

        public abstract int StockQuantity { get; set; }

        public virtual string DisplayInfo()
        {
            return $"ID: {Id} Product: {Name}, Price: {Price}, Stock: {StockQuantity}";
        }
    }
}
