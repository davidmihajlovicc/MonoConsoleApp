using System;
using System.Collections.Generic;
using System.Text;

namespace MonoProject_1
{
    public class PercentageDiscount: IDiscountable
    {

        public decimal DiscountPercentage { get; private set; }


        public PercentageDiscount(decimal percentage)
        {
            SetDiscount(percentage);
        }
        public void SetDiscount(decimal percentage)
        {
            if (percentage < 0 || percentage > 100)
            {
                DiscountPercentage = 0;
            }
            DiscountPercentage = percentage;
        }
        public void ApplyDiscount(Product product)
        {
             product.Price = (int)(product.Price * (1 - DiscountPercentage / 100));
        }
    }
}
