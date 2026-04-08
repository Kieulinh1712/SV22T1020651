using SV22T1020651.DataLayers.Interfaces;
using SV22T1020651.Models.Common;
using SV22T1020651.Models.Partner;

namespace SV22T1020651.BusinessLayers
{
    public static class PartnerDataService
    {
        private static ISupplierRepository supplierDB => RepositoryConfiguration.GetSuppliers();
        private static ICustomerRepository customerDB => RepositoryConfiguration.GetCustomers();
        private static IGenericRepository<Shipper> shipperDB => RepositoryConfiguration.GetShippers();

        #region Supplier

        public static async Task<PagedResult<Supplier>> ListSuppliersAsync(PaginationSearchInput input)
        {
            return await supplierDB.ListAsync(input);
        }

        public static async Task<Supplier?> GetSupplierAsync(int supplierID)
        {
            return await supplierDB.GetAsync(supplierID);
        }

        public static async Task<int> AddSupplierAsync(Supplier data)
        {
            return await supplierDB.AddAsync(data);
        }

        public static async Task<bool> UpdateSupplierAsync(Supplier data)
        {
            return await supplierDB.UpdateAsync(data);
        }

        public static async Task<bool> DeleteSupplierAsync(int supplierID)
        {
            if (await supplierDB.IsUsedAsync(supplierID))
                return false;

            return await supplierDB.DeleteAsync(supplierID);
        }

        public static async Task<bool> IsUsedSupplierAsync(int supplierID)
        {
            return await supplierDB.IsUsedAsync(supplierID);
        }

        public static async Task<(bool Success, string ErrorMessage)> ResetCustomerPasswordAsync(int customerID, string newPassword)
        {
            bool success = await customerDB.ResetPasswordAsync(customerID, newPassword);
            return success
                ? (true, string.Empty)
                : (false, "Không thể đặt lại mật khẩu khách hàng.");
        }

        #endregion

        #region Customer

        public static async Task<PagedResult<Customer>> ListCustomersAsync(PaginationSearchInput input)
        {
            return await customerDB.ListAsync(input);
        }

        public static async Task<Customer?> GetCustomerAsync(int customerID)
        {
            return await customerDB.GetAsync(customerID);
        }

        public static async Task<int> AddCustomerAsync(Customer data)
        {
            return await customerDB.AddAsync(data);
        }

        public static async Task<bool> UpdateCustomerAsync(Customer data)
        {
            return await customerDB.UpdateAsync(data);
        }

        public static async Task<bool> DeleteCustomerAsync(int customerID)
        {
            await customerDB.DetachOrdersAsync(customerID);
            return await customerDB.DeleteAsync(customerID);
        }

        public static async Task<bool> IsUsedCustomerAsync(int customerID)
        {
            return await customerDB.IsUsedAsync(customerID);
        }

        public static async Task<bool> ValidatelCustomerEmailAsync(string email, int customerID = 0)
        {
            return await customerDB.ValidateEmailAsync(email, customerID);
        }

        public static async Task<Customer?> AuthenticateCustomerAsync(string email, string password)
        {
            return await customerDB.AuthenticateAsync(email, password);
        }

        public static async Task<Customer?> RegisterCustomerAsync(Customer data)
        {
            return await customerDB.RegisterAsync(data);
        }

        public static async Task<(bool Success, string ErrorMessage)> ChangeCustomerPasswordAsync(int customerID, string currentPassword, string newPassword)
        {
            var success = await customerDB.ChangePasswordAsync(customerID, currentPassword, newPassword);
            return success
                ? (true, string.Empty)
                : (false, "Không thể đổi mật khẩu khách hàng.");
        }

        #endregion

        #region Shipper

        public static async Task<PagedResult<Shipper>> ListShippersAsync(PaginationSearchInput input)
        {
            return await shipperDB.ListAsync(input);
        }

        public static async Task<Shipper?> GetShipperAsync(int shipperID)
        {
            return await shipperDB.GetAsync(shipperID);
        }

        public static async Task<int> AddShipperAsync(Shipper data)
        {
            return await shipperDB.AddAsync(data);
        }

        public static async Task<bool> UpdateShipperAsync(Shipper data)
        {
            return await shipperDB.UpdateAsync(data);
        }

        public static async Task<bool> DeleteShipperAsync(int shipperID)
        {
            if (await shipperDB.IsUsedAsync(shipperID))
                return false;

            return await shipperDB.DeleteAsync(shipperID);
        }

        public static async Task<bool> IsUsedShipperAsync(int shipperID)
        {
            return await shipperDB.IsUsedAsync(shipperID);
        }

        public static async Task<IEnumerable<object>> GetSupplierAsync()
        {
            var input = new PaginationSearchInput()
            {
                Page = 1,
                PageSize = 0,
                SearchValue = ""
            };
            return (await supplierDB.ListAsync(input)).DataItems.Cast<object>();
        }

        public static async Task<bool> ValidatelSupllierEmailAsync(string email, int supplierID)
        {
            return await supplierDB.ValidateEmailAsync(email, supplierID);
        }

        #endregion
    }
}
