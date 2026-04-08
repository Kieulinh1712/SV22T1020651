using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020651.Models.Sales;
using SV22T1020651.Shop.AppCodes;
using SV22T1020651.Shop.Models.Order;
using SV22T1020651.Shop.Services;

namespace SV22T1020651.Shop.Controllers
{
    [Authorize(Roles = "Customer")]
    public class OrderController : Controller
    {
        public async Task<IActionResult> Checkout([FromQuery] List<int>? selectedProductIds = null)
        {
            var cart = ShoppingCartService.GetShoppingCart();
            if (cart.Count == 0)
            {
                TempData["ErrorMessage"] = "Giỏ hàng của bạn đang trống.";
                return RedirectToAction("Index", "Cart");
            }

            var selectedItems = GetSelectedCartItems(cart, selectedProductIds);
            if (selectedItems.Count == 0)
            {
                TempData["ErrorMessage"] = "Vui lòng chọn ít nhất một sản phẩm để thanh toán.";
                return RedirectToAction("Index", "Cart");
            }

            var customerId = User.GetCustomerId();
            if (customerId <= 0)
                return Challenge();

            var profile = await CustomerAccountService.GetProfileAsync(customerId);
            var model = new CheckoutViewModel
            {
                CartItems = selectedItems,
                SelectedProductIds = selectedItems.Select(x => x.ProductID).ToList(),
                DeliveryName = profile?.CustomerName ?? string.Empty,
                DeliveryPhone = profile?.Phone ?? string.Empty,
                ContactEmail = profile?.Email ?? string.Empty,
                DeliveryProvince = profile?.Province ?? string.Empty,
                DeliveryAddress = profile?.Address ?? string.Empty,
                PaymentMethod = CheckoutViewModel.CashOnDelivery,
                DeliveryNote = string.Empty,
                Provinces = await CustomerOrderService.GetProvinceOptionsAsync()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            var customerId = User.GetCustomerId();
            if (customerId <= 0)
                return Challenge();

            var cart = ShoppingCartService.GetShoppingCart();
            var selectedItems = GetSelectedCartItems(cart, model.SelectedProductIds);

            model.CartItems = selectedItems;
            model.SelectedProductIds = selectedItems.Select(x => x.ProductID).ToList();
            model.Provinces = await CustomerOrderService.GetProvinceOptionsAsync();

            if (selectedItems.Count == 0)
            {
                TempData["ErrorMessage"] = "Vui lòng chọn ít nhất một sản phẩm để thanh toán.";
                return RedirectToAction("Index", "Cart");
            }

            if (!ModelState.IsValid)
                return View(model);

            var orderId = await CustomerOrderService.CreateOrderAsync(
                customerId,
                model.DeliveryName,
                model.DeliveryPhone,
                model.ContactEmail,
                model.DeliveryProvince,
                model.DeliveryAddress,
                model.PaymentMethod,
                model.DeliveryNote,
                selectedItems);

            if (orderId <= 0)
            {
                ModelState.AddModelError(string.Empty, "Không thể tạo đơn hàng lúc này. Giỏ hàng của bạn vẫn được giữ nguyên, vui lòng thử lại.");
                return View(model);
            }

            ShoppingCartService.RemoveItems(model.SelectedProductIds);

            TempData["SuccessMessage"] = $"Đơn hàng #{orderId} đã được tạo thành công.";
            return RedirectToAction(nameof(Detail), new { id = orderId });
        }

        public async Task<IActionResult> History(int page = 1, OrderStatusEnum? status = null)
        {
            var model = new OrderHistoryPageViewModel
            {
                Status = status,
                Orders = await CustomerOrderService.SearchOrdersAsync(User.GetCustomerId(), page, ApplicationContext.PageSize, status)
            };

            return View(model);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var model = await CustomerOrderService.GetOrderDetailsAsync(User.GetCustomerId(), id);
            if (model == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy đơn hàng.";
                return RedirectToAction(nameof(History));
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var success = await CustomerOrderService.CancelOrderAsync(User.GetCustomerId(), id);
            TempData[success ? "SuccessMessage" : "ErrorMessage"] = success
                ? $"Đơn hàng #{id} đã được hủy."
                : "Đơn hàng không thể hủy ở trạng thái hiện tại.";

            return RedirectToAction(nameof(Detail), new { id });
        }

        private static List<OrderDetailViewInfo> GetSelectedCartItems(List<OrderDetailViewInfo> cart, List<int>? selectedProductIds)
        {
            var selectedIds = (selectedProductIds ?? new List<int>())
                .Distinct()
                .ToHashSet();

            if (selectedIds.Count == 0)
                return new List<OrderDetailViewInfo>();

            return cart
                .Where(x => selectedIds.Contains(x.ProductID))
                .Select(x => new OrderDetailViewInfo
                {
                    ProductID = x.ProductID,
                    ProductName = x.ProductName,
                    Unit = x.Unit,
                    Photo = x.Photo,
                    Quantity = x.Quantity,
                    SalePrice = x.SalePrice
                })
                .ToList();
        }
    }
}
