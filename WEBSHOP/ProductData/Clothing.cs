using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WEBSHOP.ProductData
{
    public class Clothing: Product
    {
        public string Size;
        public virtual string ProductDetails()
        {
            return $" yessssssssssss  {Name}   {Size}    {Brand}. price  is {Price}";

        }
    }

}
