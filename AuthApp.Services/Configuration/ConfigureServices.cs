using AuthApp.DBL.Entities;
using AuthApp.DBL.Stores;
using AuthApp.Services.Common;
using AuthApp.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace AuthApp.Services.Configuration
{
    public static class ServicesExtensions
    {
        public static void ConfigureServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IMasterDataService,MasterDataService>();
            services.AddScoped<IActivityLogService, ActivityLogService>();
        }
    }
}
