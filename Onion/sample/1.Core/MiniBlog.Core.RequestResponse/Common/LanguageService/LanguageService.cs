using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zamin.Extensions.Translations.Abstractions;

namespace MiniBlog.Core.RequestResponse.Common.LanguageService
{
    public static class LanguageService
    {
        private const string DefaultCultureCode = "fa-IR";

        public static CultureInfo GetLanguage(IHttpContextAccessor httpContextAccessor)
        {
            if (httpContextAccessor?.HttpContext?.Request == null)
                return new CultureInfo(DefaultCultureCode);

            if (httpContextAccessor.HttpContext.Request.Headers.TryGetValue("Accept-Language", out StringValues lang) &&
                !StringValues.IsNullOrEmpty(lang))
            {
                var cultureCode = lang.ToString().Split(',').FirstOrDefault()?.Trim(); // مثلا "fa-IR"
                if (IsValidCulture(cultureCode))
                    return new CultureInfo(cultureCode);
            }

            return new CultureInfo(DefaultCultureCode);
        }

        private static bool IsValidCulture(string culture)
        {
            if (string.IsNullOrWhiteSpace(culture)) return false;
            try
            {
                _ = new CultureInfo(culture);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
