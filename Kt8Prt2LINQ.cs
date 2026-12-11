using System;
using System.Collections.Generic;
using System.Linq;

class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public decimal Price { get; set; }
}

class Order
{
    public int Id { get; set; }
    public string CustomerName { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

class Program
{
    static void Main()
    {
        // Список товаров
        List<Product> products = new List<Product>()
        {
            new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200 },
            new Product { Id = 2, Name = "Mouse", Category = "Electronics", Price = 25 },
            new Product { Id = 3, Name = "Chair", Category = "Furniture", Price = 150 },
            new Product { Id = 4, Name = "Table", Category = "Furniture", Price = 250 },
            new Product { Id = 5, Name = "Keyboard", Category = "Electronics", Price = 80 },
            new Product { Id = 6, Name = "Monitor", Category = "Electronics", Price = 300 }
        };

        // Список заказов
        List<Order> orders = new List<Order>()
        {
            new Order { Id = 1, CustomerName = "Alex", ProductId = 1, Quantity = 1 },
            new Order { Id = 2, CustomerName = "Maria", ProductId = 2, Quantity = 2 },
            new Order { Id = 3, CustomerName = "Alex", ProductId = 3, Quantity = 1 },
            new Order { Id = 4, CustomerName = "John", ProductId = 4, Quantity = 1 },
            new Order { Id = 5, CustomerName = "Maria", ProductId = 5, Quantity = 3 },
            new Order { Id = 6, CustomerName = "John", ProductId = 6, Quantity = 2 },
            new Order { Id = 7, CustomerName = "Alex", ProductId = 2, Quantity = 1 }
        };

        // 1. Товары дороже 100, сортировка по убыванию цены
        Console.WriteLine("ТОВАРЫ ДОРОЖЕ 100:");

        var expensiveProducts = products
            .Where(p => p.Price > 100)
            .OrderByDescending(p => p.Price);

        foreach (var product in expensiveProducts)
        {
            Console.WriteLine(product.Name + " - " + product.Price);
        }

        // 2. Названия товаров по алфавиту
        Console.WriteLine("\nНАЗВАНИЯ ТОВАРОВ:");

        var productNames = products
            .Select(p => p.Name)
            .OrderBy(name => name);

        foreach (var name in productNames)
        {
            Console.WriteLine(name);
        }

        // 3. Уникальные имена покупателей
        Console.WriteLine("\nПОКУПАТЕЛИ:");

        var customers = orders
            .Select(o => o.CustomerName)
            .Distinct();

        foreach (var customer in customers)
        {
            Console.WriteLine(customer);
        }

        // 4. Группировка товаров по категориям
        Console.WriteLine("\nКАТЕГОРИИ ТОВАРОВ:");

        var groups = products.GroupBy(p => p.Category);

        foreach (var group in groups)
        {
            int count = group.Count();
            decimal averagePrice = group.Average(p => p.Price);

            Console.WriteLine("Категория: " + group.Key);
            Console.WriteLine("Количество товаров: " + count);
            Console.WriteLine("Средняя цена: " + averagePrice);
            Console.WriteLine();
        }

        // 5. Объединение заказов с товарами
        Console.WriteLine("ЗАКАЗЫ:");

        var orderInfo = orders.Join(
            products,
            o => o.ProductId,
            p => p.Id,
            (o, p) => new
            {
                Customer = o.CustomerName,
                Product = p.Name,
                Quantity = o.Quantity,
                TotalPrice = p.Price * o.Quantity
            });

        foreach (var item in orderInfo)
        {
            Console.WriteLine("Покупатель: " + item.Customer);
            Console.WriteLine("Товар: " + item.Product);
            Console.WriteLine("Количество: " + item.Quantity);
            Console.WriteLine("Стоимость: " + item.TotalPrice);
            Console.WriteLine();
        }
    }
}
