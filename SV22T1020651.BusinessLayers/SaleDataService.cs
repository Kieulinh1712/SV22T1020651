using SV22T1020651.BusinessLayers;
using SV22T1020651.DataLayers.Interfaces;
using SV22T1020651.Models.Common;
using SV22T1020651.Models.Sales;

namespace SV22T1020651.BusinessLayers
{
    /// <summary>
    /// Cung cấp các chức năng xử lý dữ liệu liên quan đến bán hàng
    /// bao gồm: đơn hàng (Order) và chi tiết đơn hàng (OrderDetail).
    /// </summary>
    public static class SalesDataService
    {
        private static IOrderRepository orderDB => RepositoryConfiguration.GetOrders();

        #region Order

        public static async Task<PagedResult<OrderViewInfo>> ListOrdersAsync(OrderSearchInput input)
        {
            return await orderDB.ListAsync(input);
        }

        public static async Task<OrderViewInfo?> GetOrderAsync(int orderID)
        {
            return await orderDB.GetAsync(orderID);
        }

        public static async Task<PagedResult<OrderViewInfo>> ListCustomerOrdersAsync(int customerID, int page, int pageSize, OrderStatusEnum? status)
        {
            if (customerID <= 0)
            {
                return new PagedResult<OrderViewInfo>
                {
                    Page = page,
                    PageSize = pageSize,
                    RowCount = 0,
                    DataItems = new List<OrderViewInfo>()
                };
            }

            return await orderDB.ListByCustomerAsync(customerID, page, pageSize, status);
        }

        public static async Task<OrderViewInfo?> GetCustomerOrderAsync(int customerID, int orderID)
        {
            if (customerID <= 0 || orderID <= 0)
                return null;

            return await orderDB.GetByCustomerAsync(customerID, orderID);
        }

        public static async Task<bool> IsOwnedByCustomerAsync(int customerID, int orderID)
        {
            if (customerID <= 0 || orderID <= 0)
                return false;

            return await orderDB.IsOwnedByCustomerAsync(customerID, orderID);
        }

        public static async Task EnsureStorageAsync()
        {
            await orderDB.EnsureStorageAsync();
        }

        public static async Task<int> AddOrderAsync(Order data)
        {
            if (data.CustomerID.GetValueOrDefault() <= 0)
                return 0;
            if (string.IsNullOrWhiteSpace(data.DeliveryProvince))
                return 0;
            if (string.IsNullOrWhiteSpace(data.DeliveryAddress))
                return 0;

            data.Status = OrderStatusEnum.New;
            data.OrderTime = DateTime.Now;

            return await orderDB.AddAsync(data);
        }

        public static async Task<int> AddOrderAsync(Order data, List<OrderDetailViewInfo> details)
        {
            if (data.CustomerID.GetValueOrDefault() <= 0)
                return 0;
            if (string.IsNullOrWhiteSpace(data.DeliveryProvince))
                return 0;
            if (string.IsNullOrWhiteSpace(data.DeliveryAddress))
                return 0;
            if (details == null || details.Count == 0)
                return 0;

            var orderDetails = details
                .Select(item => new OrderDetail
                {
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    SalePrice = item.SalePrice
                })
                .ToList();

            if (orderDetails.Any(item => item.ProductID <= 0 || item.Quantity <= 0 || item.SalePrice < 0))
                return 0;

            data.Status = OrderStatusEnum.New;
            data.OrderTime = DateTime.Now;

            return await orderDB.AddAsync(data, orderDetails);
        }

        public static async Task<bool> UpdateOrderAsync(Order data)
        {
            if (data.OrderID <= 0)
                return false;
            if (data.CustomerID.GetValueOrDefault() <= 0)
                return false;
            if (string.IsNullOrWhiteSpace(data.DeliveryProvince))
                return false;
            if (string.IsNullOrWhiteSpace(data.DeliveryAddress))
                return false;

            var currentOrder = await orderDB.GetAsync(data.OrderID);
            if (currentOrder == null)
                return false;

            if (currentOrder.Status != OrderStatusEnum.New)
                return false;

            return await orderDB.UpdateAsync(data);
        }

        public static async Task<bool> DeleteOrderAsync(int orderID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New &&
                order.Status != OrderStatusEnum.Cancelled &&
                order.Status != OrderStatusEnum.Rejected)
                return false;

            return await orderDB.DeleteAsync(orderID);
        }

        #endregion

        #region Order Status Processing

        public static async Task<bool> AcceptOrderAsync(int orderID, int employeeID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New)
                return false;

            order.EmployeeID = employeeID;
            order.AcceptTime = DateTime.Now;
            order.Status = OrderStatusEnum.Accepted;

            return await orderDB.UpdateAsync(order);
        }

        public static async Task<bool> ConfirmPaymentAsync(int orderID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.IsPaid)
                return true;

            if (!string.Equals(order.PaymentMethod, "BANK_TRANSFER", StringComparison.OrdinalIgnoreCase))
                return false;

            if (order.Status == OrderStatusEnum.Cancelled || order.Status == OrderStatusEnum.Rejected)
                return false;

            order.IsPaid = true;
            order.PaidTime = DateTime.Now;

            return await orderDB.UpdateAsync(order);
        }

        public static async Task<bool> RejectOrderAsync(int orderID, int employeeID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New)
                return false;

            order.EmployeeID = employeeID;
            order.FinishedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Rejected;

            return await orderDB.UpdateAsync(order);
        }

        public static async Task<bool> CancelOrderAsync(int orderID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New &&
                order.Status != OrderStatusEnum.Accepted)
                return false;

            order.FinishedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Cancelled;

            return await orderDB.UpdateAsync(order);
        }

        public static async Task<bool> ShipOrderAsync(int orderID, int shipperID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.Accepted)
                return false;

            if (string.Equals(order.PaymentMethod, "BANK_TRANSFER", StringComparison.OrdinalIgnoreCase) && !order.IsPaid)
                return false;

            order.ShipperID = shipperID;
            order.ShippedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Shipping;

            return await orderDB.UpdateAsync(order);
        }

        public static async Task<bool> CompleteOrderAsync(int orderID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.Shipping)
                return false;

            order.FinishedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Completed;

            return await orderDB.UpdateAsync(order);
        }

        #endregion

        #region Order Detail

        public static async Task<List<OrderDetailViewInfo>> ListDetailsAsync(int orderID)
        {
            return await orderDB.ListDetailsAsync(orderID);
        }

        public static async Task<OrderDetailViewInfo?> GetDetailAsync(int orderID, int productID)
        {
            return await orderDB.GetDetailAsync(orderID, productID);
        }

        public static async Task<bool> AddDetailAsync(OrderDetail data)
        {
            if (data.OrderID <= 0 || data.ProductID <= 0)
                return false;
            if (data.Quantity <= 0 || data.SalePrice < 0)
                return false;

            var order = await orderDB.GetAsync(data.OrderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New && order.Status != OrderStatusEnum.Accepted)
                return false;

            return await orderDB.AddDetailAsync(data);
        }

        public static async Task<bool> UpdateDetailAsync(OrderDetail data)
        {
            if (data.OrderID <= 0 || data.ProductID <= 0)
                return false;
            if (data.Quantity <= 0 || data.SalePrice < 0)
                return false;

            var order = await orderDB.GetAsync(data.OrderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New && order.Status != OrderStatusEnum.Accepted)
                return false;

            return await orderDB.UpdateDetailAsync(data);
        }

        public static async Task<bool> DeleteDetailAsync(int orderID, int productID)
        {
            if (orderID <= 0 || productID <= 0)
                return false;

            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New && order.Status != OrderStatusEnum.Accepted)
                return false;

            return await orderDB.DeleteDetailAsync(orderID, productID);
        }

        public static async Task<int> AddOrderAsync(int customerID, string province, string address)
        {
            return await AddOrderAsync(new Order()
            {
                CustomerID = customerID == 0 ? null : customerID,
                DeliveryProvince = province,
                DeliveryAddress = address
            });
        }

        public static async Task<int> AddOrderAsync(int customerID, string province, string address, List<OrderDetailViewInfo> details)
        {
            return await AddOrderAsync(new Order()
            {
                CustomerID = customerID == 0 ? null : customerID,
                DeliveryProvince = province,
                DeliveryAddress = address
            }, details);
        }

        public static async Task<decimal> GetRevenueByDateAsync(DateTime date)
        {
            return await orderDB.GetRevenueByDateAsync(date);
        }

        public static async Task<int> GetOrderCountByDateAsync(DateTime date)
        {
            return await orderDB.GetOrderCountByDateAsync(date);
        }

        public static async Task<List<TopSellingProductInfo>> GetTopSellingProductsAsync(int topN = 5)
        {
            return await orderDB.GetTopSellingProductsAsync(topN);
        }

        public static async Task<List<OrderDashboardItem>> GetRecentOrdersAsync(int topN = 5)
        {
            return await orderDB.GetRecentOrdersAsync(topN);
        }

        public static async Task<List<MonthlyRevenueItem>> GetMonthlyRevenueAsync(int year)
        {
            return await orderDB.GetMonthlyRevenueAsync(year);
        }

        #endregion
    }
}
