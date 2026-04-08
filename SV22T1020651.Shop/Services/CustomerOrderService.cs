using Microsoft.AspNetCore.Mvc.Rendering;
using SV22T1020651.BusinessLayers;
using SV22T1020651.Models.Common;
using SV22T1020651.Models.Sales;
using SV22T1020651.Shop.Models.Order;

namespace SV22T1020651.Shop.Services
{
    public static class CustomerOrderService
    {
        public static async Task<int> CreateOrderAsync(
            int customerId,
            string deliveryName,
            string deliveryPhone,
            string contactEmail,
            string deliveryProvince,
            string deliveryAddress,
            string paymentMethod,
            string? deliveryNote,
            IEnumerable<OrderDetailViewInfo> cartItems)
        {
            var order = new Order
            {
                CustomerID = customerId,
                DeliveryName = deliveryName,
                DeliveryPhone = deliveryPhone,
                ContactEmail = contactEmail,
                DeliveryProvince = deliveryProvince,
                DeliveryAddress = deliveryAddress,
                DeliveryNote = deliveryNote,
                PaymentMethod = paymentMethod,
                IsPaid = false,
                PaidTime = null,
                EmployeeID = null
            };

            return await SalesDataService.AddOrderAsync(order, cartItems.ToList());
        }

        public static async Task<PagedResult<OrderHistoryItemViewModel>> SearchOrdersAsync(int customerId, int page, int pageSize, OrderStatusEnum? status)
        {
            var result = await SalesDataService.ListCustomerOrdersAsync(customerId, page, pageSize, status);
            return new PagedResult<OrderHistoryItemViewModel>
            {
                Page = result.Page,
                PageSize = result.PageSize,
                RowCount = result.RowCount,
                DataItems = result.DataItems.Select(x => new OrderHistoryItemViewModel
                {
                    OrderID = x.OrderID,
                    CustomerID = x.CustomerID,
                    EmployeeID = x.EmployeeID,
                    OrderTime = x.OrderTime,
                    AcceptTime = x.AcceptTime,
                    ShipperID = x.ShipperID,
                    ShippedTime = x.ShippedTime,
                    FinishedTime = x.FinishedTime,
                    Status = x.Status,
                    DeliveryName = x.DeliveryName,
                    DeliveryPhone = x.DeliveryPhone,
                    ContactEmail = x.ContactEmail,
                    DeliveryProvince = x.DeliveryProvince,
                    DeliveryAddress = x.DeliveryAddress,
                    DeliveryNote = x.DeliveryNote,
                    PaymentMethod = x.PaymentMethod,
                    IsPaid = x.IsPaid,
                    PaidTime = x.PaidTime,
                    EmployeeName = x.EmployeeName,
                    CustomerName = x.CustomerName,
                    CustomerContactName = x.CustomerContactName,
                    CustomerEmail = x.CustomerEmail,
                    CustomerPhone = x.CustomerPhone,
                    CustomerAddress = x.CustomerAddress,
                    ShipperName = x.ShipperName,
                    ShipperPhone = x.ShipperPhone,
                    TotalAmount = x.TotalAmount,
                    TotalItems = x.TotalItems
                }).ToList()
            };
        }

        public static async Task<OrderDetailsPageViewModel?> GetOrderDetailsAsync(int customerId, int orderId)
        {
            var order = await SalesDataService.GetCustomerOrderAsync(customerId, orderId);
            if (order == null)
                return null;

            var details = await SalesDataService.ListDetailsAsync(orderId);
            return new OrderDetailsPageViewModel
            {
                Order = order,
                Details = details
            };
        }

        public static async Task<bool> CancelOrderAsync(int customerId, int orderId)
        {
            if (!await SalesDataService.IsOwnedByCustomerAsync(customerId, orderId))
                return false;

            return await SalesDataService.CancelOrderAsync(orderId);
        }

        public static async Task<List<SelectListItem>> GetProvinceOptionsAsync()
        {
            var provinces = await DictionaryDataService.ListProvincesAsync();
            return provinces.Select(x => new SelectListItem(x.ProvinceName, x.ProvinceName)).ToList();
        }
    }
}
