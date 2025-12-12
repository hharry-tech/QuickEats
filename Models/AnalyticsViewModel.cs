using System.Collections.Generic;

namespace quickeats.Models
{
    public class AnalyticsViewModel
    {
        public int TotalRestaurants { get; set; }
        public int TotalDishes { get; set; }
        public int TotalUsers { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }

        public List<Order> LatestOrders { get; set; } = new List<Order>();
    }
}
