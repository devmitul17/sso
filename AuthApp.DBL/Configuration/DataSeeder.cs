using AuthApp.Core.Consts;
using AuthApp.Core.Exstensions;
using AuthApp.Core.Models.ClientAuth;
using AuthApp.DBL.DbContextConfiguration;
using AuthApp.DBL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OpenIddict.Abstractions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace AuthApp.DBL.Configuration
{
    public static class DataSeeder
    {
        public static async Task SeedClientData(SSODbContext dbContext, IConfiguration configuration, IOpenIddictApplicationManager applicationManager)
        {
            var authApps = configuration.GetSection("AuthAppSettings").Get<List<ClientAuthAppRequestModel>>();
            // var authApps = await dbContext.ClientAuthApps.ToListAsync();
            foreach (var item in authApps)
            {
                if (await applicationManager.FindByClientIdAsync(item.ClientId.ToLower()) is null)
                {
                    await applicationManager.CreateAsync(new OpenIddictApplicationDescriptor
                    {
                        ClientId = item.ClientId.ToLower(),
                        DisplayName = item.DisplayName,
                        RedirectUris = { new Uri(item.RedirectUri) },
                        PostLogoutRedirectUris = { new Uri(item.PostLogoutRedirectUri) },
                        ClientSecret = null,
                        ApplicationType = "public",
                        ClientType = "public",
                        ConsentType = ConsentTypes.Explicit,
                        Permissions =
                        {
                            // Endpoints
                            Permissions.Endpoints.Authorization,
                            Permissions.Endpoints.Token,
                            // Grant types
                            Permissions.GrantTypes.AuthorizationCode,
                            Permissions.GrantTypes.Password,
                            // Response types
                            Permissions.ResponseTypes.Code,
                            // Scopes
                            Permissions.Scopes.Profile,
                            Permissions.Scopes.Email,
                            // Required features
                            Permissions.Prefixes.Scope + "openid",
                            Permissions.Prefixes.Endpoint + "logout"
                        },
                        Requirements = { Requirements.Features.ProofKeyForCodeExchange }
                    });
                    await SeedAuthApps(dbContext, item);
                }
            }
        }
        public static async Task SeedAspNetDefaultUsers(SSODbContext dbContext, UserManager<User> userManager, RoleManager<Role> roleManager)
        {
            var roles = await dbContext.Roles.Select(x => x.Name).ToListAsync();

            // 1. Ensure roles exist
            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new Role { Name = roleName });
                }
            }

            //var defaultUsers = configuration.GetSection("DefaultUsers").Get<List<DefaultUser>>();
            // 2. Default users
            var defaultUsers = new List<(string Email, string Password, string Role)>
            {
                ("gsa@auth-sso.com", "$uPer@dm!n#2025", RoleTypes.SuperAdmin.GetEnumDescriptionAttribute().Replace(" ", "")),
                ("admin@auth-sso.com", "@Dm!n#2025", RoleTypes.Admin.GetEnumDescriptionAttribute())
            };

            foreach (var (email, password, role) in defaultUsers)
            {
                var existingUser = await userManager.FindByEmailAsync(email);
                if (existingUser == null)
                {
                    var newUser = new User
                    {
                        UserName = email,
                        Email = email,
                        EmailConfirmed = true,
                        TwoFactorEnabled = false,
                    };

                    var result = await userManager.CreateAsync(newUser, password);
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(newUser, role);
                        await dbContext.UserDetails.AddAsync(new UserDetail
                        {
                            UserId = newUser.Id,
                            FirstName = role, // Using role name as first name for simplicity
                            LastName = "User",
                            FullName = $"{role} User",
                            RecordStatus = RecordStatus.Active,
                            CreatedDateTimeUtc = DateTime.UtcNow,
                        });
                    }
                    else
                    {
                        // Optional: log errors
                        foreach (var error in result.Errors)
                        {
                            Console.WriteLine($"Error creating user {email}: {error.Description}");
                        }
                    }
                }
            }

            await dbContext.SaveChangesAsync();
        }
        public static async Task SeedAuthApps(SSODbContext dbContext, ClientAuthAppRequestModel model) {

            await dbContext.ClientAuthApps.AddAsync(new ClientAuthApp
            {
                ClinetId  = model.ClientId,
                DisplayName = model.DisplayName,
                RedirectUri = model.RedirectUri,
                PostLogoutRedirectUri = model.PostLogoutRedirectUri,
                Description = model.Description,                
            });
            await dbContext.SaveChangesAsync();
        }
    }
}
