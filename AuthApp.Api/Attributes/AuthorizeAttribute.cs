using AuthApp.Core.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using OpenIddict.Server.AspNetCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using AuthApp.Core.Exstensions;
using OpenIddict.Abstractions;
using System.Data;
using OpenIddict.Validation.AspNetCore;

/// <summary>
/// 
/// </summary>
public class AuthorizeAttribute : Attribute, IAsyncAuthorizationFilter
{
    private readonly IList<RoleTypes> _roles;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="roles"></param>
    public AuthorizeAttribute(params RoleTypes[] roles)
    {
        _roles = roles ?? new RoleTypes[] { };
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var allowAnonymous = context.ActionDescriptor.EndpointMetadata.OfType<AllowAnonymousAttribute>().Any();
        if (allowAnonymous) return;

        var result = await context.HttpContext.AuthenticateAsync(OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme);

        if (!result.Succeeded || result.Principal == null)
        {
            context.Result = new JsonResult(new { message = "Unauthorized" }) { StatusCode = StatusCodes.Status401Unauthorized };
            return;
        }

        var user = result.Principal;
        context.HttpContext.User = user;

        var role = user.FindFirst(OpenIddictConstants.Claims.Role)?.Value;
        if (role == RoleTypes.SuperAdmin.GetEnumDescriptionAttribute())
            return;

        if (!_roles.Any(r => r.GetEnumDescriptionAttribute() == role))
        {
            context.Result = new JsonResult(new { message = "Unauthorized - Invalid Role" }) { StatusCode = StatusCodes.Status401Unauthorized };
        }
    }
}
