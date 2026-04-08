namespace SV22T1020651.Models.Common
{
        /// <summary>
        /// Kết quả tìm kiếm có phân trang
        /// </summary>
        /// <typeparam name="T"></typeparam>
        public class PaginationSearchResult<T>
        {
            /// <summary>
            /// Trang hiện tại
            /// </summary>
            public int Page { get; set; }

            /// <summary>
            /// Số dòng trên mỗi trang
            /// </summary>
            public int PageSize { get; set; }

            /// <summary>
            /// Tổng số dòng dữ liệu
            /// </summary>
            public int RowCount { get; set; }

            /// <summary>
            /// Giá trị tìm kiếm
            /// </summary>
            public string SearchValue { get; set; } = "";

            /// <summary>
            /// Dữ liệu của trang
            /// </summary>
            public List<T> Data { get; set; } = new List<T>();
        }
    /// <summary>
    /// Lớp dùng để biểu diễn thông tin đầu vào của một truy vấn/tìm kiếm 
    /// dữ liệu đơn giản dưới dạng phân trang
    /// </summary>
    public class PaginationSearchInput
    {
        private const int MaxPageSize = 100; //Giới hạn tối đa 100 dòng mỗi trang
        private int _page = 1;
        private int _pageSize = 20;
        private string _searchValue = "";
        
        /// <summary>
        /// Trang cần được hiển thị (bắt đầu từ 1)
        /// </summary>
        public int Page 
        { 
            get => _page;
            set => _page = value < 1 ? 1 : value;
        }
        /// <summary>
        /// Số dòng được hiển thị trên mỗi trang
        /// (0 có nghĩa là hiển thị tất cả các dòng trên một trang, tức là không phân trang)
        /// </summary>
        public int PageSize 
        { 
            get => _pageSize; 
            set
            {
                if (value < 0)
                    _pageSize = 0;
                else if (value > MaxPageSize)
                    _pageSize = MaxPageSize;
                else
                    _pageSize = value;
            }
        }
        /// <summary>
        /// Giá trị tìm kiếm (nếu có) được sử dụng để lọc dữ liệu 
        /// (Nếu không có giá trị tìm kiếm, thì để rỗng)
        /// </summary>
        public string SearchValue
        { 
            get => _searchValue; 
            set => _searchValue = value?.Trim() ?? ""; 
        }        
        /// <summary>
        /// Số dòng cần bỏ qua (tính từ dòng đầu tiên của tập dữ liệu) 
        /// để lấy dữ liệu cho trang hiện tại
        /// </summary>
        public int Offset => PageSize > 0 ? (Page - 1) * PageSize : 0;
    }
}
