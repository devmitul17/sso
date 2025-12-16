using AuthApp.Core.Settings;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using System.Runtime.InteropServices;

/// <summary>
/// 
/// </summary>
public static class AuthSharedExtensions
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    /// <param name="environment"></param>
    /// <returns></returns>
    /// <exception cref="DirectoryNotFoundException"></exception>
    public static IServiceCollection AddSharedAuth(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
    {
        services.AddAuthentication(IdentityConstants.ApplicationScheme);
        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.Name = $"{configuration["Authentication:CookieName"]}";
            options.Cookie.Domain = configuration["Authentication:CookieDomain"];
            options.Cookie.SameSite = SameSiteMode.None;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.LoginPath = configuration["Authentication:LoginPath"];
            options.AccessDeniedPath = "/Unauthorized";
            options.Cookie.MaxAge = TimeSpan.FromHours(24);
            options.Events.OnRedirectToLogin = context =>
            {
                if (context.Request.Path.StartsWithSegments("/connect/authorize") ||
                    context.Request.Path.StartsWithSegments("/connect/token"))
                {
                    var spaLoginUrl = $"{configuration["Authentication:OIDCLogin"]}{configuration["Authentication:LoginPath"]!.ToLower()}";
                    var returnUrl = Uri.EscapeDataString(context.Request.Path + context.Request.QueryString);
                    context.Response.Redirect($"{spaLoginUrl}?returnUrl={returnUrl}");
                    return Task.CompletedTask;
                }

                context.Response.Redirect(context.RedirectUri);
                return Task.CompletedTask;
            };

            options.Events.OnRedirectToAccessDenied = context =>
            {
                var spaUnauthorizedUrl = $"{configuration["Authentication:OIDCLogin"]}/unauthorized";
                context.Response.Redirect(spaUnauthorizedUrl);
                return Task.CompletedTask;
            };
        });

        services.AddDataProtection()
            .PersistKeysToDbContext<DataProtectionKeyContext>()
            .SetApplicationName(configuration["Authentication:ApplicationName"]!);

        return services;
    }
    
}