using AuthApp.Api.Utility.Localization;
using AuthApp.Core.Configuration;
using AuthApp.Core.Consts;
using AuthApp.Core.Exstensions;
using AuthApp.Core.Settings;
using AuthApp.DBL.Configuration;
using AuthApp.DBL.DbContextConfiguration;
using AuthApp.DBL.Entities;
using AuthApp.Resources.Configuration;
using AuthApp.Services.Configuration;
using AuthApp.Services.Mapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;
using System.Globalization;
using System.Text.Json.Serialization;

namespace AuthApp.Api
{
    /// <summary>
    /// 
    /// </summary>
    public class Startup
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="configuration"></param>
        /// <param name="environment"></param>
        public Startup(IConfiguration configuration, IWebHostEnvironment environment)
        {
            _configuration = configuration;
            _environment = environment;
        }

        /// <summary>
        /// 
        /// </summary>
        public IConfiguration _configuration { get; }
        /// <summary>
        /// 
        /// </summary>
        public IWebHostEnvironment _environment { get; }

        private AppSettings AppSettings => _configuration.GetSection("AppSettings").Get<AppSettings>()!;

        /// <summary>
        /// This method gets called by the runtime. Use this method to add services to the container.
        /// </summary>
        /// <param name="services"></param>
        public void ConfigureServices(IServiceCollection services)
        {
            ConfigureSSOServices(services);
            ConfigureAuthentication(services);
            ConfigureOpenIddict(services);
            ConfigureOtherServices(services);
            ConfigureContextServices(services);
        }
        private void ConfigureSSOServices(IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddHttpClient();
            services.AddLogging();
            services.AddRouting(options => options.LowercaseUrls = true);
            services.ConfigureSettings(_configuration);
            services.ConfigureStores();
            services.ConfigureUtilities();
            services.ConfigureServices();
            services.ConfigureMapper();
            services.ConfigureResources();
            services.ConfigureDbContext(_configuration, _environment, AppSettings);
        }
        private void ConfigureAuthentication(IServiceCollection services)
        {
            services.AddSharedAuth(_configuration, _environment);
            services.AddAuthorization(options =>
            {
                options.AddPolicy(AuthOptions.AuthPolicy, policy =>
                {
                    policy.RequireRole(RoleTypes.SuperAdmin.GetEnumDescriptionAttribute());
                    policy.RequireRole(RoleTypes.Admin.GetEnumDescriptionAttribute());
                    policy.RequireRole(RoleTypes.User.GetEnumDescriptionAttribute());
                });
            });
        }
        private void ConfigureOpenIddict(IServiceCollection services)
        {
            services.AddOpenIddict()
             .AddCore(options =>
             {
                 // Configure OpenIddict to use the Entity Framework Core stores and models.
                 // Note: call ReplaceDefaultEntities() to replace the default OpenIddict entities.
                 options.UseEntityFrameworkCore().UseDbContext<SSODbContext>();

             })
             // Register the OpenIddict server components.
             .AddServer(options =>
             {
                 // Enable the token endpoint.
                 options
                        .SetTokenEndpointUris("connect/token")
                        .SetAuthorizationEndpointUris("connect/authorize")
                        .SetUserInfoEndpointUris("connect/userinfo")
                        .SetEndSessionEndpointUris("connect/endsession");

                 // Enable the password flow.
                 options.AllowPasswordFlow();

                 // Accept anonymous clients (i.e clients that don't send a client_id).
                 options.AcceptAnonymousClients();

                 // Enable Authorization Code flow
                 options.AllowAuthorizationCodeFlow();

                 // Required for PKCE
                 options.RequireProofKeyForCodeExchange();

                 // Register the ASP.NET Core host
                 options.UseAspNetCore()
                        .EnableAuthorizationEndpointPassthrough()
                        .EnableTokenEndpointPassthrough()
                        .EnableUserInfoEndpointPassthrough()
                        .EnableEndSessionEndpointPassthrough();

                 if (_environment.IsDevelopment())
                 {
                     // Set the accepted redirect URIs
                     options.AddDevelopmentEncryptionCertificate()
                            .AddDevelopmentSigningCertificate();
                 }
                 else if (_environment.IsStaging())
                 {
                     options.AddEphemeralEncryptionKey()
                            .AddEphemeralSigningKey();
                 }
                 else if (_environment.IsProduction())
                 {
                     // Here, you should use real certificates, e.g.:
                     //var certificate = LoadCertificateFromStore("THUMBPRINT_HERE");
                     //options.AddEncryptionCertificate(certificate);
                     //options.AddSigningCertificate(certificate);
                 }

                 options.RegisterScopes("openid", "profile", "email", "role");
             })
             // Register the OpenIddict validation components.
             .AddValidation(options =>
             {
                 // Import the configuration from the local OpenIddict server instance.
                 options.UseLocalServer();

                 // Register the ASP.NET Core host.
                 options.UseAspNetCore();
             });
        }
        private void ConfigureOtherServices(IServiceCollection services)
        {
            services.Configure<IISServerOptions>(options =>
            {
                options.MaxRequestBodySize = int.MaxValue;
            });
            services.Configure<AppSettings>(_configuration.GetSection("AppSettings"));
            services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            });
            services.AddMemoryCache();
            services.AddLocalization(opt => opt.ResourcesPath = "Resources");
            services.Configure<RequestLocalizationOptions>(opts =>
            {
                /* your configurations*/
                var supportedCultures = new List<CultureInfo>
                {
                    new CultureInfo("en"),
                };

                opts.DefaultRequestCulture = new RequestCulture("en", "en");
                // Formatting numbers, dates, etc.
                opts.SupportedCultures = supportedCultures;
                // UI strings that we have localized.
                opts.SupportedUICultures = supportedCultures;
                opts.AddInitialRequestCultureProvider(new AccessTokenRequestCultureProvider());
            });
        }
        private void ConfigureContextServices(IServiceCollection services)
        {
            services.AddDbContext<DataProtectionKeyContext>(options =>
                options.UseSqlServer(_configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions => sqlOptions.MigrationsHistoryTable("__DataProtectionMigrationsHistory")));

            services.AddIdentity<User, Role>()
                .AddEntityFrameworkStores<SSODbContext>()
                .AddDefaultTokenProviders();
        }
        //private X509Certificate2 LoadCertificateFromStore(string thumbprint)
        //{
        //    var certSettings = config.GetSection("CertificateSettings");
        //    string thumbprint = certSettings["Thumbprint"];
        //    string storeNameStr = certSettings["StoreName"] ?? "My";
        //    string storeLocationStr = certSettings["StoreLocation"] ?? "LocalMachine";

        //    StoreName storeName = Enum.Parse<StoreName>(storeNameStr);
        //    StoreLocation storeLocation = Enum.Parse<StoreLocation>(storeLocationStr);

        //    using (var store = new X509Store(storeName, storeLocation))
        //    {
        //        store.Open(OpenFlags.ReadOnly);
        //        var certs = store.Certificates.Find(X509FindType.FindByThumbprint, thumbprint, validOnly: false);

        //        if (certs.Count == 0)
        //            throw new Exception($"Certificate with thumbprint {thumbprint} not found in store {storeName} at location {storeLocation}.");

        //        return certs[0];
        //    }
        //}
    }
}
