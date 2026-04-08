using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020651.BusinessLayers;
using SV22T1020651.Models.Catalog;
using SV22T1020651.Models.Common;

namespace SV22T1020651.Admin.Controllers
{
    [Authorize(Roles = $"{WebUserRoles.Administrator},{WebUserRoles.DataManager}")]
    public class ProductController : Controller
    {
        public const string SEARCH_PRODUCT = "SearchProduct";

        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<ProductSearchInput>(SEARCH_PRODUCT);

            if (input == null)
            {
                input = new ProductSearchInput()
                {
                    Page = 1,
                    PageSize = ApplicationContext.PageSize,
                    SearchValue = string.Empty,
                    CategoryID = 0,
                    SupplierID = 0,
                    MinPrice = null,
                    MaxPrice = null
                };
            }

            LoadSearchOptionsAsync().GetAwaiter().GetResult();
            return View(input);
        }

        public async Task<IActionResult> Search(ProductSearchInput input)
        {
            NormalizePriceRange(input);
            var result = await CatalogDataService.ListProductsAsync(input);
            ApplicationContext.SetSessionData(SEARCH_PRODUCT, input);
            return View(result);
        }

        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung mặt hàng";

            var model = new Product()
            {
                ProductID = 0,
                IsSelling = true
            };

            PrepareEditViewAsync(model).GetAwaiter().GetResult();
            return View("Edit", model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật mặt hàng";

            var model = await CatalogDataService.GetProductAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            await PrepareEditViewAsync(model);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveData(Product data, IFormFile? uploadPhoto)
        {
            ViewBag.Title = data.ProductID == 0 ? "Bổ sung mặt hàng" : "Cập nhật mặt hàng";

            if (string.IsNullOrWhiteSpace(data.ProductName))
                ModelState.AddModelError(nameof(data.ProductName), "Tên mặt hàng không được bỏ trống");

            if (data.Price <= 0)
                ModelState.AddModelError(nameof(data.Price), "Giá phải lớn hơn 0");

            if (!ModelState.IsValid)
            {
                await PrepareEditViewAsync(data);
                return View("Edit", data);
            }

            if (uploadPhoto != null)
            {
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(uploadPhoto.FileName)}";
                var path = Path.Combine(ApplicationContext.WWWRootPath, "images/products", fileName);

                using var stream = new FileStream(path, FileMode.Create);
                await uploadPhoto.CopyToAsync(stream);
                data.Photo = fileName;
            }

            if (string.IsNullOrEmpty(data.Photo))
                data.Photo = "nophoto.png";

            if (data.ProductID == 0)
            {
                await CatalogDataService.AddProductAsync(data);
                var input = new ProductSearchInput()
                {
                    Page = 1,
                    PageSize = ApplicationContext.PageSize,
                    SearchValue = data.ProductName,
                    CategoryID = 0,
                    SupplierID = 0,
                    MinPrice = null,
                    MaxPrice = null
                };
                ApplicationContext.SetSessionData(SEARCH_PRODUCT, input);
            }
            else
            {
                await CatalogDataService.UpdateProductAsync(data);
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var model = await CatalogDataService.GetProductAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            var category = model.CategoryID.HasValue
                ? await CatalogDataService.GetCategoryAsync(model.CategoryID.Value)
                : null;
            var supplier = model.SupplierID.HasValue
                ? await PartnerDataService.GetSupplierAsync(model.SupplierID.Value)
                : null;

            ViewBag.CategoryName = category?.CategoryName ?? "Chưa phân loại";
            ViewBag.SupplierName = supplier?.SupplierName ?? "Đang cập nhật";
            ViewBag.AllowDelete = !(await CatalogDataService.IsUsedProductAsync(id));

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, IFormCollection form)
        {
            bool success = await CatalogDataService.DeleteProductAsync(id);
            TempData[success ? "SuccessMessage" : "ErrorMessage"] = success
                ? "Xóa mặt hàng thành công!"
                : "Không thể xóa mặt hàng này vì đã có dữ liệu liên quan.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            var model = await CatalogDataService.GetProductAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            var category = model.CategoryID.HasValue
                ? await CatalogDataService.GetCategoryAsync(model.CategoryID.Value)
                : null;
            var supplier = model.SupplierID.HasValue
                ? await PartnerDataService.GetSupplierAsync(model.SupplierID.Value)
                : null;

            ViewBag.Title = "Chi tiết mặt hàng";
            ViewBag.CategoryName = category?.CategoryName ?? "Chưa phân loại";
            ViewBag.SupplierName = supplier?.SupplierName ?? "Đang cập nhật";
            ViewBag.Attributes = await CatalogDataService.ListAttributesAsync(id);

            return View(model);
        }

        public async Task<IActionResult> CreateAttribute(int id)
        {
            var attributes = await CatalogDataService.ListAttributesAsync(id);
            var model = new ProductAttribute()
            {
                ProductID = id,
                AttributeID = 0,
                DisplayOrder = attributes.Any() ? attributes.Max(x => x.DisplayOrder) + 1 : 1
            };
            return View("EditAttribute", model);
        }

        public async Task<IActionResult> EditAttribute(int id, long attributeId)
        {
            var model = await CatalogDataService.GetAttributeAsync(attributeId);
            if (model == null)
                return RedirectToAction("Edit", new { id });

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveAttribute(ProductAttribute data)
        {
            if (data.ProductID <= 0)
                return RedirectToAction("Index");

            if (string.IsNullOrWhiteSpace(data.AttributeName))
                ModelState.AddModelError(nameof(data.AttributeName), "Vui lòng nhập tên thuộc tính");
            if (string.IsNullOrWhiteSpace(data.AttributeValue))
                ModelState.AddModelError(nameof(data.AttributeValue), "Vui lòng nhập giá trị");
            if (data.DisplayOrder < 1)
                ModelState.AddModelError(nameof(data.DisplayOrder), "Vui lòng nhập thứ tự hiển thị từ 1 trở lên");

            if (!ModelState.IsValid)
                return View("EditAttribute", data);

            if (data.AttributeID == 0)
                await CatalogDataService.AddAttributeAsync(data);
            else
                await CatalogDataService.UpdateAttributeAsync(data);

            return RedirectToAction("Edit", new { id = data.ProductID });
        }

        public async Task<IActionResult> DeleteAttribute(int id, long attributeId)
        {
            await CatalogDataService.DeleteAttributeAsync(attributeId);
            TempData["SuccessMessage"] = "Xóa thuộc tính thành công!";
            return RedirectToAction("Edit", new { id });
        }

        public IActionResult CreatePhoto(int id)
        {
            var model = new ProductPhoto()
            {
                ProductID = id,
                PhotoID = 0,
                IsHidden = false,
                DisplayOrder = 1
            };
            return View("EditPhoto", model);
        }

        public async Task<IActionResult> EditPhoto(int id, long photoId)
        {
            var model = await CatalogDataService.GetPhotoAsync(photoId);
            if (model == null)
                return RedirectToAction("Edit", new { id });

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SavePhoto(ProductPhoto data, IFormFile? uploadPhoto)
        {
            if (data.ProductID <= 0)
                return RedirectToAction("Index");

            data.Description ??= string.Empty;

            if (uploadPhoto != null)
            {
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(uploadPhoto.FileName)}";
                var path = Path.Combine(ApplicationContext.WWWRootPath, "images/products", fileName);

                using var stream = new FileStream(path, FileMode.Create);
                await uploadPhoto.CopyToAsync(stream);
                data.Photo = fileName;
            }

            if (string.IsNullOrWhiteSpace(data.Photo))
                ModelState.AddModelError(nameof(data.Photo), "Vui lòng chọn ảnh cho mặt hàng");

            if (data.DisplayOrder < 1)
                ModelState.AddModelError(nameof(data.DisplayOrder), "Vui lòng nhập thứ tự hiển thị từ 1 trở lên");

            if (!ModelState.IsValid)
                return View("EditPhoto", data);

            bool success;
            if (data.PhotoID == 0)
            {
                success = await CatalogDataService.AddPhotoAsync(data) > 0;
                TempData[success ? "SuccessMessage" : "ErrorMessage"] = success
                    ? "Thêm ảnh thành công!"
                    : "Không thể thêm ảnh cho mặt hàng.";
            }
            else
            {
                success = await CatalogDataService.UpdatePhotoAsync(data);
                TempData[success ? "SuccessMessage" : "ErrorMessage"] = success
                    ? "Cập nhật ảnh thành công!"
                    : "Không thể cập nhật ảnh cho mặt hàng.";
            }

            return Redirect($"~/Product/Edit/{data.ProductID}#photos");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePhoto(int id, long photoId)
        {
            await CatalogDataService.DeletePhotoAsync(photoId);
            TempData["SuccessMessage"] = "Xóa ảnh thành công!";
            return RedirectToAction("Edit", new { id });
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

        private async Task LoadSearchOptionsAsync()
        {
            var input = new PaginationSearchInput()
            {
                Page = 1,
                PageSize = 0,
                SearchValue = string.Empty
            };

            var categories = await CatalogDataService.ListCategoriesAsync(input);
            var suppliers = await PartnerDataService.ListSuppliersAsync(input);

            ViewBag.Categories = SelectListHelper.Categories(categories.DataItems);
            ViewBag.Suppliers = SelectListHelper.Suppliers(suppliers.DataItems);
        }

        private async Task PrepareEditViewAsync(Product model)
        {
            await LoadSearchOptionsAsync();

            if (model.ProductID > 0)
            {
                ViewBag.Attributes = await CatalogDataService.ListAttributesAsync(model.ProductID);
                ViewBag.Photos = await CatalogDataService.ListPhotosAsync(model.ProductID);
            }
            else
            {
                ViewBag.Attributes = new List<ProductAttribute>();
                ViewBag.Photos = new List<ProductPhoto>();
            }
        }
    }
}
