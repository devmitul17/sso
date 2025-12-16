using Microsoft.AspNetCore.Localization;
using System.Security.Claims;

namespace AuthApp.Api.Utility.Localization
{
    /// <summary>
    /// 
    /// </summary>
    public class AccessTokenRequestCultureProvider : RequestCultureProvider
    {
        /// <summary>
        /// Determines the culture for the request based on the access token's claims.
        /// </summary>
        /// <param name="httpContext"></param>
        /// <returns></returns>
        public override Task<ProviderCultureResult> DetermineProviderCultureResult(HttpContext httpContext)
        {
            var locale = httpContext.User.FindFirst(ClaimTypes.Locality)?.Value;
            if (locale == null)
            {
                Task.FromResult<ProviderCultureResult>(null);
            }
            return Task.FromResult(new ProviderCultureResult(locale));
        }
    }
}
