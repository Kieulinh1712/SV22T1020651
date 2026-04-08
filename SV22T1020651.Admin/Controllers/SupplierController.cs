using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020651.BusinessLayers;
using System.Linq;
using SV22T1020651.Models.Common;
using SV22T1020651.Models.Partner;

namespace SV22T1020651.Admin.Controllers
{
    [Authorize]
    public class SupplierController : Controller
    {
        private const int PAGE_SIZE = 5;
        private const string SUPPLIER_SEARCH = "SupplierSearchInput";

        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(SUPPLIER_SEARCH);
            if (input == null)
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
            var data = await PartnerDataService.ListSuppliersAsync(input);
            ApplicationContext.SetSessionData(SUPPLIER_SEARCH, input);
            return View(data);
        }

        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung nhà cung cấp";
            LoadProvincesAsync().GetAwaiter().GetResult();
            return View("Edit", new Supplier());
        }

        public async Task<IActionResult> Edit(int id = 0)
        {
            if (id == 0) return RedirectToAction("Index");

            var data = await PartnerDataService.GetSupplierAsync(id);
            if (data == null) return RedirectToAction("Index");

            ViewBag.Title = "Cập nhật nhà cung cấp";
            await LoadProvincesAsync();
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Save(Supplier data)
        {
            var provinces = await DictionaryDataService.ListProvincesAsync();

            if (string.IsNullOrWhiteSpace(data.SupplierName))
                ModelState.AddModelError(nameof(data.SupplierName), "Vui lòng nhập tên nhà cung cấp");

            if (!string.IsNullOrWhiteSpace(data.Email) &&
                !await PartnerDataService.ValidatelSupllierEmailAsync(data.Email, data.SupplierID))
            {
                ModelState.AddModelError(nameof(data.Email), "Email đã được sử dụng bởi nhà cung cấp khác");
            }

            if (string.IsNullOrWhiteSpace(data.Province) ||
                !provinces.Any(p => p.ProvinceName == data.Province))
            {
                ModelState.AddModelError(nameof(data.Province), "Vui lòng chọn tỉnh/thành hợp lệ");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Title = data.SupplierID == 0 ? "Bổ sung" : "Cập nhật";
                ViewBag.Provinces = SelectListHelper.Provinces(provinces);
                return View("Edit", data);
            }

            if (data.SupplierID == 0)
                await PartnerDataService.AddSupplierAsync(data);
            else
                await PartnerDataService.UpdateSupplierAsync(data);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id = 0)
        {
            if (id == 0) return RedirectToAction("Index");

            var data = await PartnerDataService.GetSupplierAsync(id);
            if (data == null)
            {
                return RedirectToAction("Index");
            }
            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CanDelete(int id)
        {
            await PartnerDataService.DeleteSupplierAsync(id);
            return RedirectToAction("Index");
        }

        private async Task LoadProvincesAsync()
        {
            var provinces = await DictionaryDataService.ListProvincesAsync();
            ViewBag.Provinces = SelectListHelper.Provinces(provinces);
        }
    }
}
