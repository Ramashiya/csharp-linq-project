using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;

enum Category
{
    Electronics,
    Accessories,
    Furniture
}

class Product
{
    public string Name { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public Category Category { get; set; }

    public static int TotalProducts;
   
    public Product(string name, Category category, decimal price,int quantity)
    {
        Name = name;
        Category = category;
        Price = price;
        Quantity = quantity;
        TotalProducts++;
    }
}

class Program
{
    static void Main()
    {
        var products = new List<Product> {
        new Product("Laptop",Category.Electronics,15000m,5),
        new Product("Smartphone", Category.Electronics, 5000m, 2),
        new Product("Mouse",Category.Accessories, 250m, 50),
        new Product("Desk", Category.Furniture, 900m, 10),
        new Product("Monitor",  Category.Electronics, 2500m, 6),
        new Product("Keyboard",  Category.Accessories,800m, 0)
        };

        var InStock = products.Count(I => I.Quantity > 0);
        var OutStock = products.Count(O => O.Quantity == 0);  
        var Electronics = products.Where(E => E.Category == Category.Electronics);
        var productCosting = products.FirstOrDefault(F => F.Price > 10000);
        var any = products.Any(A => A.Price < 500);
        var TotalProducts = products.Sum(T => T.Price * T.Quantity);

        Console.WriteLine($"Products in Stock: {InStock}");
        Console.WriteLine($"Products out of Stock: {OutStock}");

        Console.WriteLine("Electronic Products:");
        foreach (var electronic in Electronics)
        {
            Console.WriteLine($"- {electronic.Name}, Price: {electronic.Price}, Quantity: {electronic.Quantity}");
        }

        if (productCosting != null)
        {
            Console.WriteLine($"First Product over 10000: {productCosting.Name}, Price: {productCosting.Price}");
        }
        else
        {
            Console.WriteLine("No product costs more than R10000");
        }

        Console.WriteLine($"Any product less than 500? : {any}");
        Console.WriteLine($"Total Inventory Value: {TotalProducts}");
        Console.WriteLine($"Total Product objects: {Product.TotalProducts}");








    }
}
