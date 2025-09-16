

using System.Collections;
using System.ComponentModel.DataAnnotations;
using WEBSHOP.ProductData;

namespace WEBSHOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> inventory = new List<Product>();
            {
                new Book { Name = "PP", Brand = "PoPo", Price = 12.2, Author = "ABCD" };
                new Electronic { Name = "ooooP", Brand = "iphone", Price = 212.2, WarrantyInyear = 2 };
                new Clothing { Name = "sdsdPP", Brand = "PossPo", Price = 12.2, Size = "s" };
            }
            ;
            bool running = true;
            while (running)
            {
                Console.WriteLine("=== Tamims WebShop Admin panel ===");
                Console.WriteLine("[1]. Lägg till producter ");
                Console.WriteLine("[2]. Lista producter ");
                Console.WriteLine("[3].Antal producter ");
                Console.WriteLine("[4]. Total värde ");
                Console.WriteLine("[5]. Ändra global rabatt ");
                Console.WriteLine("[6]. Avsluta");


                Console.WriteLine("choice.................");

                int Choice = int.Parse(Console.ReadLine());
                switch (Choice)
                {
                    case 1:
                        AddProductToMenu(inventory);
                        break;
                    case 2:
                        ListProducts(inventory);
                        break;
                    case 3:
                        Console.WriteLine(Product.TotalCount);
                        break;
                    case 4:
                        CalculateTotalValue
                        Console.WriteLine(" "+ CalculateTotalValue(inventroy)");
                        break;
                    case 5:
                        Console.WriteLine("Du valde 5");
                        break;
                    case 6:
                        Console.WriteLine("Du valde 6");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invailed choice");
                        break;

                }
            }
               static void AddProductToMenu(List<Product> inventroy)
                {
                Console.WriteLine("[1]. Book");
                Console.WriteLine("[2]. Electronics");
                Console.WriteLine("[3]. Clothing");
                
                
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Book b = new Book();
                        FillCommonFields(b); 
                        Console.WriteLine("Author: ");
                        b.Author = Console.ReadLine();
                        inventroy.Add(b);
                        break;
                    case 2:
                        Electronic e = new Electronic();
                        FillCommonFields(e);
                        Console.WriteLine("Waranty (Years): ");
                        e.WarrantyInyear = int.Parse(Console.ReadLine());
                        inventroy.Add(e);
                        break;
                    case 3:
                        Clothing c = new Clothing();
                        Console.WriteLine("Size ");
                        c.Size = Console.ReadLine();
                        inventroy.Add(c);
                        break;
                    default:
                        break;

                }

            }
            static void FillCommonFields(Product p)
            {
                Console.WriteLine("Name: ");
                p.Name = Console.ReadLine();
                Console.WriteLine("Brand: ");
                p.Brand = Console.ReadLine();
                Console.WriteLine("Price: ");
                p.Price = double.Parse(Console.ReadLine());


            }
          static void ListProducts(List<Product> products)
            { 
            foreach (Product p in products)
                {
                    Console.WriteLine(p.ProductDetails());

                }

      
            }
            static double CalculateTotalValue(List<Product> products)
            {
                double sum = 0;
                foreach (Product p in products)
                {
                    sum += p.Price;

                }


            }


            }
    }
    }
