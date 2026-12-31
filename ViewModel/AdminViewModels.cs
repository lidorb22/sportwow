using WebApplication1.Models;

namespace WebApplication1.ViewModel
{
    public class DashboardViewModel
    {
        public decimal Revenue { get; set; }
        public int OrderCount { get; set; }
        public int CustomerCount { get; set; }
        public List<Order> RecentOrders { get; set; } = new();
        public List<Product> LowStock { get; set; } = new();
    }

    public class CustomerRow
    {
        public AppUser User { get; set; } = null!;
        public int OrderCount { get; set; }
        public decimal Total { get; set; }
    }
}