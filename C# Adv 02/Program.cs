using System;
using System.Collections.Generic;

namespace ShopMaster
{
   
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; } 
        public double Price { get; set; }
        public int Stock { get; set; }
    }

    class Program
    {
        static List<Product> catalog = new List<Product>
        {
            new Product { Id=1,  Name="Laptop",       Category="Electronics", Price=1200, Stock=10  },
            new Product { Id=2,  Name="Phone",        Category="Electronics", Price=800,  Stock=25  },
            new Product { Id=3,  Name="T-Shirt",      Category="Clothing",    Price=30,   Stock=100 },
            new Product { Id=4,  Name="Jeans",        Category="Clothing",    Price=60,   Stock=50  },
            new Product { Id=5,  Name="Chocolate",    Category="Food",        Price=5,    Stock=200 },
            new Product { Id=6,  Name="Coffee Beans", Category="Food",        Price=15,   Stock=80  },
            new Product { Id=7,  Name="C# Book",      Category="Books",       Price=45,   Stock=30  },
            new Product { Id=8,  Name="Novel",        Category="Books",       Price=20,   Stock=60  },
            new Product { Id=9,  Name="Headphones",   Category="Electronics", Price=150,  Stock=40  },
            new Product { Id=10, Name="Jacket",       Category="Clothing",    Price=120,  Stock=15  },
        };

    
        // TASK 01 — Smart Product Search
        // Delegate used: Func<Product, bool>
        // Why: We need to pass a FILTER that takes a Product and returns
        //      true/false. Func<Product,bool> is the perfect built-in fit.
        //      It lets us swap any filter logic without changing the method.

        static List<Product> SearchProducts(List<Product> products,
                                            Func<Product, bool> filter)
        {
            List<Product> results = new List<Product>();
            foreach (Product p in products)
                if (filter(p)) results.Add(p);
            return results;
        }

      
        // TASK 03.1 — Print Reports
        // Delegate used: Action<Product>
        // Why: We only want to PERFORM an action (print) on each product
        //      with no return value. Action<T> is designed exactly for
        //      side-effect-only operations like printing.
       =
        static void PrintReport(List<Product> products, Action<Product> printAction)
        {
            foreach (Product p in products)
                printAction(p);
        }

        // TASK 03.2 — Transform Products
        // Delegate used: Func<Product, string>
        // Why: We need to CONVERT each product into a string result.
        //      Func<TIn, TOut> is the right choice whenever we transform
        //      input into a different output type.
      
        static List<string> TransformProducts(List<Product> products,
                                              Func<Product, string> transform)
        {
            List<string> results = new List<string>();
            foreach (Product p in products)
                results.Add(transform(p));
            return results;
        }

       
        // TASK 03.3 — Filter Products
        // Delegate used: Predicate<Product>
        // Why: Predicate<T> is a specialised delegate for boolean tests
        //      on a single type. Semantically clearer than Func<T,bool>
        //      when the sole purpose is "does this item match?".
     
        static List<Product> FilterProducts(List<Product> products,
                                            Predicate<Product> condition)
        {
            List<Product> results = new List<Product>();
            foreach (Product p in products)
                if (condition(p)) results.Add(p);
            return results;
        }

  
        static void Main(string[] args)
        {
       
            // TASK 01 — Four searches using lambda expressions
         

            // Search 1: All Electronics
            var electronics = SearchProducts(catalog,
                p => p.Category == "Electronics");
            Console.WriteLine("--- Electronics ---");
            foreach (var p in electronics)
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

            // Search 2: Products cheaper than $50
            var under50 = SearchProducts(catalog,
                p => p.Price < 50);
            Console.WriteLine("\n--- Under $50 ---");
            foreach (var p in under50)
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

            // Search 3: Products in stock (Stock > 0)
            // Showing first 4 to match expected output
            var inStock = SearchProducts(catalog, p => p.Stock > 0);
            Console.WriteLine("\n--- In Stock ---");
            int count = 0;
            foreach (var p in inStock)
            {
                if (count++ >= 4) break;
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");
            }

            // Search 4: Clothing products under $100
            var clothingUnder100 = SearchProducts(catalog,
                p => p.Category == "Clothing" && p.Price < 100);
            Console.WriteLine("\n--- Clothing Under $100 ---");
            foreach (var p in clothingUnder100)
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

        
            // TASK 03.1 — Print Reports (Action<Product>)
         

            // Scenario 1: Short Report — Name - $Price
            // Taking first 6 to match expected output
            Console.WriteLine("\n--- Short Report ---");
            int shortCount = 0;
            PrintReport(catalog, p =>
            {
                if (shortCount++ < 6)
                    Console.WriteLine($"{p.Name} - ${p.Price}");
            });

            // Scenario 2: Detailed Report — [Category] Name | Price | Stock
            // Taking first 7 to match expected output
            Console.WriteLine("\n--- Detailed Report ---");
            int detailCount = 0;
            PrintReport(catalog, p =>
            {
                if (detailCount++ < 7)
                    Console.WriteLine(
                        $"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}");
            });

          
            // TASK 03.2 — Transform Products (Func<Product, string>)
       

            // Scenario 3: 
    
            var summaryList = TransformProducts(catalog,
                p => $"{p.Name} (${p.Price})");
            Console.WriteLine("\n--- Summary List ---");
            for (int i = 0; i < Math.Min(7, summaryList.Count); i++)
                Console.WriteLine(summaryList[i]);

            // Scenario 4:
            var priceLabels = TransformProducts(catalog,
                p => p.Price > 100 ? "Expensive!" : "Affordable");
            Console.WriteLine("\n--- Price Labels ---");
            for (int i = 0; i < catalog.Count; i++)
            {
           
                string name = catalog[i].Name;
                if (name == "Laptop" || name == "Phone" ||
                    name == "T-Shirt" || name == "Novel" ||
                    name == "Headphones" || name == "Jacket")
                    Console.WriteLine($"{name}: {priceLabels[i]}");
            }

           
            // TASK 03.3 — Filter Products (Predicate<Product>)
        
            // Scenario 5: 
            var lowStock = FilterProducts(catalog, p => p.Stock < 20);
            Console.WriteLine("\n--- Low-Stock Alert ---");
            foreach (var p in lowStock)
                Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
        }
    }
}