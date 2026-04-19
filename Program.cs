using System;
using System.Collections.Generic;
using System.Linq;

class Product
{
    public int ProductID { get; set; }
    public string ProductName { get; set; }
    public string Category { get; set; }
    public decimal UnitPrice { get; set; }
    public int UnitsInStock { get; set; }
}

class Customer
{
    public string CompanyName { get; set; }
    public string Country { get; set; }
    public decimal TotalOrderValue { get; set; }
}

class Program
{
    static void Main()
    {
        var products = new List<Product>
        {
            new Product { ProductID = 1, ProductName = "Laptop", Category = "Electronics", UnitPrice = 1000, UnitsInStock = 5 },
            new Product { ProductID = 2, ProductName = "Phone", Category = "Electronics", UnitPrice = 500, UnitsInStock = 10 },
            new Product { ProductID = 3, ProductName = "Tablet", Category = "Electronics", UnitPrice = 700, UnitsInStock = 8 },
            new Product { ProductID = 4, ProductName = "Shirt", Category = "Clothes", UnitPrice = 50, UnitsInStock = 20 },
            new Product { ProductID = 5, ProductName = "Pants", Category = "Clothes", UnitPrice = 80, UnitsInStock = 15 },
            new Product { ProductID = 6, ProductName = "Fish", Category = "Seafood", UnitPrice = 30, UnitsInStock = 0 },
            new Product { ProductID = 7, ProductName = "Shrimp", Category = "Seafood", UnitPrice = 60, UnitsInStock = 5 },
            new Product { ProductID = 18, ProductName = "Watch", Category = "Accessories", UnitPrice = 200, UnitsInStock = 7 }
        };

        var customers = new List<Customer>
        {
            new Customer { CompanyName = "ABC", Country = "USA", TotalOrderValue = 2000 },
            new Customer { CompanyName = "XYZ", Country = "UK", TotalOrderValue = 1500 },
            new Customer { CompanyName = "DEF", Country = "Germany", TotalOrderValue = 1000 },
            new Customer { CompanyName = "LMN", Country = "USA", TotalOrderValue = 1200 },
            new Customer { CompanyName = "OPQ", Country = "France", TotalOrderValue = 900 }
        };

        // 1
        var top3 = products.OrderByDescending(p => p.UnitPrice).Take(3);

        // 2
        var page2 = products.Skip(5).Take(5);

        // 3
        var takeWhile = products.OrderBy(p => p.UnitPrice)
                                .TakeWhile(p => p.UnitPrice < 25);

        // 4
        var allSeafoodInStock = products
            .Where(p => p.Category == "Seafood")
            .All(p => p.UnitsInStock > 0);

        // 5
        int[] ids = { 3, 9, 13, 18 };
        var contains9 = ids.Contains(9);

        // 6
        var groupCount = products
            .GroupBy(p => p.Category)
            .Select(g => new { Category = g.Key, Count = g.Count() });

        // 7
        var groupNames = products
            .GroupBy(p => p.Category)
            .Select(g => new { Category = g.Key, Names = g.Select(p => p.ProductName) });

        // 8
        var categoriesMoreThan3 = products
            .GroupBy(p => p.Category)
            .Where(g => g.Count() > 3)
            .Select(g => g.Key);

        // 9
        var customerGroups =
            from c in customers
            group c by c.Country into g
            select new
            {
                Country = g.Key,
                Count = g.Count(),
                TotalOrderValue = g.Sum(x => x.TotalOrderValue)
            };

        // 10
        var totalStock = products.Sum(p => p.UnitsInStock);

        // 11
        var cheapest = products.Min(p => p.UnitPrice);
        var expensive = products.Max(p => p.UnitPrice);

        // 12
        var categories = products.Select(p => p.Category).Distinct();

        // 13
        int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
        int[] setB = { 3, 6, 9, 12, 15, 13 };
        var diff = setA.Except(setB);

        // 14
        string[] list1 = { "Germany", "France", "UK", "Spain" };
        string[] list2 = { "france", "SPAIN", "Italy" };

        var diffCountries = list1
            .Where(x => !list2.Any(y => y.Equals(x, StringComparison.OrdinalIgnoreCase)));

        // 15
        var dict = products.ToDictionary(p => p.ProductID);
        var product18 = dict[18];

        // 16
        var firstOver50 = products.First(p => p.UnitPrice > 50);

        // 17
        var safeFirst = products.FirstOrDefault(p => p.UnitPrice > 500);

        // 18
        var table7 = Enumerable.Range(1, 10).Select(x => 7 * x);

        // 19
        var evens = Enumerable.Range(1, 30).Where(x => x % 2 == 0);

        // 20
        var concat = products.Select(p => p.ProductName).Take(3)
            .Concat(customers.Select(c => c.CompanyName).Take(3));

        // 21
        var pairing = products.Zip(customers,
            (p, c) => $"{p.ProductName} sold to {c.CompanyName}");
    }
}