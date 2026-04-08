using SV22T1020651.BusinessLayers;
using SV22T1020651.Models.Partner;
using SV22T1020651.Shop.Models.Account;

namespace SV22T1020651.Shop.Services
{
    public static class CustomerAccountService
    {
        public static async Task<Customer?> AuthenticateAsync(string email, string password)
        {
            return await PartnerDataService.AuthenticateCustomerAsync(email, password);
        }

        public static async Task<(bool Success, string ErrorMessage, Customer? Customer)> RegisterAsync(RegisterViewModel model)
        {
            model.CustomerName = NormalizeText(model.CustomerName);
            model.ContactName = NormalizeText(model.ContactName);
            model.Phone = NormalizeOptionalText(model.Phone);
            model.Province = NormalizeText(model.Province);
            model.Address = NormalizeText(model.Address);

            if (!await PartnerDataService.ValidatelCustomerEmailAsync(model.Email))
                return (false, "Email đã tồn tại trong hệ thống.", null);

            var customer = await PartnerDataService.RegisterCustomerAsync(new Customer
            {
                CustomerName = model.CustomerName,
                ContactName = model.ContactName,
                Province = model.Province,
                Address = model.Address,
                Phone = model.Phone,
                Email = model.Email,
                Password = model.Password
            });

            return customer == null
                ? (false, "Không thể tạo tài khoản khách hàng.", null)
                : (true, string.Empty, customer);
        }

        public static async Task<ProfileViewModel?> GetProfileAsync(int customerId)
        {
            var customer = await PartnerDataService.GetCustomerAsync(customerId);
            if (customer == null)
                return null;

            return new ProfileViewModel
            {
                CustomerID = customer.CustomerID,
                CustomerName = customer.CustomerName,
                ContactName = customer.ContactName,
                Email = customer.Email,
                Phone = customer.Phone,
                Province = customer.Province ?? string.Empty,
                Address = customer.Address ?? string.Empty
            };
        }

        public static async Task<(bool Success, string ErrorMessage)> UpdateProfileAsync(ProfileViewModel model)
        {
            model.CustomerName = NormalizeText(model.CustomerName);
            model.ContactName = NormalizeText(model.ContactName);
            model.Phone = NormalizeOptionalText(model.Phone);
            model.Province = NormalizeText(model.Province);
            model.Address = NormalizeText(model.Address);

            if (!await PartnerDataService.ValidatelCustomerEmailAsync(model.Email, model.CustomerID))
                return (false, "Email đã được sử dụng bởi tài khoản khác.");

            var customer = new Customer
            {
                CustomerID = model.CustomerID,
                CustomerName = model.CustomerName,
                ContactName = model.ContactName,
                Email = model.Email,
                Phone = model.Phone,
                Province = model.Province,
                Address = model.Address,
                IsLocked = false
            };

            return await PartnerDataService.UpdateCustomerAsync(customer)
                ? (true, string.Empty)
                : (false, "Không thể cập nhật thông tin cá nhân.");
        }

        public static async Task<(bool Success, string ErrorMessage)> ChangePasswordAsync(int customerId, string currentPassword, string newPassword)
        {
            var result = await PartnerDataService.ChangeCustomerPasswordAsync(customerId, currentPassword, newPassword);
            return result.Success
                ? result
                : (false, "Mật khẩu cũ không đúng.");
        }

        private static string NormalizeText(string value)
        {
            return (value ?? string.Empty).Trim();
        }

        private static string? NormalizeOptionalText(string? value)
        {
            var normalized = value?.Trim();
            return string.IsNullOrWhiteSpace(normalized) ? null : normalized;
        }
    }
}
