using OpenIddict.Abstractions;
using System.Security.Claims;

namespace AuthApp.Core.Exstensions
{
    public static class UserExtensions
    {
        /// <summary>
        /// Get the user ID from the ClaimsPrincipal
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public static string? GetUserId(this ClaimsPrincipal user)
        {
            if (user == null)
                return null;

            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? user.FindFirst(OpenIddictConstants.Claims.Subject)?.Value;
            return string.IsNullOrWhiteSpace(userId) ? null : userId;
        }
    }
}
