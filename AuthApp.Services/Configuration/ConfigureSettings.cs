using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AuthApp.Core.Settings;

namespace AuthApp.Services.Configuration
{
    public static class SettingsExtensions
    {
        public static void ConfigureSettings(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<ApiSettings>(configuration.GetSection(nameof(ApiSettings)));
            services.Configure<GlobalAdminSettings>(configuration.GetSection(nameof(GlobalAdminSettings)));
            services.Configure<EmailSettings>(configuration.GetSection(nameof(EmailSettings)));
            services.Configure<GeneralSettings>(configuration.GetSection(nameof(GeneralSettings)));
        }
    }
}
