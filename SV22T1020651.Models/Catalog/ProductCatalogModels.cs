namespace SV22T1020651.Models.Catalog
{
    public class ProductListItemInfo : Product
    {
        public string CategoryName { get; set; } = string.Empty;
        public string? CategoryDescription { get; set; }
    }

    public class ProductDetailsInfo
    {
        public Product Product { get; set; } = new();
        public string CategoryName { get; set; } = string.Empty;
        public string? CategoryDescription { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public string SupplierProvince { get; set; } = string.Empty;
        public List<ProductAttribute> Attributes { get; set; } = new();
        public List<ProductPhoto> Photos { get; set; } = new();
        public List<ProductListItemInfo> RelatedProducts { get; set; } = new();
    }
}
