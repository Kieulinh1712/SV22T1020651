using SV22T1020651.Models.Common;
using SV22T1020651.Models.Sales;

namespace SV22T1020651.Shop.Models.Order
{
    public class OrderHistoryPageViewModel
    {
        public PagedResult<OrderHistoryItemViewModel> Orders { get; set; } = new();
        public OrderStatusEnum? Status { get; set; }
    }
}
