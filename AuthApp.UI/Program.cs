using AuthApp.UI.Configuration;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
var environment = builder.Environment;

var environemntName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";
builder.Configuration
        .SetBasePath(Directory.GetCurrentDirectory())
        .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
        .AddJsonFile($"appsettings.{environemntName}.json", true, true)
        .AddEnvironmentVariables();
var IgnoreHttps = bool.Parse(builder.Configuration["IgnoreHttps"] ?? "false");

// Add services to the container.
builder.Services.AddHttpClient("ApiClient")
    .ConfigurePrimaryHttpMessageHandler(() =>
        IgnoreHttps ? new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        } : new HttpClientHandler());


builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();
builder.Services.AddSharedAuth(configuration, environment);

var connectionString = configuration.GetConnectionString("DefaultConnection");
// NOTE: Change DefaultConnection in appsettings.json to point to same DB used by your API's Identity/EF store
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

builder.Services.AddDbContext<DataProtectionKeyContext>(options =>
{
    options.UseSqlServer(connectionString, sqlOptions => sqlOptions.MigrationsHistoryTable("__DataProtectionMigrationsHistory"));
});

builder.Services.AddIdentity<User, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddScoped<IUserClaimsPrincipalFactory<User>, CustomUserClaimsPrincipalFactory>();
builder.Services.AddTransient<IEmailSender, EmailSender>();

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestLineSize = 16 * 1024; // 16KB
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
