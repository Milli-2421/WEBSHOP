using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WEBSHOP.ProductData
{
    public class Electronic: Product
    {
        public int WarrantyInyear;
        public virtual string ProductDetails()
        {
            return $"   yessssssssssss  {Name}   {WarrantyInyear}     {Brand}. price  is {Price}";
                
        }
    }
}
