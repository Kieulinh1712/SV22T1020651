using Microsoft.AspNetCore.Mvc.Rendering;
using SV22T1020651.Models.Catalog;
using SV22T1020651.Models.Common;

namespace SV22T1020651.Shop.Models.Catalog
{
    public class ProductCatalogPageViewModel
    {
        public ProductSearchInput SearchInput { get; set; } = new();
        public PagedResult<ProductListItemViewModel> Products { get; set; } = new();
        public List<SelectListItem> Categories { get; set; } = new();
    }
}
