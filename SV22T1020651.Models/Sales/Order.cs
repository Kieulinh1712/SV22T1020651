namespace SV22T1020651.Models.Sales
{
    /// <summary>
    /// Đơn hàng
    /// </summary>
    public class Order
    {
        /// <summary>
        /// Mã đơn hàng
        /// </summary>
        public int OrderID { get; set; }
        /// <summary>
        /// Mã khách hàng
        /// </summary>
        public int? CustomerID { get; set; }
        /// <summary>
        /// Thời điểm đặt hàng (thời điểm tạo đơn hàng)
        /// </summary>
        public DateTime OrderTime { get; set; }
        /// <summary>
        /// Tên người nhận hàng
        /// </summary>
        public string? DeliveryName { get; set; }
        /// <summary>
        /// Số điện thoại người nhận hàng
        /// </summary>
        public string? DeliveryPhone { get; set; }
        /// <summary>
        /// Email liên hệ cho đơn hàng
        /// </summary>
        public string? ContactEmail { get; set; }
        /// <summary>
        /// Tỉnh/thành giao hàng
        /// </summary>
        public string? DeliveryProvince { get; set; }
        /// <summary>
        /// Địa chỉ giao hàng
        /// </summary>
        public string? DeliveryAddress { get; set; }
        /// <summary>
        /// Ghi chú giao hàng
        /// </summary>
        public string? DeliveryNote { get; set; }
        /// <summary>
        /// Hình thức thanh toán
        /// </summary>
        public string? PaymentMethod { get; set; }
        /// <summary>
        /// Đơn hàng đã được xác nhận thanh toán hay chưa
        /// </summary>
        public bool IsPaid { get; set; }
        /// <summary>
        /// Thời điểm xác nhận thanh toán
        /// </summary>
        public DateTime? PaidTime { get; set; }
        /// <summary>
        /// Mã nhân viên xử lý đơn hàng (người nhận/duyệt đơn hàng)
        /// </summary>
        public int? EmployeeID { get; set; }
        /// <summary>
        /// Thời điểm duyệt đơn hàng (thời điểm nhân viên nhận/duyệt đơn hàng)
        /// </summary>
        public DateTime? AcceptTime { get; set; }
        /// <summary>
        /// Mã người giao hàng
        /// </summary>
        public int? ShipperID { get; set; }
        /// <summary>
        /// Thời điểm người giao hàng nhận đơn hàng để giao
        /// </summary>
        public DateTime? ShippedTime { get; set; }
        /// <summary>
        /// Thời điểm kết thúc đơn hàng
        /// </summary>
        public DateTime? FinishedTime { get; set; }
        /// <summary>
        /// Trạng thái hiện tại của đơn hàng
        /// </summary>
        public OrderStatusEnum Status { get; set; }
    }
}
