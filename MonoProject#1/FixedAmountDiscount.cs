using System;
using System.Collections.Generic;
using System.Text;

namespace MonoProject_1
{
    public class FixedAmountDiscount: IDiscountable
    {
        public decimal FixedDiscount { get; private set; }


        public FixedAmountDiscount(decimal discountAmount)
        {
            SetDiscount(discountAmount);
        }
        public void SetDiscount(decimal discountAmount)
        {
            if (discountAmount < 0)
            {
                FixedDiscount = 0;
            }
            FixedDiscount = discountAmount;
        }
        public void ApplyDiscount(Product product)
        {
            product.Price -= FixedDiscount;
        }
    
    }
}
