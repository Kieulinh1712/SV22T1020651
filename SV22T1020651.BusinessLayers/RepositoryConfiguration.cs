using SV22T1020651.DataLayers.Interfaces;
using SV22T1020651.Models.Catalog;
using SV22T1020651.Models.DataDictionary;
using SV22T1020651.Models.Partner;

namespace SV22T1020651.BusinessLayers
{
    /// <summary>
    /// Holds repository instances used by the business layer.
    /// The presentation layer configures these once at application startup.
    /// </summary>
    public static class RepositoryConfiguration
    {
        public static IGenericRepository<Category>? Categories { get; private set; }
        public static IProductRepository? Products { get; private set; }
        public static IOrderRepository? Orders { get; private set; }
        public static ISupplierRepository? Suppliers { get; private set; }
        public static ICustomerRepository? Customers { get; private set; }
        public static IGenericRepository<Shipper>? Shippers { get; private set; }
        public static IDataDictionaryRepository<Province>? Provinces { get; private set; }
        public static IEmployeeRepository? Employees { get; private set; }
        public static IUserAccountRepository? EmployeeAccounts { get; private set; }

        public static void Configure(
            IGenericRepository<Category> categories,
            IProductRepository products,
            IOrderRepository orders,
            ISupplierRepository suppliers,
            ICustomerRepository customers,
            IGenericRepository<Shipper> shippers,
            IDataDictionaryRepository<Province> provinces,
            IEmployeeRepository employees,
            IUserAccountRepository employeeAccounts)
        {
            Categories = categories;
            Products = products;
            Orders = orders;
            Suppliers = suppliers;
            Customers = customers;
            Shippers = shippers;
            Provinces = provinces;
            Employees = employees;
            EmployeeAccounts = employeeAccounts;
        }

        public static IGenericRepository<Category> GetCategories()
            => Categories ?? throw new InvalidOperationException("Category repository has not been configured.");

        public static IProductRepository GetProducts()
            => Products ?? throw new InvalidOperationException("Product repository has not been configured.");

        public static IOrderRepository GetOrders()
            => Orders ?? throw new InvalidOperationException("Order repository has not been configured.");

        public static ISupplierRepository GetSuppliers()
            => Suppliers ?? throw new InvalidOperationException("Supplier repository has not been configured.");

        public static ICustomerRepository GetCustomers()
            => Customers ?? throw new InvalidOperationException("Customer repository has not been configured.");

        public static IGenericRepository<Shipper> GetShippers()
            => Shippers ?? throw new InvalidOperationException("Shipper repository has not been configured.");

        public static IDataDictionaryRepository<Province> GetProvinces()
            => Provinces ?? throw new InvalidOperationException("Province repository has not been configured.");

        public static IEmployeeRepository GetEmployees()
            => Employees ?? throw new InvalidOperationException("Employee repository has not been configured.");

        public static IUserAccountRepository GetEmployeeAccounts()
            => EmployeeAccounts ?? throw new InvalidOperationException("Employee account repository has not been configured.");
    }
}
