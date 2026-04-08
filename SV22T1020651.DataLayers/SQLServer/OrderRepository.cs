using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020651.DataLayers.Interfaces;
using SV22T1020651.Models.Common;
using SV22T1020651.Models.Sales;

namespace SV22T1020651.DataLayers.SQLServer
{
    public class OrderRepository : BaseRepository, IOrderRepository
    {
        public OrderRepository(string connectionString) : base(connectionString) { }

        public async Task EnsureStorageAsync()
        {
            using var connection = GetConnection();

            const string sql = """
                IF COL_LENGTH('Orders', 'DeliveryName') IS NULL
                BEGIN
                    ALTER TABLE Orders ADD DeliveryName NVARCHAR(100) NULL;
                END;

                IF COL_LENGTH('Orders', 'DeliveryPhone') IS NULL
                BEGIN
                    ALTER TABLE Orders ADD DeliveryPhone NVARCHAR(50) NULL;
                END;

                IF COL_LENGTH('Orders', 'ContactEmail') IS NULL
                BEGIN
                    ALTER TABLE Orders ADD ContactEmail NVARCHAR(255) NULL;
                END;

                IF COL_LENGTH('Orders', 'DeliveryNote') IS NULL
                BEGIN
                    ALTER TABLE Orders ADD DeliveryNote NVARCHAR(500) NULL;
                END;

                IF COL_LENGTH('Orders', 'PaymentMethod') IS NULL
                BEGIN
                    ALTER TABLE Orders ADD PaymentMethod NVARCHAR(50) NULL;
                END;

                IF COL_LENGTH('Orders', 'IsPaid') IS NULL
                BEGIN
                    ALTER TABLE Orders ADD IsPaid BIT NOT NULL CONSTRAINT DF_Orders_IsPaid DEFAULT(0) WITH VALUES;
                END;

                IF COL_LENGTH('Orders', 'PaidTime') IS NULL
                BEGIN
                    ALTER TABLE Orders ADD PaidTime DATETIME NULL;
                END;
                """;

            await connection.ExecuteAsync(sql);
        }

        public async Task<int> AddAsync(Order data)
        {
            using var connection = GetConnection();

            string sql = @"INSERT INTO Orders(CustomerID,EmployeeID,OrderTime,DeliveryName,DeliveryPhone,ContactEmail,DeliveryProvince,DeliveryAddress,DeliveryNote,PaymentMethod,IsPaid,PaidTime,Status)
                           VALUES(@CustomerID,@EmployeeID,@OrderTime,@DeliveryName,@DeliveryPhone,@ContactEmail,@DeliveryProvince,@DeliveryAddress,@DeliveryNote,@PaymentMethod,@IsPaid,@PaidTime,@Status);
                           SELECT SCOPE_IDENTITY();";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<int> AddAsync(Order data, List<OrderDetail> details)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            const string insertOrderSql = @"INSERT INTO Orders(CustomerID,EmployeeID,OrderTime,DeliveryName,DeliveryPhone,ContactEmail,DeliveryProvince,DeliveryAddress,DeliveryNote,PaymentMethod,IsPaid,PaidTime,Status)
                                            VALUES(@CustomerID,@EmployeeID,@OrderTime,@DeliveryName,@DeliveryPhone,@ContactEmail,@DeliveryProvince,@DeliveryAddress,@DeliveryNote,@PaymentMethod,@IsPaid,@PaidTime,@Status);
                                            SELECT CAST(SCOPE_IDENTITY() AS INT);";
            const string insertOrderDetailSql = @"INSERT INTO OrderDetails(OrderID,ProductID,Quantity,SalePrice)
                                                  VALUES(@OrderID,@ProductID,@Quantity,@SalePrice)";

            try
            {
                int orderID = await connection.ExecuteScalarAsync<int>(insertOrderSql, data, transaction);
                if (orderID <= 0)
                {
                    await transaction.RollbackAsync();
                    return 0;
                }

                foreach (var item in details)
                {
                    item.OrderID = orderID;
                    int affectedRows = await connection.ExecuteAsync(insertOrderDetailSql, item, transaction);
                    if (affectedRows <= 0)
                    {
                        await transaction.RollbackAsync();
                        return 0;
                    }
                }

                await transaction.CommitAsync();
                return orderID;
            }
            catch
            {
                await transaction.RollbackAsync();
                return 0;
            }
        }

        public async Task<bool> DeleteAsync(int orderID)
        {
            using var connection = GetConnection();

            await connection.ExecuteAsync("DELETE FROM OrderDetails WHERE OrderID=@orderID", new { orderID });
            return await connection.ExecuteAsync("DELETE FROM Orders WHERE OrderID=@orderID", new { orderID }) > 0;
        }

        public async Task<OrderViewInfo?> GetAsync(int orderID)
        {
            using var connection = GetConnection();

            string sql = @"SELECT o.*,
                                  c.CustomerName,
                                  c.ContactName AS CustomerContactName,
                                  c.Email AS CustomerEmail,
                                  c.Phone AS CustomerPhone,
                                  c.Address AS CustomerAddress,
                                  e.FullName AS EmployeeName,
                                  s.ShipperName,
                                  s.Phone AS ShipperPhone,
                                  ISNULL((SELECT SUM(od.Quantity * od.SalePrice) FROM OrderDetails od WHERE od.OrderID = o.OrderID), 0) AS TotalAmount,
                                  ISNULL((SELECT SUM(od.Quantity) FROM OrderDetails od WHERE od.OrderID = o.OrderID), 0) AS TotalItems
                           FROM Orders o
                                LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                                LEFT JOIN Employees e ON o.EmployeeID = e.EmployeeID
                                LEFT JOIN Shippers s ON o.ShipperID = s.ShipperID
                           WHERE o.OrderID=@orderID";

            return await connection.QueryFirstOrDefaultAsync<OrderViewInfo>(sql, new { orderID });
        }

        public async Task<PagedResult<OrderViewInfo>> ListByCustomerAsync(int customerID, int page, int pageSize, OrderStatusEnum? status)
        {
            using var connection = GetConnection();

            const string filter = @"
                FROM Orders o
                INNER JOIN Customers c ON c.CustomerID = o.CustomerID
                LEFT JOIN Shippers s ON s.ShipperID = o.ShipperID
                WHERE o.CustomerID = @CustomerID
                  AND (@Status IS NULL OR o.Status = @Status)";

            string sqlCount = $"SELECT COUNT(*) {filter}";
            string sqlData = $@"
                SELECT o.*,
                       c.CustomerName,
                       c.ContactName AS CustomerContactName,
                       c.Email AS CustomerEmail,
                       c.Phone AS CustomerPhone,
                       c.Address AS CustomerAddress,
                       s.ShipperName,
                       s.Phone AS ShipperPhone,
                       ISNULL((SELECT SUM(od.Quantity * od.SalePrice) FROM OrderDetails od WHERE od.OrderID = o.OrderID), 0) AS TotalAmount,
                       ISNULL((SELECT SUM(od.Quantity) FROM OrderDetails od WHERE od.OrderID = o.OrderID), 0) AS TotalItems
                {filter}
                ORDER BY o.OrderTime DESC
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

            var parameters = new
            {
                CustomerID = customerID,
                Status = status,
                Offset = (page - 1) * pageSize,
                PageSize = pageSize
            };

            var rowCount = await connection.ExecuteScalarAsync<int>(sqlCount, parameters);
            var items = (await connection.QueryAsync<OrderViewInfo>(sqlData, parameters)).ToList();

            return new PagedResult<OrderViewInfo>
            {
                Page = page,
                PageSize = pageSize,
                RowCount = rowCount,
                DataItems = items
            };
        }

        public async Task<OrderViewInfo?> GetByCustomerAsync(int customerID, int orderID)
        {
            using var connection = GetConnection();

            const string sql = @"
                SELECT o.*,
                       c.CustomerName,
                       c.ContactName AS CustomerContactName,
                       c.Email AS CustomerEmail,
                       c.Phone AS CustomerPhone,
                       c.Address AS CustomerAddress,
                       s.ShipperName,
                       s.Phone AS ShipperPhone,
                       ISNULL((SELECT SUM(od.Quantity * od.SalePrice) FROM OrderDetails od WHERE od.OrderID = o.OrderID), 0) AS TotalAmount,
                       ISNULL((SELECT SUM(od.Quantity) FROM OrderDetails od WHERE od.OrderID = o.OrderID), 0) AS TotalItems
                FROM Orders o
                INNER JOIN Customers c ON c.CustomerID = o.CustomerID
                LEFT JOIN Shippers s ON s.ShipperID = o.ShipperID
                WHERE o.OrderID = @OrderID
                  AND o.CustomerID = @CustomerID";

            return await connection.QueryFirstOrDefaultAsync<OrderViewInfo>(sql, new
            {
                OrderID = orderID,
                CustomerID = customerID
            });
        }

        public async Task<bool> IsOwnedByCustomerAsync(int customerID, int orderID)
        {
            using var connection = GetConnection();

            const string sql = @"
                SELECT COUNT(*)
                FROM Orders
                WHERE OrderID = @OrderID
                  AND CustomerID = @CustomerID";

            var count = await connection.ExecuteScalarAsync<int>(sql, new
            {
                OrderID = orderID,
                CustomerID = customerID
            });

            return count > 0;
        }

        public async Task<bool> UpdateAsync(Order data)
        {
            using var connection = GetConnection();

            string sql = @"UPDATE Orders
                           SET CustomerID=@CustomerID,
                               EmployeeID=@EmployeeID,
                               DeliveryProvince=@DeliveryProvince,
                               DeliveryAddress=@DeliveryAddress,
                               IsPaid=@IsPaid,
                               PaidTime=@PaidTime,
                               AcceptTime=@AcceptTime,
                               ShipperID=@ShipperID,
                               ShippedTime=@ShippedTime,
                               FinishedTime=@FinishedTime,
                               Status=@Status
                           WHERE OrderID=@OrderID";

            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<PagedResult<OrderViewInfo>> ListAsync(OrderSearchInput input)
        {
            using var connection = GetConnection();

            string sqlWhere = @" WHERE (@status IS NULL OR o.Status = @status)
                                 AND (@dateFrom IS NULL OR CAST(o.OrderTime AS DATE) >= @dateFrom)
                                 AND (@dateTo IS NULL OR CAST(o.OrderTime AS DATE) <= @dateTo)
                                 AND (@searchValue = N'' 
                                      OR c.CustomerName LIKE @searchPattern
                                      OR c.ContactName LIKE @searchPattern
                                      OR c.Phone LIKE @searchPattern)";

            string sqlCount = $@"SELECT COUNT(*)
                                 FROM Orders o
                                      LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                                 {sqlWhere}";

            string sqlData = $@"SELECT o.*,
                                       c.CustomerName,
                                       c.ContactName AS CustomerContactName,
                                       c.Email AS CustomerEmail,
                                       c.Phone AS CustomerPhone,
                                       c.Address AS CustomerAddress,
                                       e.FullName AS EmployeeName,
                                       s.ShipperName,
                                       s.Phone AS ShipperPhone,
                                       ISNULL(od.TotalAmount, 0) AS TotalAmount
                                FROM Orders o
                                     LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                                     LEFT JOIN Employees e ON o.EmployeeID = e.EmployeeID
                                     LEFT JOIN Shippers s ON o.ShipperID = s.ShipperID
                                     LEFT JOIN (
                                         SELECT OrderID, SUM(Quantity * SalePrice) AS TotalAmount
                                         FROM OrderDetails
                                         GROUP BY OrderID
                                     ) od ON o.OrderID = od.OrderID
                                {sqlWhere}
                                ORDER BY o.OrderTime DESC
                               OFFSET @offset ROWS
                               FETCH NEXT @pagesize ROWS ONLY";

            var parameters = new
            {
                status = input.Status,
                dateFrom = input.DateFrom?.Date,
                dateTo = input.DateTo?.Date,
                searchValue = input.SearchValue ?? "",
                searchPattern = $"%{input.SearchValue ?? ""}%",
                offset = (input.Page - 1) * input.PageSize,
                pagesize = input.PageSize
            };

            int count = await connection.ExecuteScalarAsync<int>(sqlCount, parameters);

            var data = await connection.QueryAsync<OrderViewInfo>(sqlData, parameters);

            return new PagedResult<OrderViewInfo>()
            {
                Page = input.Page,
                PageSize = input.PageSize,
                RowCount = count,
                DataItems = data.ToList()
            };
        }

        public async Task<List<OrderDetailViewInfo>> ListDetailsAsync(int orderID)
        {
            using var connection = GetConnection();

            string sql = @"SELECT od.*,
                                  p.ProductName,
                                  p.Unit,
                                  p.Photo
                           FROM OrderDetails od
                                INNER JOIN Products p ON od.ProductID = p.ProductID
                           WHERE od.OrderID=@orderID";
            var data = await connection.QueryAsync<OrderDetailViewInfo>(sql, new { orderID });

            return data.ToList();
        }

        public async Task<OrderDetailViewInfo?> GetDetailAsync(int orderID, int productID)
        {
            using var connection = GetConnection();

            string sql = @"SELECT od.*,
                                  p.ProductName,
                                  p.Unit,
                                  p.Photo
                           FROM OrderDetails od
                                INNER JOIN Products p ON od.ProductID = p.ProductID
                           WHERE od.OrderID=@orderID AND od.ProductID=@productID";

            return await connection.QueryFirstOrDefaultAsync<OrderDetailViewInfo>(sql,
                new { orderID, productID });
        }

        public async Task<bool> AddDetailAsync(OrderDetail data)
        {
            using var connection = GetConnection();

            string sql = @"INSERT INTO OrderDetails(OrderID,ProductID,Quantity,SalePrice)
                           VALUES(@OrderID,@ProductID,@Quantity,@SalePrice)";

            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> UpdateDetailAsync(OrderDetail data)
        {
            using var connection = GetConnection();

            string sql = @"UPDATE OrderDetails
                           SET Quantity=@Quantity,
                               SalePrice=@SalePrice
                           WHERE OrderID=@OrderID AND ProductID=@ProductID";

            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeleteDetailAsync(int orderID, int productID)
        {
            using var connection = GetConnection();

            string sql = @"DELETE FROM OrderDetails
                           WHERE OrderID=@orderID AND ProductID=@productID";

            return await connection.ExecuteAsync(sql,
                new { orderID, productID }) > 0;
        }

        public async Task<decimal> GetRevenueByDateAsync(DateTime date)
        {
            using var connection = GetConnection();

            string sql = @"SELECT ISNULL(SUM(od.Quantity * od.SalePrice), 0)
                           FROM Orders o
                                INNER JOIN OrderDetails od ON o.OrderID = od.OrderID
                           WHERE CAST(o.OrderTime AS DATE) = @date";

            return await connection.ExecuteScalarAsync<decimal>(sql, new { date = date.Date });
        }

        public async Task<int> GetOrderCountByDateAsync(DateTime date)
        {
            using var connection = GetConnection();

            const string sql = @"SELECT COUNT(*)
                                 FROM Orders
                                 WHERE CAST(OrderTime AS DATE) = @date";

            return await connection.ExecuteScalarAsync<int>(sql, new { date = date.Date });
        }

        public async Task<List<TopSellingProductInfo>> GetTopSellingProductsAsync(int topN)
        {
            using var connection = GetConnection();

            string sql = @"SELECT TOP (@topN)
                                  p.ProductName,
                                  SUM(od.Quantity) AS SoldQuantity
                           FROM OrderDetails od
                                INNER JOIN Products p ON od.ProductID = p.ProductID
                           GROUP BY p.ProductName
                           ORDER BY SoldQuantity DESC, p.ProductName";

            var data = await connection.QueryAsync<TopSellingProductInfo>(sql, new { topN });
            return data.ToList();
        }

        public async Task<List<OrderDashboardItem>> GetRecentOrdersAsync(int topN)
        {
            using var connection = GetConnection();

            string sql = @"SELECT TOP (@topN)
                                  o.OrderID,
                                  ISNULL(c.CustomerName, N'Khách đã xóa') AS CustomerName,
                                  o.OrderTime,
                                  ISNULL(SUM(od.Quantity * od.SalePrice), 0) AS TotalAmount,
                                  o.Status
                           FROM Orders o
                                LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                                LEFT JOIN OrderDetails od ON o.OrderID = od.OrderID
                           GROUP BY o.OrderID, c.CustomerName, o.OrderTime, o.Status
                           ORDER BY o.OrderTime DESC, o.OrderID DESC";

            var data = await connection.QueryAsync<OrderDashboardItem>(sql, new { topN });
            return data.ToList();
        }

        public async Task<List<MonthlyRevenueItem>> GetMonthlyRevenueAsync(int year)
        {
            using var connection = GetConnection();

            string sql = @"SELECT MONTH(o.OrderTime) AS [Month],
                                  ISNULL(SUM(od.Quantity * od.SalePrice), 0) AS Revenue
                           FROM Orders o
                                INNER JOIN OrderDetails od ON o.OrderID = od.OrderID
                           WHERE YEAR(o.OrderTime) = @year
                           GROUP BY MONTH(o.OrderTime)
                           ORDER BY [Month]";

            var data = await connection.QueryAsync<MonthlyRevenueItem>(sql, new { year });
            return data.ToList();
        }

        public Task<PagedResult<Order>> ListAsync(PaginationSearchInput input)
        {
            return Task.FromResult(new PagedResult<Order>()
            {
                Page = input.Page,
                PageSize = input.PageSize,
                RowCount = 0,
                DataItems = new List<Order>()
            });
        }
    }
}
