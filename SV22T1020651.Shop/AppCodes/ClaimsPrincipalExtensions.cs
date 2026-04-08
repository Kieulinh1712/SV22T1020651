using System.Security.Claims;

namespace SV22T1020651.Shop.AppCodes
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetCustomerId(this ClaimsPrincipal user)
        {
            var value = user.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(value, out var customerId) ? customerId : 0;
        }
    }
}
