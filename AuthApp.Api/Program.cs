using AuthApp.Api;
using AuthApp.Core.Consts;
using AuthApp.DBL.Configuration;
using AuthApp.DBL.DbContextConfiguration;
using AuthApp.DBL.Entities;
using AuthApp.Services.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using OpenIddict.Abstractions;
using Serilog;
using Swashbuckle.AspNetCore.SwaggerUI;

var builder = WebApplication.CreateBuilder(args);

var environemntName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";

builder.Configuration
        .SetBasePath(Directory.GetCurrentDirectory())
        .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
        .AddJsonFile($"appsettings.{environemntName}.json", true, true)
        .AddEnvironmentVariables();

var logSource = builder.Configuration.GetValue<string>("GeneralSettings:LogSource") ?? "AuthApp";
var allowedOrigins = builder.Configuration.GetSection("AllowedOrigin:Origins").Get<string[]>();
var allowWindowsLogs = builder.Configuration.GetValue<bool?>("GeneralSettings:AllowWindowsLogs") ?? false;

if (allowWindowsLogs)
{
    File.WriteAllText("Environment.txt", $"T-> {environemntName} S-> {builder.Environment.EnvironmentName} TM -> {DateTime.Now}");
}

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: AuthOptions.CORSPolicy, builder =>
    {
        builder
        .WithOrigins(allowedOrigins!)
        .AllowAnyHeader()
        .AllowCredentials()
        .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Add services to the container.
builder.Services.AddSwaggerGen(c =>
{
    var version = builder.Configuration.GetSection("GeneralSettings:Version");
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "RTPS API",
        Version = version?.Value ?? "1.0.0",
        Description = ""
    });

    c.MapType<TimeSpan?>(() => new OpenApiSchema
    {
        Type = "string",
        Example = new OpenApiString("00:00:00")
    });
    var filePath = Path.Combine(System.AppContext.BaseDirectory, "AuthApp.Api.xml");
    if (File.Exists(filePath))
    {
        c.IncludeXmlComments(filePath);
    }
});

if (System.OperatingSystem.IsWindows() && allowWindowsLogs)
{
    File.WriteAllText("environemnt.txt", $"T-> {environemntName} S-> {builder.Environment.EnvironmentName} TM -> {DateTime.Now}");
    try
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.EventLog(
                logName: "Application",
                source: logSource,
                restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information)  // Adjust the minimum log level
            .CreateLogger();
    }
    catch (System.Security.SecurityException ex)
    {
        File.WriteAllText("Logs/app_log.txt", $"{ex.Message}");
    }
}
else
{
    try
    {
        var loggerConfiguration = new LoggerConfiguration()
        .MinimumLevel.Information();

        if (OperatingSystem.IsWindows())
        {
            loggerConfiguration.WriteTo.File("Logs\\app_log.txt", rollingInterval: RollingInterval.Day);
        }
        else
        {
            loggerConfiguration.WriteTo.Console();
            loggerConfiguration.WriteTo.File("Logs/app_log.txt", rollingInterval: RollingInterval.Day);
        }

        Log.Logger = loggerConfiguration.CreateLogger();
        builder.Host.UseSerilog();
    }
    catch (Exception ex)
    {
        File.WriteAllText("Logs/app_log.txt", ex.Message);
    }
}

var startup = new Startup(builder.Configuration, builder.Environment);
builder.Services.AddTransient<IEmailSender, EmailSender>();
startup.ConfigureServices(builder.Services);

var app = builder.Build();

//Auto Migration
if (builder.Environment.IsDevelopment() || builder.Environment.IsProduction() || builder.Environment.IsStaging())
{
    using (var serviceScope = app.Services.CreateScope())
    {
        var services = serviceScope.ServiceProvider;
        var defaultConnectionString = builder.Configuration.GetConnectionString("DefaultConnection");

        var dbcontext = services.GetRequiredService<SSODbContext>();
        var userManager = services.GetRequiredService<UserManager<User>>();
        var roleManager = services.GetRequiredService<RoleManager<Role>>();        

        dbcontext.Database.SetConnectionString(defaultConnectionString);
        dbcontext.Database.Migrate();

        var dataProtectionContext = services.GetRequiredService<DataProtectionKeyContext>();

        dataProtectionContext.Database.SetConnectionString(defaultConnectionString);
        dataProtectionContext.Database.Migrate();


        var applicationManager = services.GetRequiredService<IOpenIddictApplicationManager>();
        await DataSeeder.SeedClientData(dbcontext, builder.Configuration, applicationManager);
        await DataSeeder.SeedAspNetDefaultUsers(dbcontext, userManager, roleManager);
    }
}

if (builder.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Enable middleware to serve generated Swagger as a JSON endpoint.
app.UseSwagger();
// Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.),
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "SSO API v1");
    c.RoutePrefix = "";
    c.DocExpansion(DocExpansion.None);
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseCors(AuthOptions.CORSPolicy);
var wsOptions = new WebSocketOptions
{
    KeepAliveInterval = TimeSpan.FromMinutes(2),
};
foreach (var origin in allowedOrigins ?? Array.Empty<string>())
{
    wsOptions.AllowedOrigins.Add(origin);
}
app.UseWebSockets(wsOptions);
app.Use(async (context, next) =>
{
    if (context.Request.Method == HttpMethods.Options &&
        (context.Request.Path.StartsWithSegments("/connect/token") ||
         context.Request.Path.StartsWithSegments("/connect/authorize")))
    {
        context.Response.StatusCode = StatusCodes.Status204NoContent;
        return;
    }
    await next();
});

app.UseAuthentication();
app.UseAuthorization();
// Enable activity logging middleware
//app.UseMiddleware<ActivityLogMiddleware>();
app.UseRequestLocalization();
app.MapControllers();

app.Run();
