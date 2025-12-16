using AuthApp.Api.Controllers.Base;
using AuthApp.DBL.Entities;
using AuthApp.Services.Interfaces;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using System.Security.Claims;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace AuthApp.Api.Controllers
{
    /// <summary>
    /// Controller for handling authentication using OpenID Connect.
    /// </summary>
    [Tags("Authentication"), ApiExplorerSettings(IgnoreApi = true)]
    public class AuthController : ApiControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IUserService _userService;
        private readonly IWebHostEnvironment _environment;

        /// <summary>
        /// Constructor for AuthController.
        /// </summary>
        /// <param name="userManager"></param>
        /// <param name="configuration"></param>
        /// <param name="userService"></param>
        /// <param name="environment"></param>
        public AuthController(UserManager<User> userManager, IConfiguration configuration, IUserService userService, IWebHostEnvironment environment)
        {
            _userManager = userManager;
            _configuration = configuration;
            _userService = userService;
            _environment = environment;
        }

        #region OpenidDict
        /// <summary>
        /// Authorize endpoint for OpenID Connect authentication.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        [HttpGet("~/connect/authorize")]
        public async Task<IActionResult> Authorize()
        {
            var request = HttpContext.GetOpenIddictServerRequest();
            var returnUrl = Request.Path + QueryString.Create(Request.Query);

            if (User.Identity?.IsAuthenticated == false)
            {
                return Redirect($"{_configuration["Authentication:OIDCLogin"]}{_configuration["Authentication:LoginPath"]}?returnUrl={Uri.EscapeDataString(returnUrl)}");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(Claims.Name);
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return Forbid(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
            }
            bool isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
            bool isSuperAdmin = await _userManager.IsInRoleAsync(user, "SuperAdmin");
            if (!isAdmin && !isSuperAdmin)
            {
                var clientId = request?.ClientId?.ToUpper();
                if (clientId?.ToLower().Contains("hub") == false)
                {
                    var userApps = await _userService.GetUseAppsByUserId(userId);
                    var hasAccess = userApps.Any(c => clientId!.Contains(c));
                    if (!hasAccess)
                    {
                        return Redirect($"{_configuration["Authentication:OIDCLogin"]}{_configuration["Authentication:AccessDeniedPath"]}?returnUrl={Uri.EscapeDataString(returnUrl)}");
                    }
                }
            }
            if (user?.TwoFactorEnabled == true)
            {
                var amr = User.FindFirst("amr")?.Value;
                if (amr != "mfa")
                {
                    // Re-authenticate via login UI for 2FA
                    return Redirect($"{_configuration["Authentication:OIDCLogin"]}{_configuration["Authentication:LoginPath"]}?returnUrl={Uri.EscapeDataString(returnUrl)}");
                }

                if (!User.HasClaim(c => c.Type == "amr" && c.Value == "mfa"))
                {
                    return Redirect($"{_configuration["Authentication:OIDCLogin"]}{_configuration["Authentication:LoginPath"]}?returnUrl={Uri.EscapeDataString(returnUrl)}");
                }
            }

            var identity = new ClaimsIdentity(TokenValidationParameters.DefaultAuthenticationType, Claims.Name, Claims.Role);
            var nameId = identity.FindFirst(ClaimTypes.NameIdentifier);
            if (nameId != null)
            {
                nameId.SetDestinations(Destinations.AccessToken, Destinations.IdentityToken);
            }

            var subjectClaim = new Claim(Claims.Subject, user?.Id!);
            subjectClaim.SetDestinations(Destinations.AccessToken, Destinations.IdentityToken);
            identity.AddClaim(subjectClaim);

            var nameClaim = new Claim(Claims.Name, user?.UserName!);
            nameClaim.SetDestinations(Destinations.AccessToken, Destinations.IdentityToken);
            identity.AddClaim(nameClaim);

            var emailClaim = new Claim(Claims.Email, user?.Email!);
            emailClaim.SetDestinations(Destinations.AccessToken, Destinations.IdentityToken);
            identity.AddClaim(emailClaim);

            if (user?.TwoFactorEnabled == true)
            {
                var amrClaim = new Claim("amr", "mfa");
                amrClaim.SetDestinations(Destinations.AccessToken, Destinations.IdentityToken);
                identity.AddClaim(amrClaim);
            }

            var roles = await _userManager.GetRolesAsync(user!);
            foreach (var role in roles)
            {
                var roleClaim = new Claim(Claims.Role, role);
                roleClaim.SetDestinations(Destinations.AccessToken, Destinations.IdentityToken);
                identity.AddClaim(roleClaim);
            }

            var apps = await _userService.GetUseAppsByUserId(user?.Id);
            foreach (var app in apps)
            {
                var groupClaim = new Claim("app_access", app);
                groupClaim.SetDestinations(Destinations.AccessToken, Destinations.IdentityToken);
                identity.AddClaim(groupClaim);
            }

            var groups = await _userService.GetUserAppGroupsAsync(user?.Id);
            foreach (var group in groups)
            {
                var groupClaim = new Claim("group", group.Name);
                groupClaim.SetDestinations(Destinations.AccessToken, Destinations.IdentityToken);
                identity.AddClaim(groupClaim);
            }

            identity.SetScopes(request.GetScopes());
            identity.SetResources("resource_server");

            var principal = new ClaimsPrincipal(identity);
            principal.SetScopes(Scopes.OpenId, Scopes.Email, Scopes.Profile, Scopes.Roles);

            return SignIn(principal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }
        /// <summary>
        /// Token exchange endpoint for OpenID Connect authentication.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        [HttpPost("~/connect/token"), IgnoreAntiforgeryToken, Produces("application/json")]
        public async Task<IActionResult> TokenExchange()
        {
            var request = HttpContext.GetOpenIddictServerRequest();

            if (request is null)
            {
                throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");
            }

            if (request.GrantType == GrantTypes.AuthorizationCode)
            {
                var principal = (await HttpContext.AuthenticateAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme)).Principal;
                return SignIn(principal!, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
            }

            return BadRequest(new { error = "unsupported_grant_type" });
        }
        /// <summary>
        /// Logout endpoint for OpenID Connect authentication.
        /// </summary>
        /// <returns></returns>
        [HttpGet("~/connect/endsession")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
            await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
            var request = HttpContext.GetOpenIddictServerRequest();

            if (!string.IsNullOrEmpty(request?.PostLogoutRedirectUri))
            {
                return SignOut(new AuthenticationProperties
                {
                    RedirectUri = request.PostLogoutRedirectUri
                }, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
            }
            return SignOut(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }
        #endregion
    }
}