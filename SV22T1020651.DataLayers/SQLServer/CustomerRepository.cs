using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020651.DataLayers.Interfaces;
using SV22T1020651.Models.Common;
using SV22T1020651.Models.Partner;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace SV22T1020651.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp thực hiện các thao tác truy xuất dữ liệu bảng Customers trong SQL Server
    /// thông qua thư viện Dapper.
    /// Cài đặt interface ICustomerRepository.
    /// </summary>
    public class CustomerRepository : ICustomerRepository
    {
        private readonly string _connectionString;

        /// <summary>
        /// Khởi tạo repository với chuỗi kết nối CSDL
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối SQL Server</param>
        public CustomerRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Tạo kết nối đến SQL Server
        /// </summary>
        private IDbConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        /// <summary>
        /// Truy vấn danh sách khách hàng có phân trang và tìm kiếm
        /// </summary>
        /// <param name="input">Thông tin tìm kiếm và phân trang</param>
        /// <returns>Kết quả dạng PagedResult</returns>
        public async Task<PagedResult<Customer>> ListAsync(PaginationSearchInput input)
        {
            using var connection = GetConnection();

            var result = new PagedResult<Customer>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            string search = $"%{input.SearchValue}%";

            string countSql = @"
                SELECT COUNT(*)
                FROM Customers
                WHERE CustomerName LIKE @SearchValue
                   OR ContactName LIKE @SearchValue
                   OR Phone LIKE @SearchValue
                   OR Email LIKE @SearchValue";

            result.RowCount = await connection.ExecuteScalarAsync<int>(countSql,
                new { SearchValue = search });

            if (input.PageSize == 0)
            {
                string sql = @"
                    SELECT CustomerID, CustomerName, ContactName, Province, Address, Phone, Email, IsLocked
                    FROM Customers
                    WHERE CustomerName LIKE @SearchValue
                       OR ContactName LIKE @SearchValue
                       OR Phone LIKE @SearchValue
                       OR Email LIKE @SearchValue
                    ORDER BY CustomerName";

                var data = await connection.QueryAsync<Customer>(sql,
                    new { SearchValue = search });

                result.DataItems = data.ToList();
            }
            else
            {
                string sql = @"
                    SELECT CustomerID, CustomerName, ContactName, Province, Address, Phone, Email, IsLocked
                    FROM Customers
                    WHERE CustomerName LIKE @SearchValue
                       OR ContactName LIKE @SearchValue
                       OR Phone LIKE @SearchValue
                       OR Email LIKE @SearchValue
                    ORDER BY CustomerName
                    OFFSET @Offset ROWS
                    FETCH NEXT @PageSize ROWS ONLY";

                var data = await connection.QueryAsync<Customer>(sql,
                    new
                    {
                        SearchValue = search,
                        Offset = input.Offset,
                        PageSize = input.PageSize
                    });

                result.DataItems = data.ToList();
            }

            return result;
        }

        /// <summary>
        /// Lấy thông tin khách hàng theo mã CustomerID
        /// </summary>
        /// <param name="id">Mã khách hàng</param>
        /// <returns>Đối tượng Customer hoặc null</returns>
        public async Task<Customer?> GetAsync(int id)
        {
            using var connection = GetConnection();

            string sql = @"
                SELECT CustomerID, CustomerName, ContactName, Province, Address, Phone, Email, IsLocked
                FROM Customers
                WHERE CustomerID = @CustomerID";

            return await connection.QueryFirstOrDefaultAsync<Customer>(sql,
                new { CustomerID = id });
        }

        /// <summary>
        /// Thêm mới khách hàng
        /// </summary>
        /// <param name="data">Thông tin khách hàng</param>
        /// <returns>Mã CustomerID vừa tạo</returns>
        public async Task<int> AddAsync(Customer data)
        {
            using var connection = GetConnection();

            string sql = @"
                INSERT INTO Customers(CustomerName, ContactName, Province, Address, Phone, Email, Password, IsLocked)
                VALUES(@CustomerName, @ContactName, @Province, @Address, @Phone, @Email, @Password, @IsLocked);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Cập nhật thông tin khách hàng
        /// </summary>
        /// <param name="data">Thông tin cần cập nhật</param>
        /// <returns>True nếu cập nhật thành công</returns>
        public async Task<bool> UpdateAsync(Customer data)
        {
            using var connection = GetConnection();

            string sql = @"
                UPDATE Customers
                SET CustomerName = @CustomerName,
                    ContactName = @ContactName,
                    Province = @Province,
                    Address = @Address,
                    Phone = @Phone,
                    Email = @Email,
                    IsLocked = @IsLocked
                WHERE CustomerID = @CustomerID";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        /// <summary>
        /// Xóa khách hàng theo CustomerID
        /// </summary>
        /// <param name="id">Mã khách hàng</param>
        /// <returns>True nếu xóa thành công</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = GetConnection();

            string sql = @"DELETE FROM Customers WHERE CustomerID = @CustomerID";

            int rows = await connection.ExecuteAsync(sql,
                new { CustomerID = id });

            return rows > 0;
        }

        /// <summary>
        /// Kiểm tra khách hàng có đang được sử dụng trong bảng Orders hay không
        /// </summary>
        /// <param name="id">Mã khách hàng</param>
        /// <returns>True nếu có dữ liệu liên quan</returns>
        public async Task<bool> IsUsedAsync(int id)
        {
            using var connection = GetConnection();

            string sql = @"SELECT COUNT(*) FROM Orders WHERE CustomerID = @CustomerID";

            int count = await connection.ExecuteScalarAsync<int>(sql,
                new { CustomerID = id });

            return count > 0;
        }

        /// <summary>
        /// Kiểm tra email có hợp lệ (không bị trùng) hay không
        /// </summary>
        /// <param name="email">Email cần kiểm tra</param>
        /// <param name="id">
        /// Nếu id = 0: kiểm tra email khi thêm mới
        /// Nếu id <> 0: kiểm tra email khi cập nhật (loại trừ chính bản ghi đó)
        /// </param>
        /// <returns>True nếu email hợp lệ (không trùng)</returns>
        public async Task<bool> ValidateEmailAsync(string email, int id = 0)
        {
            using var connection = GetConnection();

            string sql;

            if (id == 0)
            {
                sql = @"SELECT COUNT(*) FROM Customers WHERE Email = @Email";
                int count = await connection.ExecuteScalarAsync<int>(sql, new { Email = email });
                return count == 0;
            }
            else
            {
                sql = @"SELECT COUNT(*) FROM Customers WHERE Email = @Email AND CustomerID <> @CustomerID";
                int count = await connection.ExecuteScalarAsync<int>(sql, new { Email = email, CustomerID = id });
                return count == 0;
            }
        }

        public async Task<Customer?> AuthenticateAsync(string email, string password)
        {
            using var connection = GetConnection();

            const string sql = @"
                SELECT CustomerID, CustomerName, ContactName, Province, Address, Phone, Email, Password, IsLocked
                FROM Customers
                WHERE Email = @Email
                  AND Password = @Password
                  AND IsLocked = 0";

            return await connection.QueryFirstOrDefaultAsync<Customer>(sql, new
            {
                Email = email,
                Password = HashPassword(password)
            });
        }

        public async Task<Customer?> RegisterAsync(Customer data)
        {
            using var connection = GetConnection();

            const string sql = @"
                INSERT INTO Customers(CustomerName, ContactName, Province, Address, Phone, Email, Password, IsLocked)
                VALUES(@CustomerName, @ContactName, @Province, @Address, @Phone, @Email, @Password, 0);

                DECLARE @CustomerID INT = CAST(SCOPE_IDENTITY() AS INT);

                SELECT CustomerID, CustomerName, ContactName, Province, Address, Phone, Email, Password, IsLocked
                FROM Customers
                WHERE CustomerID = @CustomerID;";

            return await connection.QueryFirstOrDefaultAsync<Customer>(sql, new
            {
                data.CustomerName,
                data.ContactName,
                data.Province,
                data.Address,
                data.Phone,
                data.Email,
                Password = HashPassword(data.Password)
            });
        }

        public async Task<bool> ChangePasswordAsync(int customerID, string currentPassword, string newPassword)
        {
            using var connection = GetConnection();

            const string sql = @"
                SELECT Password
                FROM Customers
                WHERE CustomerID = @CustomerID";

            var currentHash = await connection.ExecuteScalarAsync<string?>(sql, new { CustomerID = customerID });
            if (string.IsNullOrWhiteSpace(currentHash))
                return false;

            if (!string.Equals(currentHash, HashPassword(currentPassword), StringComparison.OrdinalIgnoreCase))
                return false;

            const string updateSql = @"
                UPDATE Customers
                SET Password = @Password
                WHERE CustomerID = @CustomerID";

            var affectedRows = await connection.ExecuteAsync(updateSql, new
            {
                Password = HashPassword(newPassword),
                CustomerID = customerID
            });

            return affectedRows > 0;
        }

        public async Task<bool> ResetPasswordAsync(int customerID, string newPassword)
        {
            using var connection = GetConnection();

            const string sql = @"
                UPDATE Customers
                SET Password = @Password
                WHERE CustomerID = @CustomerID";

            var affectedRows = await connection.ExecuteAsync(sql, new
            {
                Password = HashPassword(newPassword),
                CustomerID = customerID
            });

            return affectedRows > 0;
        }

        public async Task<int> DetachOrdersAsync(int customerID)
        {
            using var connection = GetConnection();

            const string sql = @"
                UPDATE Orders
                SET CustomerID = NULL
                WHERE CustomerID = @CustomerID";

            return await connection.ExecuteAsync(sql, new { CustomerID = customerID });
        }

        private static string HashPassword(string password)
        {
            var bytes = Encoding.UTF8.GetBytes(password ?? string.Empty);
            var hash = MD5.HashData(bytes);
            return Convert.ToHexString(hash).ToLowerInvariant();
        }
    }
}
