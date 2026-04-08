using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020651.Admin;
using SV22T1020651.Admin.AppCodes;
using SV22T1020651.BusinessLayers;
using SV22T1020651.Models.Catalog;
using SV22T1020651.Models.Common;
using SV22T1020651.Models.Sales;

namespace SV22T1020651.Admin.Controllers
{
    [Authorize(Roles = $"{WebUserRoles.Administrator},{WebUserRoles.Sales}")]
    public class OrderController : Controller
    {
        public const string SEARCH_ORDER = "SearchOrder";
        public const string SEARCH_PRODUCT = "SearchProduct";
        public const string DRAFT_ORDER = "DraftOrder";

        #region Các chức năng tìm kiếm đơn hàng
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<OrderSearchInput>(SEARCH_ORDER);

            if (input == null)
            {
                input = new OrderSearchInput()
                {
                    Page = 1,
                    PageSize = 10,
                    SearchValue = "",
                    Status = null,
                    DateFrom = null,
                    DateTo = null
                };
            }

            return View(input);
        }

        public async Task<IActionResult> Search(OrderSearchInput input)
        {
            if (input.PageSize <= 0)
                input.PageSize = 10;

            var result = await SalesDataService.ListOrdersAsync(input);

            ApplicationContext.SetSessionData(SEARCH_ORDER, input);

            return View(result);
        }
        #endregion

        #region Các chức năng liên quan đến tạo đơn hàng mới
        public IActionResult Create()
        {
            var input = ApplicationContext.GetSessionData<ProductSearchInput>(SEARCH_PRODUCT);
            if (input == null)
                input = new ProductSearchInput()
                {
                    Page = 1,
                    PageSize = 5,
                    CategoryID = 0,
                    SupplierID = 0,
                    MinPrice = null,
                    MaxPrice = null,
                    SearchValue = ""
                };
            var draft = ApplicationContext.GetSessionData<Order>(DRAFT_ORDER);
            ViewBag.DraftOrder = draft;
            LoadCreateOrderOptionsAsync().GetAwaiter().GetResult();

            return View(input);
        }

        public async Task<IActionResult> SearchProduct(ProductSearchInput input)
        {
            NormalizePriceRange(input);
            var result = await CatalogDataService.ListProductsAsync(input);
            ApplicationContext.SetSessionData(SEARCH_PRODUCT, input);
            return View(result);
        }
        /// <summary>
        /// Hiển thị giỏ hàng
        /// </summary>
        /// <returns></returns>
        public IActionResult ShowCart()
        {
            var cart = ShoppingCartServices.GetShoppingCart();
            return View(cart);
        }

        /// <summary>
        /// Bổ sung hàng vào giỏ
        /// </summary>
        /// <param name="productID"></param>
        /// <param name="quantity"></param>
        /// <param name="salePrice"></param>
        /// <returns>
        /// Chuỗi Json khác rỗng thông báo lỗi nếu không thành công,
        /// ngược lại trả về chuỗi json rỗng
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> AddCartItem(int productID, int quantity, decimal salePrice)
        {
            var product = await CatalogDataService.GetProductAsync(productID);
            if (product == null)
                return Json(new ApiResult(0, "Mặt hàng không tồn tại"));

            if (quantity <= 0)
            {
                return Json(new ApiResult(0, "Số lượng mặt hàng được thêm phải lớn hơn 0."));
            }

            if (salePrice < 0)
            {
                return Json(new ApiResult(0, "Giá bán không hợp lệ (không được nhỏ hơn 0)."));
            }

            var item = new OrderDetailViewInfo()
            {
                ProductID = productID,
                ProductName = product.ProductName,
                Unit = product.Unit,
                Photo = string.IsNullOrEmpty(product.Photo) ? "nophoto.png" : product.Photo,
                Quantity = quantity,
                SalePrice = salePrice
            };

            ShoppingCartServices.AddItemToCart(item);
            return Json(new ApiResult(1, ""));
        }

        /// <summary>
        /// Cập nhật thông tin của một mặt hàng trong giỏ hàng
        /// </summary>
        /// <param name="id"></param>
        /// <param name="productId"></param>
        /// <returns></returns>
        public IActionResult EditCartItem(int productId = 0)
        {
            var item = ShoppingCartServices.GetCartItem(productId);
            return PartialView(item);
        }

        /// <summary>
        /// Cập nhật mặt hàng trong giỏ
        /// </summary>
        /// <param name="productId"></param>
        /// <param name="quantity"></param>
        /// <param name="salePrice"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult UpdateCartItem(int productId, int quantity, decimal salePrice)
        {
            if (quantity <= 0)
            {
                return Json(new ApiResult(0, "Số lượng mặt hàng phải lớn hơn 0. Nếu muốn xóa, vui lòng dùng nút Xóa."));
            }

            if (salePrice < 0)
            {
                return Json(new ApiResult(0, "Giá bán không hợp lệ (không được nhỏ hơn 0)."));
            }

            ShoppingCartServices.UpdateCartItem(productId, quantity, salePrice);
            return Json(new ApiResult(1, ""));
        }
        /// <summary>
        /// Xóa hàng trong giỏ hoặc trong chi tiết đơn hàng
        /// </summary>
        /// <param name="id">0: Hàng trong giỏ, khác 0: mã của đơn hàng</param>
        /// <param name="productId"></param>
        /// <returns></returns>
        public IActionResult DeleteCartItem(int productId = 0)
        {
            if (Request.Method == "POST")
            {
                ShoppingCartServices.RemoveItemFromCart(productId);
                return Json(new ApiResult(1, ""));
            }
            ViewBag.ProductID = productId;
            return PartialView();
        }
        /// <summary>
        /// Xóa giỏ hàng
        /// </summary>
        /// <returns></returns>

        public IActionResult ClearCart()
        {
            if (Request.Method == "POST")
            {
                ShoppingCartServices.ClearCart();
                return Json(new ApiResult(1, ""));
            }

            return PartialView();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="customerID"></param>
        /// <param name="province"></param>
        /// <param name="address"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> CreateOrder(int customerID = 0, string province = "", string address = "")
        {
            var cart = ShoppingCartServices.GetShoppingCart();

            if (cart.Count == 0) return Json(new ApiResult(0, "Giỏ hàng đang trống"));
            if (customerID == 0) return Json(new ApiResult(0, "Vui lòng chọn khách hàng"));
            if (string.IsNullOrWhiteSpace(province)) return Json(new ApiResult(0, "Vui lòng chọn Tỉnh/Thành phố"));
            if (string.IsNullOrWhiteSpace(address)) return Json(new ApiResult(0, "Vui lòng nhập địa chỉ giao hàng"));

            int orderID = await SalesDataService.AddOrderAsync(customerID, province, address, cart);

            if (orderID > 0)
            {
                ShoppingCartServices.ClearCart();
                ApplicationContext.SetSessionData(DRAFT_ORDER, null!);

                return Json(new ApiResult(orderID, ""));
            }
            else
            {
                return Json(new ApiResult(0, "Lập đơn hàng thất bại. Vui lòng thử lại sau."));
            }
        }

        [HttpPost]
        public IActionResult SaveDraftOrder(int customerID = 0, string province = "", string address = "")
        {
            var draft = new Order
            {
                CustomerID = customerID == 0 ? null : customerID,
                DeliveryProvince = province,
                DeliveryAddress = address
            };
            ApplicationContext.SetSessionData(DRAFT_ORDER, draft);
            return Json(new { success = true });
        }

        #endregion

        #region Các chức năng xem và xử lý đơn hàng
        public async Task<IActionResult> Detail(int id = 0)
        {
            var order = await SalesDataService.GetOrderAsync(id);
            if (order == null)
            {
                return RedirectToAction("Index");
            }

            var details = await SalesDataService.ListDetailsAsync(id);

            ViewBag.Details = details;

            return View(order);
        }

        [HttpGet]
        public IActionResult Accept(int id)
        {
            ViewBag.OrderID = id;
            return PartialView();
        }
        [HttpPost]
        public async Task<IActionResult> Accept(int id, IFormCollection form)
        {
            int employeeID = Convert.ToInt32(User.GetUserData()?.UserId);

            await SalesDataService.AcceptOrderAsync(id, employeeID);
            return RedirectToAction("Detail", new { id = id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmPayment(int id)
        {
            var success = await SalesDataService.ConfirmPaymentAsync(id);
            TempData[success ? "SuccessMessage" : "ErrorMessage"] = success
                ? $"Đơn hàng #{id} đã được xác nhận thanh toán."
                : "Không thể xác nhận thanh toán cho đơn hàng này.";

            return RedirectToAction("Detail", new { id });
        }

        [HttpGet]
        public IActionResult Shipping(int id)
        {
            ViewBag.OrderID = id;
            LoadShipperOptionsAsync().GetAwaiter().GetResult();
            return PartialView();
        }
        [HttpPost]
        public async Task<IActionResult> Shipping(int id, int shipperID)
        {
            if (shipperID <= 0)
            {
                TempData["ErrorMessage"] = "Vui lòng chọn người giao hàng!";
                return RedirectToAction("Detail", new { id = id });
            }

            var success = await SalesDataService.ShipOrderAsync(id, shipperID);
            if (!success)
            {
                TempData["ErrorMessage"] = "Đơn hàng chuyển khoản cần được xác nhận đã thanh toán trước khi giao hàng.";
            }
            return RedirectToAction("Detail", new { id = id });
        }

        [HttpGet]
        public IActionResult Finish(int id)
        {
            ViewBag.OrderID = id;
            return PartialView();
        }
        [HttpPost]
        public async Task<IActionResult> Finish(int id, IFormCollection form)
        {
            var success = await SalesDataService.CompleteOrderAsync(id);
            if (!success)
            {
                TempData["ErrorMessage"] = "Không thể hoàn tất đơn hàng này.";
            }

            return RedirectToAction("Detail", new { id = id });
        }

        [HttpGet]
        public IActionResult Cancel(int id)
        {
            ViewBag.OrderID = id;
            return PartialView();
        }
        [HttpPost]
        public async Task<IActionResult> Cancel(int id, IFormCollection form)
        {
            await SalesDataService.CancelOrderAsync(id);
            return RedirectToAction("Detail", new { id = id });
        }

        [HttpGet]
        public IActionResult Reject(int id)
        {
            ViewBag.OrderID = id;
            return PartialView();
        }
        [HttpPost]
        public async Task<IActionResult> Reject(int id, IFormCollection form)
        {
            int employeeID = Convert.ToInt32(User.GetUserData()?.UserId);

            await SalesDataService.RejectOrderAsync(id, employeeID);
            return RedirectToAction("Detail", new { id = id });
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            ViewBag.OrderID = id;
            return PartialView();
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id, IFormCollection form)
        {
            bool result = await SalesDataService.DeleteOrderAsync(id);
            if (result)
                return RedirectToAction("Index");

            return RedirectToAction("Detail", new { id = id });
        }

        [HttpGet]
        public async Task<IActionResult> EditDetail(int id = 0, int productId = 0)
        {
            var detail = await SalesDataService.GetDetailAsync(id, productId);
            if (detail == null)
            {
                return Content("Không tìm thấy thông tin mặt hàng này!");
            }
            return PartialView(detail);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateDetail(int orderID, int productID, int quantity, decimal salePrice)
        {
            if (quantity <= 0 || salePrice < 0)
                return RedirectToAction("Detail", new { id = orderID });

            var data = new OrderDetail()
            {
                OrderID = orderID,
                ProductID = productID,
                Quantity = quantity,
                SalePrice = salePrice
            };
            await SalesDataService.UpdateDetailAsync(data);

            return RedirectToAction("Detail", new { id = orderID });
        }

        [HttpGet]
        public IActionResult DeleteDetail(int id = 0, int productId = 0)
        {
            ViewBag.OrderID = id;
            ViewBag.ProductID = productId;
            return PartialView();
        }

        [HttpPost]
        [ActionName("DeleteDetail")]
        public async Task<IActionResult> ConfirmDeleteDetail(int orderID, int productID)
        {
            await SalesDataService.DeleteDetailAsync(orderID, productID);

            return RedirectToAction("Detail", new { id = orderID });
        }

        private static void NormalizePriceRange(ProductSearchInput input)
        {
            input.MinPrice ??= 0;
            input.MaxPrice ??= 0;

            if (input.MinPrice < 0)
                input.MinPrice = 0;

            if (input.MaxPrice < 0)
                input.MaxPrice = 0;

            if (input.MinPrice > 0 && input.MaxPrice > 0 && input.MinPrice > input.MaxPrice)
                (input.MinPrice, input.MaxPrice) = (input.MaxPrice, input.MinPrice);
        }

        private async Task LoadCreateOrderOptionsAsync()
        {
            var input = new PaginationSearchInput()
            {
                Page = 1,
                PageSize = 0,
                SearchValue = string.Empty
            };

            var customers = await PartnerDataService.ListCustomersAsync(input);
            var provinces = await DictionaryDataService.ListProvincesAsync();

            ViewBag.Customers = SelectListHelper.Customers(customers.DataItems);
            ViewBag.Provinces = SelectListHelper.Provinces(provinces);
        }

        private async Task LoadShipperOptionsAsync()
        {
            var input = new PaginationSearchInput()
            {
                Page = 1,
                PageSize = 0,
                SearchValue = string.Empty
            };

            var shippers = await PartnerDataService.ListShippersAsync(input);
            ViewBag.Shippers = SelectListHelper.Shippers(shippers.DataItems);
        }
        #endregion
    }
}
