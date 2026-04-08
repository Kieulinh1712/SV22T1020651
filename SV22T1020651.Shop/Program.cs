using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.FileProviders;
using SV22T1020651.DataLayers.SQLServer;
using SV22T1020651.Shop;
using SV22T1020651.Shop.Services;
using System.Globalization;
using System.IO;

var builder = WebApplication.CreateBuilder(args);
var dataProtectionPath = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", ".aspnet-data-protection", "Shop"));
Directory.CreateDirectory(dataProtectionPath);

builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddControllersWithViews(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionPath))
    .SetApplicationName("SV22T1020651.Shop");

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "SV22T1020651.Shop";
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
    });

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.Name = "SV22T1020651.Shop.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();

var adminImagesPath = Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, "..", "SV22T1020651.Admin", "wwwroot", "images"));
if (Directory.Exists(adminImagesPath))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(adminImagesPath),
        RequestPath = "/images"
    });
}

app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

var cultureInfo = new CultureInfo("vi-VN");
CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

ApplicationContext.Configure(
    httpContextAccessor: app.Services.GetRequiredService<IHttpContextAccessor>(),
    webHostEnvironment: app.Services.GetRequiredService<IWebHostEnvironment>(),
    configuration: app.Configuration);

var connectionString = builder.Configuration.GetConnectionString("LiteCommerceDB")
    ?? throw new InvalidOperationException("ConnectionString 'LiteCommerceDB' not found.");

SV22T1020651.BusinessLayers.Configuration.Initialize(connectionString);
SV22T1020651.BusinessLayers.RepositoryConfiguration.Configure(
    categories: new CategoryRepository(connectionString),
    products: new ProductRepository(connectionString),
    orders: new OrderRepository(connectionString),
    suppliers: new SupplierRepository(connectionString),
    customers: new CustomerRepository(connectionString),
    shippers: new ShipperRepository(connectionString),
    provinces: new ProvinceRepository(connectionString),
    employees: new EmployeeRepository(connectionString),
    employeeAccounts: new EmployeeAccountRepository(connectionString));

await SV22T1020651.BusinessLayers.SalesDataService.EnsureStorageAsync();

app.Run();
