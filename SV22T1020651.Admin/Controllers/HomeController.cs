using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020651.Admin.Models;
using SV22T1020651.BusinessLayers;
using SV22T1020651.Models.Catalog;
using SV22T1020651.Models.Common;
using SV22T1020651.Models.Sales;
using System.Diagnostics;

namespace SV22T1020651.Admin.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var customerInput = new PaginationSearchInput() { Page = 1, PageSize = 1, SearchValue = "" };
            var productInput = new ProductSearchInput() { Page = 1, PageSize = 1, SearchValue = "" };

            var customerResult = await PartnerDataService.ListCustomersAsync(customerInput);
            var productResult = await CatalogDataService.ListProductsAsync(productInput);

            var model = new HomeDashboardViewModel()
            {
                RevenueToday = await SalesDataService.GetRevenueByDateAsync(DateTime.Today),
                OrderCount = await SalesDataService.GetOrderCountByDateAsync(DateTime.Today),
                CustomerCount = customerResult.RowCount,
                ProductCount = productResult.RowCount,
                TopProducts = await SalesDataService.GetTopSellingProductsAsync(),
                RecentOrders = await SalesDataService.GetRecentOrdersAsync(),
                MonthlyRevenue = await SalesDataService.GetMonthlyRevenueAsync(DateTime.Today.Year)
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
