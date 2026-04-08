using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020651.Admin;
using SV22T1020651.Admin.AppCodes;
using SV22T1020651.BusinessLayers;
using SV22T1020651.Models.Common;
using SV22T1020651.Models.Partner;

namespace SV22T1020651.Admin.Controllers
{
    /// <summary>
    /// Các chức năng liên quan đến khách hàng
    /// </summary>
    [Authorize]
    public class CustomerController : Controller
    {
        /// <summary>
        /// Tên biến dùng để lưu điều kiện tìm kiếm khách hàng trong session
        /// </summary>
        private const string CUSTOMER_SEARCH = "CustomerSearchInput";

        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(CUSTOMER_SEARCH);
            if (input == null)
            {
                input = new PaginationSearchInput
                {
                    Page = 1,
                    PageSize = ApplicationContext.PageSize,
                    SearchValue = string.Empty
                };
            }

            return View(input);
        }

        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
            var result = await PartnerDataService.ListCustomersAsync(input);
            ApplicationContext.SetSessionData(CUSTOMER_SEARCH, input);
            return View(result);
        }

        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung khách hàng";
            LoadProvinceOptionsAsync().GetAwaiter().GetResult();
            return View("Edit", new Customer { CustomerID = 0 });
        }

        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật khách hàng";
            var model = await PartnerDataService.GetCustomerAsync(id);
            if (model == null)
                return RedirectToAction(nameof(Index));

            model.Password = string.Empty;
            await LoadProvinceOptionsAsync();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveData(Customer data)
        {
            try
            {
                ViewBag.Title = data.CustomerID == 0 ? "Bổ sung khách hàng" : "Cập nhật thông tin khách hàng";

                if (string.IsNullOrWhiteSpace(data.CustomerName))
                    ModelState.AddModelError(nameof(data.CustomerName), "Vui lòng nhập tên khách hàng");

                if (string.IsNullOrWhiteSpace(data.Email))
                    ModelState.AddModelError(nameof(data.Email), "Email không được để trống");
                else if (!await PartnerDataService.ValidatelCustomerEmailAsync(data.Email, data.CustomerID))
                    ModelState.AddModelError(nameof(data.Email), "Email này đã được sử dụng");

                if (string.IsNullOrWhiteSpace(data.Province))
                    ModelState.AddModelError(nameof(data.Province), "Vui lòng chọn tỉnh/thành");

                if (data.CustomerID == 0 && string.IsNullOrWhiteSpace(data.Password))
                    ModelState.AddModelError(nameof(data.Password), "Vui lòng nhập mật khẩu cho khách hàng");

                if (!ModelState.IsValid)
                {
                    await LoadProvinceOptionsAsync();
                    return View("Edit", data);
                }

                if (string.IsNullOrWhiteSpace(data.ContactName))
                    data.ContactName = data.CustomerName;
                if (string.IsNullOrWhiteSpace(data.Phone))
                    data.Phone = string.Empty;
                if (string.IsNullOrWhiteSpace(data.Address))
                    data.Address = string.Empty;

                if (data.CustomerID == 0)
                {
                    data.Password = CryptHelper.HashMD5(data.Password);
                    await PartnerDataService.AddCustomerAsync(data);
                }
                else
                {
                    await PartnerDataService.UpdateCustomerAsync(data);

                    if (!string.IsNullOrWhiteSpace(data.Password))
                    {
                        var resetResult = await PartnerDataService.ResetCustomerPasswordAsync(data.CustomerID, data.Password);
                        if (!resetResult.Success)
                        {
                            ModelState.AddModelError(nameof(data.Password), resetResult.ErrorMessage);
                            await LoadProvinceOptionsAsync();
                            return View("Edit", data);
                        }
                    }
                }

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("Error", "Hệ thống tạm thời đang bận, vui lòng thử lại sau");
                await LoadProvinceOptionsAsync();
                return View("Edit", data);
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (Request.Method == "POST")
            {
                await PartnerDataService.DeleteCustomerAsync(id);
                return RedirectToAction(nameof(Index));
            }

            var model = await PartnerDataService.GetCustomerAsync(id);
            if (model == null)
                return RedirectToAction(nameof(Index));

            ViewBag.CanDelete = true;
            return View(model);
        }

        /// <summary>
        /// Đặt lại mật khẩu khách hàng
        /// </summary>
        public async Task<IActionResult> ChangePassword(int id)
        {
            var model = await PartnerDataService.GetCustomerAsync(id);
            if (model == null)
                return RedirectToAction(nameof(Index));

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(int id, string password, string confirmPassword)
        {
            var model = await PartnerDataService.GetCustomerAsync(id);
            if (model == null)
                return RedirectToAction(nameof(Index));

            if (string.IsNullOrWhiteSpace(password))
                ModelState.AddModelError("password", "Vui lòng nhập mật khẩu mới");

            if (password != confirmPassword)
                ModelState.AddModelError("confirmPassword", "Mật khẩu xác nhận không khớp");

            if (!ModelState.IsValid)
                return View(model);

            var result = await PartnerDataService.ResetCustomerPasswordAsync(id, password);
            if (!result.Success)
            {
                ModelState.AddModelError("password", result.ErrorMessage);
                return View(model);
            }

            ViewBag.SuccessMessage = "Đặt lại mật khẩu khách hàng thành công.";
            return View(model);
        }

        private async Task LoadProvinceOptionsAsync()
        {
            var provinces = await DictionaryDataService.ListProvincesAsync();
            ViewBag.Provinces = SelectListHelper.Provinces(provinces);
        }
    }
}
