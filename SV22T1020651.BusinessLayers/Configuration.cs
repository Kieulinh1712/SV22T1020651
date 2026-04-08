using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SV22T1020651.BusinessLayers
{
    /// <summary>
    /// Lớp lưu giữ các thông tin cấu hình sử dụng trong Business Layer
    /// </summary>
    public class Configuration
    {
        private static string _connectionString = "";

        /// <summary>
        /// Hàm có chức năng khởi tạo cấu hình cho Business Layer
        /// (Hàm này phải được gọi trước khi chạy ứng dụng)
        /// </summary>
        public static void Initialize(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Lấy chuỗi tham số kết nối đến CSDL
        /// </summary>
        public static string ConnectionString => _connectionString;
    }
}