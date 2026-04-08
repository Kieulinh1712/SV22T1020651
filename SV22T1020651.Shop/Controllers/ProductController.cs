using Microsoft.AspNetCore.Mvc;
using SV22T1020651.Models.Catalog;
using SV22T1020651.Shop.AppCodes;
using SV22T1020651.Shop.Models.Catalog;
using SV22T1020651.Shop.Services;

namespace SV22T1020651.Shop.Controllers
{
    public class ProductController : Controller
    {
        public async Task<IActionResult> Index(ProductSearchInput input)
        {
            var model = await BuildCatalogPageAsync(input);
            return View(model);
        }

        public async Task<IActionResult> Category(int categoryId, int page = 1)
        {
            var input = new ProductSearchInput
            {
                CategoryID = categoryId,
                Page = page
            };

            var model = await BuildCatalogPageAsync(input);
            return View(nameof(Index), model);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var model = await CatalogQueryService.GetProductDetailsAsync(id);
            if (model == null)
            {
                TempData["ErrorMessage"] = "Sản phẩm không tồn tại hoặc đã ngừng kinh doanh.";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        private static async Task<ProductCatalogPageViewModel> BuildCatalogPageAsync(ProductSearchInput input)
        {
            if (input.Page <= 0)
                input.Page = 1;
            input.PageSize = ApplicationContext.PageSize;
            if (input.MinPrice < 0)
                input.MinPrice = 0;
            if (input.MaxPrice < 0)
                input.MaxPrice = 0;
            if (input.MinPrice > 0 && input.MaxPrice > 0 && input.MinPrice > input.MaxPrice)
                (input.MinPrice, input.MaxPrice) = (input.MaxPrice, input.MinPrice);

            return new ProductCatalogPageViewModel
            {
                SearchInput = input,
                Products = await CatalogQueryService.SearchProductsAsync(input),
                Categories = await CatalogQueryService.GetCategoryOptionsAsync()
            };
        }
    }
}
