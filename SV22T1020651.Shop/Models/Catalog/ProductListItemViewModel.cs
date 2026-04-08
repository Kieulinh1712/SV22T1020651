namespace SV22T1020651.Shop.Models.Catalog
{
    public class ProductListItemViewModel
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ProductDescription { get; set; }
        public string Unit { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? Photo { get; set; }
        public int? CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? CategoryDescription { get; set; }
    }
}
