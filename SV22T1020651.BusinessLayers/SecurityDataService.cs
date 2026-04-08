using SV22T1020651.DataLayers.Interfaces;
using SV22T1020651.Models.Security;

namespace SV22T1020651.BusinessLayers
{
    public static class SecurityDataService
    {
        private static IUserAccountRepository employeeAccountDB => RepositoryConfiguration.GetEmployeeAccounts();

        public static async Task<UserAccount?> AuthenticateEmployeeAsync(string userName, string password)
        {
            return await employeeAccountDB.AuthenticateAsync(userName, password);
        }

        public static async Task<bool> EmployeeExistsAsync(string userName)
        {
            return await employeeAccountDB.ExistsAsync(userName);
        }

        public static async Task<bool> ChangeEmployeePasswordAsync(string userName, string password)
        {
            return await employeeAccountDB.ChangePasswordAsync(userName, password);
        }
    }
}
