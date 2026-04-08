using Microsoft.AspNetCore.Mvc.Rendering;
using SV22T1020651.Models.Catalog;
using SV22T1020651.Models.DataDictionary;
using SV22T1020651.Models.Partner;
using SV22T1020651.Models.Sales;

namespace SV22T1020651.Admin
{
    /// <summary>
    /// Lớp cung cấp các hàm tiện ích dùng cho SelectList (DropDownList)
    /// </summary>
    public static class SelectListHelper
    {
        public static List<SelectListItem> Provinces(IEnumerable<Province> provinces)
        {
            var list = new List<SelectListItem>()
            {
                new SelectListItem() { Value = "", Text = "-- Tỉnh/Thành phố --"}
            };

            foreach (var item in provinces)
            {
                list.Add(new SelectListItem()
                {
                    Value = item.ProvinceName,
                    Text = item.ProvinceName
                });
            }

            return list;
        }

        public static List<SelectListItem> Categories(IEnumerable<Category> categories)
        {
            var list = new List<SelectListItem>()
            {
                new SelectListItem() { Value = "0", Text = "-- Loại hàng --"}
            };

            foreach (var item in categories)
            {
                list.Add(new SelectListItem()
                {
                    Value = item.CategoryID.ToString(),
                    Text = item.CategoryName
                });
            }

            return list;
        }

        public static List<SelectListItem> Suppliers(IEnumerable<Supplier> suppliers)
        {
            var list = new List<SelectListItem>()
            {
                new SelectListItem() { Value = "0", Text = "-- Nhà cung cấp --"}
            };

            foreach (var item in suppliers)
            {
                list.Add(new SelectListItem()
                {
                    Value = item.SupplierID.ToString(),
                    Text = item.SupplierName
                });
            }

            return list;
        }

        public static List<SelectListItem> Customers(IEnumerable<Customer> customers)
        {
            var list = new List<SelectListItem>()
            {
                new SelectListItem() { Value = "0", Text = "-- Khách hàng --"}
            };

            foreach (var item in customers)
            {
                list.Add(new SelectListItem()
                {
                    Value = item.CustomerID.ToString(),
                    Text = item.CustomerName
                });
            }

            return list;
        }

        public static List<SelectListItem> Shippers(IEnumerable<Shipper> shippers)
        {
            var list = new List<SelectListItem>()
            {
                new SelectListItem() { Value = "0", Text = "-- Người giao hàng --"}
            };

            foreach (var item in shippers)
            {
                list.Add(new SelectListItem()
                {
                    Value = item.ShipperID.ToString(),
                    Text = item.ShipperName
                });
            }

            return list;
        }

        /// <summary>
        /// Các trạng thái của đơn hàng
        /// </summary>
        /// <returns></returns>
        public static List<SelectListItem> OrderStatus()
        {
            return new List<SelectListItem>
            {
                new SelectListItem() { Value = "", Text = "-- Tất cả --" },
                new SelectListItem() { Value = ((int)OrderStatusEnum.New).ToString(), Text = OrderStatusEnum.New.GetShortDescription() },
                new SelectListItem() { Value = ((int)OrderStatusEnum.Accepted).ToString(), Text = OrderStatusEnum.Accepted.GetShortDescription() },
                new SelectListItem() { Value = ((int)OrderStatusEnum.Shipping).ToString(), Text = OrderStatusEnum.Shipping.GetShortDescription() },
                new SelectListItem() { Value = ((int)OrderStatusEnum.Completed).ToString(), Text = OrderStatusEnum.Completed.GetShortDescription() },
                new SelectListItem() { Value = ((int)OrderStatusEnum.Rejected).ToString(), Text = OrderStatusEnum.Rejected.GetShortDescription() },
                new SelectListItem() { Value = ((int)OrderStatusEnum.Cancelled).ToString(), Text = OrderStatusEnum.Cancelled.GetShortDescription() },
            };
        }
    }
}
