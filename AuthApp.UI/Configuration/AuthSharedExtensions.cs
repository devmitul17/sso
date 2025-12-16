using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;

public static class AuthSharedExtensions
{
    public static IServiceCollection AddSharedAuth(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
    {
        services.AddAuthentication(IdentityConstants.ApplicationScheme);
        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.Name = configuration["Authentication:CookieName"];
            options.Cookie.Domain = configuration["Authentication:CookieDomain"];
            options.Cookie.SameSite = SameSiteMode.None;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.LoginPath = configuration["Authentication:LoginPath"];
            options.Cookie.MaxAge = TimeSpan.FromHours(24);
            options.Events.OnRedirectToLogin = context =>
            {
                if (context.Request.Path.StartsWithSegments("/connect/authorize") ||
                    context.Request.Path.StartsWithSegments("/connect/token"))
                {
                    var clientHost = context.Request.Host.Host;
                    var apiHost = configuration["Authentication:OIDCServer"];
                    var currentHost = apiHost?.Replace("{{localhost}}", clientHost);

                    var spaLoginUrl = $"{currentHost}{configuration["Authentication:LoginPath"]!.ToLower()}";
                    var returnUrl = Uri.EscapeDataString(context.Request.Path + context.Request.QueryString);
                    context.Response.Redirect($"{spaLoginUrl}?returnUrl={returnUrl}");
                    return Task.CompletedTask;
                }
                context.Response.Redirect(context.RedirectUri);
                return Task.CompletedTask;
            };
        });

        services.AddDataProtection()
            .PersistKeysToDbContext<DataProtectionKeyContext>()
            .SetApplicationName(configuration["Authentication:ApplicationName"]!);

        return services;
    }
}
