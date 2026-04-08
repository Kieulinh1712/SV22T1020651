using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020651.BusinessLayers;
using SV22T1020651.Models.Common;
using SV22T1020651.Models.Partner;

namespace SV22T1020651.Admin.Controllers
{
    [Authorize]
    /// <summary>
    /// Các chức năng liên quan đến người giao hàng 
    /// </summary>
    public class ShipperController : Controller
    {
        private const int PAGE_SIZE = 5;
        private const string SHIPPER_SEARCH = "ShipperSearchInput";
        /// <summary>
        /// tìm kiếm và hiển thị danh sách người giao hàng 
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(SHIPPER_SEARCH);
            if(input == null)
            {
                input = new PaginationSearchInput()
                {
                    Page = 1,
                    PageSize = PAGE_SIZE,
                    SearchValue = ""
                };
            }    
            return View(input);
        }

        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
            var result = await PartnerDataService.ListShippersAsync(input);
            ApplicationContext.SetSessionData(SHIPPER_SEARCH, input);
            return View(result);
        }
        /// <summary>
        /// Bổ sung người giao hàng 
        /// </summary>
        /// <returns></returns>
        /// 
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung người giao hàng";
            return View("Edit", new Shipper());
        }
        /// <summary>
        /// Chỉnh sửa người giao hàng
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        /// 
        public async Task<IActionResult> Edit(int id = 0)
        {
            if (id == 0) return RedirectToAction("Index");

            var data = await PartnerDataService.GetShipperAsync(id);
            if (data == null) return RedirectToAction("Index");

            ViewBag.Title = "Cập nhật người giao hàng";
            return View(data);
        }
        /// <summary>
        /// Lưu 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Save(Shipper data)
        {
            if (string.IsNullOrWhiteSpace(data.ShipperName))
                ModelState.AddModelError(nameof(data.ShipperName), "Tên không được để trống");

            if (!ModelState.IsValid)
            {
                ViewBag.Title = data.ShipperID == 0 ? "Bổ sung" : "Cập nhật";
                return View("Edit", data);
            }

            if (data.ShipperID == 0)
                await PartnerDataService.AddShipperAsync(data);
            else
                await PartnerDataService.UpdateShipperAsync(data);

            return RedirectToAction("Index");
        }
        /// <summary>
        /// Cập nhật thông tin người giao hàng 
        /// </summary>
        /// <param name="id">mã người giao hàng cần cập nhật thông tin </param>
        /// <returns></returns>

        [HttpGet]
        public async Task<IActionResult> Delete(int id = 0)
        {
            if (id == 0) return RedirectToAction("Index");

            var data = await PartnerDataService.GetShipperAsync(id);
            if (data == null) return RedirectToAction("Index");

            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CanDelete(int id)
        {
            await PartnerDataService.DeleteShipperAsync(id);
            TempData["SuccessMessage"] = "Xóa người giao hàng thành công!";
            return RedirectToAction("Index");
        }
    }
}