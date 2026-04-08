using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020651.BusinessLayers;
using SV22T1020651.Models.Catalog;
using SV22T1020651.Models.Common;

namespace SV22T1020651.Admin.Controllers
{
    /// <summary>
    /// Cung cấp các chức năng quản lý loại hàng
    /// </summary>
    /// 
    [Authorize]
    public class CategoryController : Controller
    {
        private const int PAGE_SIZE = 10;

        /// <summary>
        /// Hiển thị trang chính
        /// </summary>
        public IActionResult Index()
        {
            return View(new PaginationSearchInput()
            {
                Page = 1,
                PageSize = 10,
            });
        }

        /// <summary>
        /// Tìm kiếm + phân trang
        /// </summary>
        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
            if (input.PageSize <= 0)
                input.PageSize = PAGE_SIZE;

            var result = await CatalogDataService.ListCategoriesAsync(input);

            ViewBag.SearchValue = input.SearchValue;

            return View(result);
        }

        /// <summary>
        /// Hiển thị form thêm mới
        /// </summary>
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung loại hàng";
            return View("Edit", new Category());
        }

        /// <summary>
        /// Hiển thị form cập nhật
        /// </summary>
        public async Task<IActionResult> Edit(int id = 0)
        {
            ViewBag.Title = "Cập nhật loại hàng";

            if (id == 0)
                return View(new Category());

            var data = await CatalogDataService.GetCategoryAsync(id);

            if (data == null)
                return RedirectToAction("Index");

            return View(data);
        }

        /// <summary>
        /// Lưu dữ liệu (Thêm / Cập nhật)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(Category data)
        {
            if (string.IsNullOrWhiteSpace(data.CategoryName))
                ModelState.AddModelError(nameof(data.CategoryName), "Tên loại hàng không được để trống");

            if (!ModelState.IsValid)
            {
                ViewBag.Title = data.CategoryID == 0 ? "Bổ sung loại hàng" : "Cập nhật loại hàng";
                return View("Edit", data);
            }

            if (data.CategoryID == 0)
            {
                await CatalogDataService.AddCategoryAsync(data);
            }
            else
            {
                await CatalogDataService.UpdateCategoryAsync(data);
            }

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Hiển thị xác nhận xóa
        /// </summary>
        public async Task<IActionResult> Delete(int id = 0)
        {
            if (id == 0)
                return RedirectToAction("Index");

            var data = await CatalogDataService.GetCategoryAsync(id);

            if (data == null)
                return RedirectToAction("Index");

            return View(data);
        }

        /// <summary>
        /// Xóa dữ liệu
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id = 0)
        {
            if (id == 0)
                return RedirectToAction("Index");

            bool result = await CatalogDataService.DeleteCategoryAsync(id);

            if (!result)
            {
                ModelState.AddModelError("", "Loại hàng đang được sử dụng, không thể xóa");
                var data = await CatalogDataService.GetCategoryAsync(id);
                return View("Delete", data);
            }

            return RedirectToAction("Index");
        }
    }
}