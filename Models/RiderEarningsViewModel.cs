using System.Collections.Generic;

namespace quickeats.Models
{
    public class RiderEarningsViewModel
    {
        // Total deliveries completed by the rider
        public int TotalDeliveries { get; set; }

        // Total earnings from all deliveries
        public decimal TotalEarnings { get; set; }

        // List of recent completed orders
        public List<Order> RecentOrders { get; set; } = new List<Order>();
    }
}
