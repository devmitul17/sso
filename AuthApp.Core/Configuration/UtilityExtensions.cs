using Microsoft.Extensions.DependencyInjection;
using AuthApp.Core.Utilities.Auth;
using AuthApp.Core.Utilities.General;

namespace AuthApp.Core.Configuration
{
    public static class UtilityExtensions
    {
        public static void ConfigureUtilities(this IServiceCollection services)
        {
            services.AddScoped<IUserContextAccessor, UserContextAccessor>();
            services.AddScoped<IGeneralUtilities, GeneralUtilities>();
        }
    }
}
