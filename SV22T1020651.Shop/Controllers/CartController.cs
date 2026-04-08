using Microsoft.AspNetCore.Mvc;
using SV22T1020651.BusinessLayers;
using SV22T1020651.Models.Sales;
using SV22T1020651.Shop.AppCodes;

namespace SV22T1020651.Shop.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View(ShoppingCartService.GetShoppingCart());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId, int quantity = 1, string? returnUrl = null)
        {
            var errorResult = await AddProductToCartAsync(productId, quantity);
            if (errorResult != null)
                return errorResult;

            TempData["SuccessMessage"] = "Sản phẩm đã được thêm vào giỏ hàng.";

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BuyNow(int productId, int quantity = 1)
        {
            var errorResult = await AddProductToCartAsync(productId, quantity);
            if (errorResult != null)
                return errorResult;

            return RedirectToAction("Checkout", "Order", new { selectedProductIds = new[] { productId } });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(int productId, int quantity)
        {
            var item = ShoppingCartService.GetCartItem(productId);
            if (item == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy sản phẩm trong giỏ hàng.";
                return RedirectToAction(nameof(Index));
            }

            if (quantity <= 0)
                ShoppingCartService.RemoveItem(productId);
            else
                ShoppingCartService.UpdateItem(productId, quantity, item.SalePrice);

            TempData["SuccessMessage"] = "Giỏ hàng đã được cập nhật.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productId)
        {
            ShoppingCartService.RemoveItem(productId);
            TempData["SuccessMessage"] = "Đã xóa sản phẩm khỏi giỏ hàng.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            ShoppingCartService.Clear();
            TempData["SuccessMessage"] = "Giỏ hàng đã được làm trống.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult?> AddProductToCartAsync(int productId, int quantity)
        {
            if (quantity <= 0)
                quantity = 1;

            var product = await CatalogDataService.GetProductAsync(productId);
            if (product == null || !product.IsSelling)
            {
                TempData["ErrorMessage"] = "Sản phẩm không tồn tại hoặc đã ngừng kinh doanh.";
                return RedirectToAction("Index", "Product");
            }

            ShoppingCartService.AddItem(new OrderDetailViewInfo
            {
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                Unit = product.Unit,
                Photo = product.Photo ?? string.Empty,
                Quantity = quantity,
                SalePrice = product.Price
            });

            return null;
        }
    }
}
