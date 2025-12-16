using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

namespace AuthApp.Hub.Configuration
{
    public static class AuthSharedExtensions
    {
        public static IServiceCollection AddSharedAuth(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
        {
            var IgnoreHttps = bool.Parse(configuration["IgnoreHttps"] ?? "false");
            services.AddAuthentication(options =>
            {
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
            })
            .AddCookie()
            .AddOpenIdConnect(options =>
            {
                options.ClientId = configuration["Authentication:ClientId"];
                options.Authority = configuration["Authentication:OIDCServer"];
                options.CallbackPath = "/signin-oidc";
                options.SignedOutCallbackPath = "/signout-callback-oidc";
                options.ResponseType = "code";
                options.SaveTokens = true;
                options.Scope.Clear();
                options.Scope.Add("openid");
                options.Scope.Add("profile");
                options.Scope.Add("email");
                options.UseTokenLifetime = false;
                options.SaveTokens = true;
                options.RequireHttpsMetadata = false;
                if (IgnoreHttps)
                {
                    options.BackchannelHttpHandler = new HttpClientHandler
                    {
                        ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                    };
                }
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    NameClaimType = ClaimTypes.Name,
                    RoleClaimType = ClaimTypes.Role
                };
                options.Events = new OpenIdConnectEvents
                {
                    OnAuthenticationFailed = ctx =>
                    {
                        ctx.HandleResponse();
                        ctx.Response.Redirect("/Home/Error?message=" + ctx.Exception.Message);
                        return Task.CompletedTask;
                    }
                };
            });

            return services;
        }
    }
}
