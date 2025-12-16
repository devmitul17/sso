using Microsoft.Extensions.DependencyInjection;
using AuthApp.DBL.Stores;

namespace AuthApp.DBL.Configuration
{
    public static class StoresExtensions
    {
        public static void ConfigureStores(this IServiceCollection services)
        {
            services.AddScoped<UserStore>();
            services.AddScoped<MasterDataStore>();
            services.AddScoped<ActivityLogStore>();
        }
    }
}
