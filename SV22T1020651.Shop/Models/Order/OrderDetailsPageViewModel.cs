using SV22T1020651.Models.Sales;

namespace SV22T1020651.Shop.Models.Order
{
    public class OrderDetailsPageViewModel
    {
        public OrderViewInfo Order { get; set; } = new();
        public List<OrderDetailViewInfo> Details { get; set; } = new();
        public decimal TotalAmount => Details.Sum(x => x.TotalPrice);
    }
}
