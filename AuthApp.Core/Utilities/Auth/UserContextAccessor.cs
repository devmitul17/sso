using Microsoft.AspNetCore.Http;
using System;
using System.Security.Claims;
using AuthApp.Core.Exstensions;
using AuthApp.Core.Consts;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace AuthApp.Core.Utilities.Auth
{
    public class UserContextAccessor : IUserContextAccessor
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserContextAccessor(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public string UserId
        {
            get
            {
                if (_httpContextAccessor?.HttpContext == null)
                    return null;
                var userId = _httpContextAccessor?.HttpContext?.User?.GetUserId();
                if (string.IsNullOrEmpty(userId))
                    throw new Exception("User id is empty");
                return userId;
            }
        }
        public bool? IsAuthorizedUser => _httpContextAccessor?.HttpContext?.User?.GetUserId() != null;
        public RoleTypes? UserRole
        {
            get
            {
                if (_httpContextAccessor?.HttpContext == null)
                    return null;
                foreach (var claim in _httpContextAccessor?.HttpContext?.User?.Claims)
                {
                    Console.WriteLine($"Type: {claim.Type}, Value: {claim.Value}");
                }
                var userRole = _httpContextAccessor?.HttpContext?.User?.FindFirst(ClaimsIdentity.DefaultRoleClaimType)?.Value ?? _httpContextAccessor?.HttpContext?.User?.FindFirst(Claims.Role)?.Value;
                if (string.IsNullOrEmpty(userRole))
                    throw new Exception("User role is empty");

                return GeneralExtensions.ToEnum<RoleTypes>(userRole);
            }
        }
        public bool? IsAdmin => UserRole != null && RoleTypes.Admin.GetEnumDescriptionAttribute().Contains(UserRole.Value.GetEnumDescriptionAttribute());
        //public int? Priority
        //{
        //    get
        //    {
        //        if (_httpContextAccessor.HttpContext == null)
        //        {
        //            return -1;
        //        }
        //        var priority = _httpContextAccessor.HttpContext.User.FindFirst(AuthOptions.Priority)?.Value;
        //        if (string.IsNullOrEmpty(priority))
        //        {
        //            throw new Exception("Priority id is empty");
        //        }
        //        return string.IsNullOrEmpty(priority) ? 0 : int.Parse(priority);
        //    }
        //}
    }
}
