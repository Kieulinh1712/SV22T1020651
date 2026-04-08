using SV22T1020651.Models.Sales;

namespace SV22T1020651.Shop.AppCodes
{
    public static class ShoppingCartService
    {
        private const string CartKey = "shopping-cart";

        public static List<OrderDetailViewInfo> GetShoppingCart()
        {
            var cart = ApplicationContext.GetSessionData<List<OrderDetailViewInfo>>(CartKey);
            if (cart != null)
                return cart;

            cart = new List<OrderDetailViewInfo>();
            ApplicationContext.SetSessionData(CartKey, cart);
            return cart;
        }

        public static OrderDetailViewInfo? GetCartItem(int productId)
        {
            return GetShoppingCart().FirstOrDefault(item => item.ProductID == productId);
        }

        public static void AddItem(OrderDetailViewInfo item)
        {
            var cart = GetShoppingCart();
            var existingItem = cart.FirstOrDefault(x => x.ProductID == item.ProductID);
            if (existingItem == null)
            {
                cart.Add(item);
            }
            else
            {
                existingItem.Quantity += item.Quantity;
                existingItem.SalePrice = item.SalePrice;
            }

            ApplicationContext.SetSessionData(CartKey, cart);
        }

        public static void UpdateItem(int productId, int quantity, decimal salePrice)
        {
            var cart = GetShoppingCart();
            var item = cart.FirstOrDefault(x => x.ProductID == productId);
            if (item == null)
                return;

            item.Quantity = quantity;
            item.SalePrice = salePrice;
            ApplicationContext.SetSessionData(CartKey, cart);
        }

        public static void RemoveItem(int productId)
        {
            var cart = GetShoppingCart();
            var item = cart.FirstOrDefault(x => x.ProductID == productId);
            if (item == null)
                return;

            cart.Remove(item);
            ApplicationContext.SetSessionData(CartKey, cart);
        }

        public static void RemoveItems(IEnumerable<int> productIds)
        {
            var selectedIds = productIds.Distinct().ToHashSet();
            if (selectedIds.Count == 0)
                return;

            var cart = GetShoppingCart();
            cart.RemoveAll(x => selectedIds.Contains(x.ProductID));
            ApplicationContext.SetSessionData(CartKey, cart);
        }

        public static void Clear()
        {
            ApplicationContext.SetSessionData(CartKey, new List<OrderDetailViewInfo>());
        }

        public static int CountItems() => GetShoppingCart().Sum(x => x.Quantity);

        public static decimal TotalAmount() => GetShoppingCart().Sum(x => x.Quantity * x.SalePrice);
    }
}
