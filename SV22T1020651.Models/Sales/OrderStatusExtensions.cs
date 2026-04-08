namespace SV22T1020651.Models.Sales
{
    /// <summary>
    /// Mở rộng các phương thức cho enum OrderStatusEnum
    /// </summary>
    public static class OrderStatusExtensions
    {
        /// <summary>
        /// Lấy chuỗi mô tả cho từng trạng thái của đơn hàng
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public static string GetDescription(this OrderStatusEnum status)
        {
            return status switch
            {
                OrderStatusEnum.Rejected => "Đơn hàng bị từ chối",
                OrderStatusEnum.Cancelled => "Đơn hàng đã bị hủy",
                OrderStatusEnum.New => "Đơn hàng vừa tạo",
                OrderStatusEnum.Accepted => "Đơn hàng đã được duyệt",
                OrderStatusEnum.Shipping => "Đơn hàng đang được vận chuyển",
                OrderStatusEnum.Completed => "Đơn hàng đã hoàn tất",
                _ => "Không xác định"
            };
        }

        public static string GetShortDescription(this OrderStatusEnum status)
        {
            return status switch
            {
                OrderStatusEnum.New => "Chờ duyệt",
                OrderStatusEnum.Accepted => "Đã duyệt",
                OrderStatusEnum.Shipping => "Đang giao",
                OrderStatusEnum.Completed => "Hoàn tất",
                OrderStatusEnum.Cancelled => "Đã hủy",
                OrderStatusEnum.Rejected => "Bị từ chối",
                _ => "Không xác định"
            };
        }

        public static string GetBadgeClass(this OrderStatusEnum status)
        {
            return status switch
            {
                OrderStatusEnum.New => "bg-warning text-dark",
                OrderStatusEnum.Accepted => "bg-primary",
                OrderStatusEnum.Shipping => "bg-info text-dark",
                OrderStatusEnum.Completed => "bg-success",
                OrderStatusEnum.Cancelled => "bg-secondary",
                OrderStatusEnum.Rejected => "bg-danger",
                _ => "bg-light text-dark"
            };
        }

        public static string GetShopStatusClass(this OrderStatusEnum status)
        {
            return status switch
            {
                OrderStatusEnum.New => "status-pill-new",
                OrderStatusEnum.Accepted => "status-pill-accepted",
                OrderStatusEnum.Shipping => "status-pill-shipping",
                OrderStatusEnum.Completed => "status-pill-completed",
                OrderStatusEnum.Cancelled => "status-pill-cancelled",
                OrderStatusEnum.Rejected => "status-pill-rejected",
                _ => string.Empty
            };
        }
    }
}
