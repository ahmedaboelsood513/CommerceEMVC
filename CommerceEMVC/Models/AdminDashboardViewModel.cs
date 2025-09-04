using System.Collections.Generic;

namespace CommerceEMVC.Models
{
    public class AdminDashboardViewModel
    {
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }

        // هذه الخاصية تعرض آخر 5 عناصر أضيفت للسلة

        public List<Product> RecentProducts { get; set; } = new List<Product>();
        public List<CartItemDB> RecentCartItems { get; set; } = new List<CartItemDB>();

        public List<Notification> Notifications { get; set; } = new List<Notification>();

    }
}
