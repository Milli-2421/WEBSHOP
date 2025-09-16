using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WEBSHOP.ProductData
{
    public class Book: Product

    {
        public string Author;
        public virtual string ProductDetails()
        {
            return $"The Boook {Name} Was written by {Author} and pubblished by {Brand}. price of the book is {Price}";

        }
    }
}
