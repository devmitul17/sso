using AuthApp.Hub.Configuration;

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

builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient("ApiClient")
    .ConfigurePrimaryHttpMessageHandler(() =>
        IgnoreHttps ? new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        } : new HttpClientHandler());

builder.Services.AddControllersWithViews();
// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddSharedAuth(configuration, environment);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapGet("/", context =>
{
    context.Response.Redirect("/Hub/Index");
    return Task.CompletedTask;
});
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Hub}/{action=Index}/{id?}");
app.MapRazorPages().WithStaticAssets();
app.Run();
