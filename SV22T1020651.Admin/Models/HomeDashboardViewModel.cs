using SV22T1020651.Models.Sales;

namespace SV22T1020651.Admin.Models
{
    public class HomeDashboardViewModel
    {
        public decimal RevenueToday { get; set; }
        public int OrderCount { get; set; }
        public int CustomerCount { get; set; }
        public int ProductCount { get; set; }
        public List<TopSellingProductInfo> TopProducts { get; set; } = new();
        public List<OrderDashboardItem> RecentOrders { get; set; } = new();
        public List<MonthlyRevenueItem> MonthlyRevenue { get; set; } = new();
    }
}
