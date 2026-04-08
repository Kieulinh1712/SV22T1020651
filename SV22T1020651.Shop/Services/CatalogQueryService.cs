using Microsoft.AspNetCore.Mvc.Rendering;
using SV22T1020651.BusinessLayers;
using SV22T1020651.Models.Catalog;
using SV22T1020651.Models.Common;
using SV22T1020651.Shop.Models.Catalog;

namespace SV22T1020651.Shop.Services
{
    public static class CatalogQueryService
    {
        public static async Task<PagedResult<ProductListItemViewModel>> SearchProductsAsync(ProductSearchInput input)
        {
            var minPrice = input.MinPrice ?? 0;
            var maxPrice = input.MaxPrice ?? 0;

            if (minPrice < 0)
                minPrice = 0;
            if (maxPrice < 0)
                maxPrice = 0;

            if (minPrice > 0 && maxPrice > 0 && minPrice > maxPrice)
                (minPrice, maxPrice) = (maxPrice, minPrice);

            input.MinPrice = minPrice;
            input.MaxPrice = maxPrice;

            var result = await CatalogDataService.ListProductsForSaleAsync(input);
            return new PagedResult<ProductListItemViewModel>
            {
                Page = result.Page,
                PageSize = result.PageSize,
                RowCount = result.RowCount,
                DataItems = result.DataItems.Select(x => new ProductListItemViewModel
                {
                    ProductID = x.ProductID,
                    ProductName = x.ProductName,
                    ProductDescription = x.ProductDescription,
                    CategoryID = x.CategoryID,
                    Unit = x.Unit,
                    Price = x.Price,
                    Photo = x.Photo,
                    CategoryName = x.CategoryName,
                    CategoryDescription = x.CategoryDescription
                }).ToList()
            };
        }

        public static async Task<ProductDetailsViewModel?> GetProductDetailsAsync(int productId)
        {
            var data = await CatalogDataService.GetProductDetailsForSaleAsync(productId);
            if (data == null)
                return null;

            return new ProductDetailsViewModel
            {
                Product = data.Product,
                CategoryName = data.CategoryName,
                CategoryDescription = data.CategoryDescription,
                SupplierName = data.SupplierName,
                SupplierProvince = data.SupplierProvince,
                Attributes = data.Attributes,
                Photos = data.Photos,
                RelatedProducts = data.RelatedProducts.Select(x => new ProductListItemViewModel
                {
                    ProductID = x.ProductID,
                    ProductName = x.ProductName,
                    ProductDescription = x.ProductDescription,
                    CategoryID = x.CategoryID,
                    Unit = x.Unit,
                    Price = x.Price,
                    Photo = x.Photo,
                    CategoryName = x.CategoryName,
                    CategoryDescription = x.CategoryDescription
                }).ToList()
            };
        }

        public static async Task<List<SelectListItem>> GetCategoryOptionsAsync()
        {
            var categories = await CatalogDataService.ListCategoriesAsync(new PaginationSearchInput
            {
                Page = 1,
                PageSize = 1000,
                SearchValue = string.Empty
            });

            var items = categories.DataItems
                .Select(x => new SelectListItem(x.CategoryName, x.CategoryID.ToString()))
                .ToList();

            items.Insert(0, new SelectListItem("Tất cả loại hàng", "0"));
            return items;
        }
    }
}
