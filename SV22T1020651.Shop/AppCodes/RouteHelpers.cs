using System.Globalization;
using System.Text;

namespace SV22T1020651.Shop.AppCodes
{
    public static class RouteHelpers
    {
        public static string ToSlug(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "san-pham";

            var normalized = value.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder(normalized.Length);
            var previousWasDash = false;

            foreach (var c in normalized)
            {
                var category = CharUnicodeInfo.GetUnicodeCategory(c);
                if (category == UnicodeCategory.NonSpacingMark)
                    continue;

                if ((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9'))
                {
                    builder.Append(c);
                    previousWasDash = false;
                    continue;
                }

                if (builder.Length > 0 && !previousWasDash)
                {
                    builder.Append('-');
                    previousWasDash = true;
                }
            }

            return builder.ToString().Trim('-');
        }
    }
}
