using SV22T1020651.Models.Sales;

namespace SV22T1020651.Admin.Models
{
    public class OrderDetailPageViewModel
    {
        public OrderViewInfo Order { get; set; } = new();
        public List<OrderDetailViewInfo> Details { get; set; } = new();
        public decimal TotalAmount => Details.Sum(item => item.TotalPrice);
    }
}
