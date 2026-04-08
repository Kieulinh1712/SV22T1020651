using SV22T1020651.BusinessLayers;
using SV22T1020651.DataLayers.Interfaces;
using SV22T1020651.Models.Common;
using SV22T1020651.Models.HR;
using System.Security.Cryptography;
using System.Text;

namespace SV22T1020651.BusinessLayers
{
    /// <summary>
    /// Cung cấp các chức năng xử lý dữ liệu liên quan đến nhân sự của hệ thống
    /// </summary>
    public static class HRDataService
    {
        private static IEmployeeRepository employeeDB => RepositoryConfiguration.GetEmployees();

        #region Employee

        public static async Task<PagedResult<Employee>> ListEmployeesAsync(PaginationSearchInput input)
        {
            return await employeeDB.ListAsync(input);
        }

        public static async Task<Employee?> GetEmployeeAsync(int employeeID)
        {
            return await employeeDB.GetAsync(employeeID);
        }

        public static async Task<int> AddEmployeeAsync(Employee data)
        {
            return await employeeDB.AddAsync(data);
        }

        public static async Task<bool> UpdateEmployeeAsync(Employee data)
        {
            return await employeeDB.UpdateAsync(data);
        }

        public static async Task<bool> DeleteEmployeeAsync(int employeeID)
        {
            if (await employeeDB.IsUsedAsync(employeeID))
                return false;

            return await employeeDB.DeleteAsync(employeeID);
        }

        public static async Task<bool> IsUsedEmployeeAsync(int employeeID)
        {
            return await employeeDB.IsUsedAsync(employeeID);
        }

        public static async Task<bool> ValidateEmployeeEmailAsync(string email, int employeeID = 0)
        {
            return await employeeDB.ValidateEmailAsync(email, employeeID);
        }

        public static async Task ChangePasswordAsync(int id, string newPassword)
        {
            await employeeDB.ChangePasswordAsync(id, HashPassword(newPassword));
        }

        public static async Task ChangeRolesAsync(int id, string roleNames)
        {
            await employeeDB.ChangeRolesAsync(id, roleNames);
        }

        #endregion

        private static string HashPassword(string password)
        {
            var bytes = Encoding.UTF8.GetBytes(password ?? string.Empty);
            var hash = MD5.HashData(bytes);
            return Convert.ToHexString(hash).ToLowerInvariant();
        }
    }
}
