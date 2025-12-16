using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using AuthApp.Core.Settings;
using AuthApp.DBL.DbContextConfiguration;

namespace AuthApp.DBL.Configuration
{
    public static class DbContextExtensions
    {
        public static void ConfigureDbContext(this IServiceCollection services, IConfiguration configuration, IHostEnvironment hostEnvironment, AppSettings appSettings)
        {
            var connectionString = ConnectionStringProvider.GetConnectionString(configuration);
            services.AddDbContext<SSODbContext>(options =>
            {
                options.UseSqlServer(connectionString, opts =>
                {
                    opts.MigrationsAssembly(typeof(SSODbContext).Assembly.GetName().Name);
                    if (SSOParams.IsMigrating)
                    {
                        opts.CommandTimeout(30 * 60);
                    }
                    else
                    {
                        opts.CommandTimeout(1 * 60);
                    }
                });

                if (hostEnvironment.IsDevelopment())
                {
                    options.EnableSensitiveDataLogging();
                }
                // Register the entity sets needed by OpenIddict.
                // Note: use the generic overload if you need
                // to replace the default OpenIddict entities.
                options.UseOpenIddict();
            });
        }
    }
}
