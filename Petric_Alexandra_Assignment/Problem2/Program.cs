using Problem2.Core;
using Problem2.Services;
using System;
using System.Collections.Generic;

namespace Problem2
{
    class Program
    {
        static void Main(string[] args)
        {
            var orders = new List<Order>();

            var order1 = new Order();
            order1.CustomerName = "Alice";
            order1.Items.Add(new OrderItem { ProductName = "Laptop", Quantity = 1, UnitPrice = 800m });
            order1.Items.Add(new OrderItem { ProductName = "Mouse", Quantity = 2, UnitPrice = 25m });
            orders.Add(order1);

            var order2 = new Order();
            order2.CustomerName = "Bob";
            order2.Items.Add(new OrderItem { ProductName = "Keyboard", Quantity = 1, UnitPrice = 100m });
            order2.Items.Add(new OrderItem { ProductName = "Mouse", Quantity = 1, UnitPrice = 25m });
            orders.Add(order2);

            var order3 = new Order();
            order3.CustomerName = "Alice";
            order3.Items.Add(new OrderItem { ProductName = "Monitor", Quantity = 2, UnitPrice = 200m });
            orders.Add(order3);

            OrderAnalyticsService analyticsService = new OrderAnalyticsService(orders);

            decimal firstOrderFinalPrice = orders[0].CalculateFinalPrice();
            Console.WriteLine($"Final price for order 1 (Alice): {firstOrderFinalPrice} EUR");

            string topCustomer = analyticsService.GetTopSpendingCustomer();
            Console.WriteLine($"Best client: {topCustomer}");

            Console.WriteLine();
            Console.WriteLine("Most popular products:");

            var popularProducts = analyticsService.GetPopularProducts();

            foreach (var product in popularProducts)
            {
                Console.WriteLine($"- {product.ProductName}: {product.TotalSold}");
            }

            Console.ReadLine();
        }
    }
}