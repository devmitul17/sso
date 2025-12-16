using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.OpenIdConnect;
using Owin;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Owin;

[assembly: OwinStartup(typeof(ClientMVCApp4_7_1.Startup))]
namespace ClientMVCApp4_7_1
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            app.SetDefaultSignInAsAuthenticationType(CookieAuthenticationDefaults.AuthenticationType);

            app.UseCookieAuthentication(new CookieAuthenticationOptions());

            app.UseOpenIdConnectAuthentication(new OpenIdConnectAuthenticationOptions
            {
                ClientId = "client-mvc-uspfo",
                Authority = "https://localhost:7002",
                RedirectUri = "https://localhost:44379/signin-oidc",
                PostLogoutRedirectUri = "https://localhost:44379/signout-callback-oidc",
                ResponseType = "code",
                Scope = "openid profile email",
                UseTokenLifetime = false,
                SaveTokens = true,
                RedeemCode = true,
                RequireHttpsMetadata = false, // Use true in production
                TokenValidationParameters = new TokenValidationParameters
                {
                    NameClaimType = "name",
                    RoleClaimType = "role"
                },
                Notifications = new OpenIdConnectAuthenticationNotifications
                {
                    AuthenticationFailed = context =>
                    {
                        context.HandleResponse();
                        context.Response.Redirect("/Home/Error?message=" + context.Exception.Message);
                        return System.Threading.Tasks.Task.CompletedTask;
                    }
                }
            });
        }
    }
}