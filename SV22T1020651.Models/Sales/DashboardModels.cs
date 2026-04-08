namespace SV22T1020651.Models.Sales
{
    public class TopSellingProductInfo
    {
        public string ProductName { get; set; } = "";
        public int SoldQuantity { get; set; }
    }

    public class OrderDashboardItem
    {
        public int OrderID { get; set; }
        public string CustomerName { get; set; } = "";
        public DateTime OrderTime { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderStatusEnum Status { get; set; }
    }

    public class MonthlyRevenueItem
    {
        public int Month { get; set; }
        public decimal Revenue { get; set; }
    }
}
