using Dapper;
using SV22T1020651.DataLayers.Interfaces;
using SV22T1020651.Models.Security;

namespace SV22T1020651.DataLayers.SQLServer
{
    public class EmployeeAccountRepository : BaseRepository, IUserAccountRepository
    {
        public EmployeeAccountRepository(string connectionString) : base(connectionString)
        {
        }

        public async Task<UserAccount?> AuthenticateAsync(string userName, string password)
        {
            using var connection = GetConnection();

            string sql = @"SELECT EmployeeID AS UserId,
                                  Email AS UserName,
                                  FullName AS DisplayName,
                                  Email,
                                  ISNULL(Photo, 'nophoto.png') AS Photo,
                                  ISNULL(RoleNames, '') AS RoleNames
                           FROM Employees
                           WHERE Email = @userName
                             AND Password = @password
                             AND IsWorking = 1";

            return await connection.QueryFirstOrDefaultAsync<UserAccount>(sql, new { userName, password });
        }

        public async Task<bool> ExistsAsync(string userName)
        {
            using var connection = GetConnection();

            string sql = @"SELECT COUNT(*)
                           FROM Employees
                           WHERE Email = @userName
                             AND IsWorking = 1";

            return await connection.ExecuteScalarAsync<int>(sql, new { userName }) > 0;
        }

        public async Task<bool> ChangePasswordAsync(string userName, string password)
        {
            using var connection = GetConnection();

            string sql = @"UPDATE Employees
                           SET Password = @password
                           WHERE Email = @userName";

            return await connection.ExecuteAsync(sql, new { userName, password }) > 0;
        }
    }
}
