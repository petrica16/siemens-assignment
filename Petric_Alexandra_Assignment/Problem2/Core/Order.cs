using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem2.Core
{
    public class Order
    {
        public Guid OrderId { get; set; }
        public string CustomerName { get; set; }
        public List<OrderItem> Items { get; set; }
        public DateTime OrderDate { get; set; }

        public Order()
        {
            OrderId = Guid.NewGuid();
            Items = new List<OrderItem>();
            OrderDate = DateTime.Now;
        }

        public decimal CalculateFinalPrice()
        {
            if (Items == null || Items.Count == 0)
            {
                return 0;
            }

            decimal total = 0;

            foreach (var item in Items)
            {
                total = total + item.Quantity * item.UnitPrice;
            }

            if (total > 500)
            {
                decimal discount = total * 0.10m;
                total = total - discount;
            }

            return total;
        }
    }
}