using Microsoft.AspNetCore.Mvc.Rendering;
using SV22T1020651.Models.Sales;
using System.ComponentModel.DataAnnotations;

namespace SV22T1020651.Shop.Models.Order
{
    public class CheckoutViewModel
    {
        public const string CashOnDelivery = "COD";
        public const string BankTransfer = "BANK_TRANSFER";

        public List<OrderDetailViewInfo> CartItems { get; set; } = new();
        public List<SelectListItem> Provinces { get; set; } = new();
        public List<int> SelectedProductIds { get; set; } = new();

        [Required(ErrorMessage = "Vui lòng nhập tên người nhận")]
        [Display(Name = "Tên người nhận")]
        public string DeliveryName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại di động")]
        [Display(Name = "Số điện thoại di động")]
        public string DeliveryPhone { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [Display(Name = "Email liên hệ")]
        public string ContactEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn tỉnh/thành giao hàng")]
        [Display(Name = "Tỉnh/Thành giao hàng")]
        public string DeliveryProvince { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
        [Display(Name = "Địa chỉ giao hàng")]
        public string DeliveryAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn hình thức thanh toán")]
        [Display(Name = "Hình thức thanh toán")]
        public string PaymentMethod { get; set; } = CashOnDelivery;

        [Display(Name = "Ghi chú thêm")]
        public string DeliveryNote { get; set; } = string.Empty;

        public decimal ShippingFee => 0m;
        public decimal TotalAmount => CartItems.Sum(x => x.Quantity * x.SalePrice);
        public decimal GrandTotal => TotalAmount + ShippingFee;
    }
}
