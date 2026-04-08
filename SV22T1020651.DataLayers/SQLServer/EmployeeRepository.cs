using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020651.DataLayers.Interfaces;
using SV22T1020651.Models.Common;
using SV22T1020651.Models.HR;
using System.Data;

namespace SV22T1020651.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp thực hiện các thao tác truy xuất dữ liệu bảng Employees trong SQL Server
    /// thông qua thư viện Dapper.
    /// Cài đặt interface IEmployeeRepository.
    /// </summary>
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly string _connectionString;

        /// <summary>
        /// Khởi tạo repository với chuỗi kết nối CSDL
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối SQL Server</param>
        public EmployeeRepository(string connectionString)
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
        /// Truy vấn danh sách nhân viên có phân trang và tìm kiếm
        /// </summary>
        /// <param name="input">Thông tin tìm kiếm và phân trang</param>
        /// <returns>Kết quả dạng PagedResult</returns>
        public async Task<PagedResult<Employee>> ListAsync(PaginationSearchInput input)
        {
            using var connection = GetConnection();

            var result = new PagedResult<Employee>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            string search = $"%{input.SearchValue}%";

            string countSql = @"
                SELECT COUNT(*)
                FROM Employees
                WHERE FullName LIKE @SearchValue
                   OR Phone LIKE @SearchValue
                   OR Email LIKE @SearchValue";

            result.RowCount = await connection.ExecuteScalarAsync<int>(countSql,
                new { SearchValue = search });

            if (input.PageSize == 0)
            {
                string sql = @"
                    SELECT EmployeeID, FullName, BirthDate, Address, Phone, Email, Photo, IsWorking, RoleNames
                    FROM Employees
                    WHERE FullName LIKE @SearchValue
                       OR Phone LIKE @SearchValue
                       OR Email LIKE @SearchValue
                    ORDER BY FullName";

                var data = await connection.QueryAsync<Employee>(sql,
                    new { SearchValue = search });

                result.DataItems = data.ToList();
            }
            else
            {
                string sql = @"
                    SELECT EmployeeID, FullName, BirthDate, Address, Phone, Email, Photo, IsWorking, RoleNames
                    FROM Employees
                    WHERE FullName LIKE @SearchValue
                       OR Phone LIKE @SearchValue
                       OR Email LIKE @SearchValue
                    ORDER BY FullName
                    OFFSET @Offset ROWS
                    FETCH NEXT @PageSize ROWS ONLY";

                var data = await connection.QueryAsync<Employee>(sql,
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
        /// Lấy thông tin nhân viên theo mã EmployeeID
        /// </summary>
        /// <param name="id">Mã nhân viên</param>
        /// <returns>Đối tượng Employee hoặc null</returns>
        public async Task<Employee?> GetAsync(int id)
        {
            using var connection = GetConnection();

            string sql = @"
                SELECT EmployeeID, FullName, BirthDate, Address, Phone, Email, Photo, IsWorking, RoleNames
                FROM Employees
                WHERE EmployeeID = @EmployeeID";

            return await connection.QueryFirstOrDefaultAsync<Employee>(sql,
                new { EmployeeID = id });
        }

        /// <summary>
        /// Thêm mới nhân viên
        /// </summary>
        /// <param name="data">Thông tin nhân viên</param>
        /// <returns>Mã EmployeeID vừa tạo</returns>
        public async Task<int> AddAsync(Employee data)
        {
            using var connection = GetConnection();

            string sql = @"
                INSERT INTO Employees(FullName, BirthDate, Address, Phone, Email, Photo, IsWorking)
                VALUES(@FullName, @BirthDate, @Address, @Phone, @Email, @Photo, @IsWorking);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Cập nhật thông tin nhân viên
        /// </summary>
        /// <param name="data">Thông tin cần cập nhật</param>
        /// <returns>True nếu cập nhật thành công</returns>
        public async Task<bool> UpdateAsync(Employee data)
        {
            using var connection = GetConnection();

            string sql = @"
                UPDATE Employees
                SET FullName = @FullName,
                    BirthDate = @BirthDate,
                    Address = @Address,
                    Phone = @Phone,
                    Email = @Email,
                    Photo = @Photo,
                    IsWorking = @IsWorking
                WHERE EmployeeID = @EmployeeID";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        /// <summary>
        /// Xóa nhân viên theo EmployeeID
        /// </summary>
        /// <param name="id">Mã nhân viên</param>
        /// <returns>True nếu xóa thành công</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = GetConnection();

            string sql = @"DELETE FROM Employees WHERE EmployeeID = @EmployeeID";

            int rows = await connection.ExecuteAsync(sql,
                new { EmployeeID = id });

            return rows > 0;
        }

        /// <summary>
        /// Kiểm tra nhân viên có đang được sử dụng trong bảng Orders hay không
        /// </summary>
        /// <param name="id">Mã nhân viên</param>
        /// <returns>True nếu có dữ liệu liên quan</returns>
        public async Task<bool> IsUsedAsync(int id)
        {
            using var connection = GetConnection();

            string sql = @"SELECT COUNT(*) FROM Orders WHERE EmployeeID = @EmployeeID";

            int count = await connection.ExecuteScalarAsync<int>(sql,
                new { EmployeeID = id });

            return count > 0;
        }

        /// <summary>
        /// Kiểm tra email của nhân viên có hợp lệ (không trùng) hay không
        /// </summary>
        /// <param name="email">Email cần kiểm tra</param>
        /// <param name="id">
        /// Nếu id = 0: kiểm tra khi thêm mới
        /// Nếu id <> 0: kiểm tra khi cập nhật (không tính chính nhân viên đó)
        /// </param>
        /// <returns>True nếu email hợp lệ</returns>
        public async Task<bool> ValidateEmailAsync(string email, int id = 0)
        {
            using var connection = GetConnection();

            string sql;

            if (id == 0)
            {
                sql = @"SELECT COUNT(*) FROM Employees WHERE Email = @Email";
                int count = await connection.ExecuteScalarAsync<int>(sql, new { Email = email });
                return count == 0;
            }
            else
            {
                sql = @"SELECT COUNT(*) FROM Employees WHERE Email = @Email AND EmployeeID <> @EmployeeID";
                int count = await connection.ExecuteScalarAsync<int>(sql,
                    new { Email = email, EmployeeID = id });
                return count == 0;
            }
        }

        public async Task<bool> ChangePasswordAsync(int id, string password)
        {
            using var connection = GetConnection();

            const string sql = @"
                UPDATE Employees
                SET Password = @Password
                WHERE EmployeeID = @EmployeeID";

            return await connection.ExecuteAsync(sql, new { EmployeeID = id, Password = password }) > 0;
        }

        public async Task<bool> ChangeRolesAsync(int id, string roleNames)
        {
            using var connection = GetConnection();

            const string sql = @"
                UPDATE Employees
                SET RoleNames = @RoleNames
                WHERE EmployeeID = @EmployeeID";

            return await connection.ExecuteAsync(sql, new { EmployeeID = id, RoleNames = roleNames }) > 0;
        }

    }
}
