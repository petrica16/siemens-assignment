using Problem2.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem2.Services
{
    public class OrderAnalyticsService
    {
        private readonly List<Order> _orders;

        public OrderAnalyticsService(List<Order> orders)
        {
            if (orders == null)
            {
                _orders = new List<Order>();
            }
            else
            {
                _orders = orders;
            }
        }

        public string GetTopSpendingCustomer()
        {
            if (_orders == null || _orders.Count == 0)
            {
                return null;
            }

            var customerTotals = _orders
                .GroupBy(o => o.CustomerName)
                .Select(g => new { Name = g.Key, Total = g.Sum(x => x.CalculateFinalPrice()) })
                .ToList();

            var topCustomer = customerTotals.OrderByDescending(c => c.Total).FirstOrDefault();

            if (topCustomer != null)
            {
                return topCustomer.Name;
            }

            return null;
        }

        public List<(string ProductName, int TotalSold)> GetPopularProducts()
        {
            var result = new List<(string ProductName, int TotalSold)>();

            var allItems = _orders.SelectMany(o => o.Items).ToList();
            var groupedItems = allItems.GroupBy(i => i.ProductName);

            foreach (var group in groupedItems)
            {
                int quantity = group.Sum(x => x.Quantity);
                result.Add((group.Key, quantity));
            }

            return result.OrderByDescending(r => r.TotalSold).ToList();
        }
    }
}