using System.Text.Json;

namespace SV22T1020651.Shop
{
    public static class ApplicationContext
    {
        private static IHttpContextAccessor? _httpContextAccessor;
        private static IWebHostEnvironment? _webHostEnvironment;
        private static IConfiguration? _configuration;

        public static void Configure(IHttpContextAccessor httpContextAccessor, IWebHostEnvironment webHostEnvironment, IConfiguration configuration)
        {
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
            _webHostEnvironment = webHostEnvironment ?? throw new ArgumentNullException(nameof(webHostEnvironment));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public static int PageSize => int.TryParse(_configuration?["PageSize"], out var pageSize) ? pageSize : 12;

        public static void SetSessionData(string key, object value)
        {
            var text = JsonSerializer.Serialize(value);
            if (!string.IsNullOrWhiteSpace(text))
                _httpContextAccessor?.HttpContext?.Session.SetString(key, text);
        }

        public static T? GetSessionData<T>(string key) where T : class
        {
            var text = _httpContextAccessor?.HttpContext?.Session.GetString(key) ?? string.Empty;
            return string.IsNullOrWhiteSpace(text) ? null : JsonSerializer.Deserialize<T>(text);
        }
    }
}
