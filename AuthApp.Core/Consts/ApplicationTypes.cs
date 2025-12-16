using System.ComponentModel;

namespace AuthApp.Core.Consts
{

    public enum ReactSsoApp
    {
        [Description("React SSO Application")]
        DisplayName = 0,

        [Description("react-sso-client")]
        ClientId = 1,

        [Description("https://localhost:5173/auth/callback")]
        RedirectUri = 2,

        [Description("http://localhost:5173")]
        PostLogoutRedirectUri = 3
    }

    public enum ClientReactApp
    {
        [Description("Client React Application")]
        DisplayName = 0,

        [Description("client-react-app")]
        ClientId = 1,

        [Description("http://localhost:5175/callback")]
        RedirectUri = 2,

        [Description("http://localhost:5175/logout-callback")]
        PostLogoutRedirectUri = 3
    }

    public enum ClientMvcApp
    {
        [Description("Client MVC Application")]
        DisplayName = 0,

        [Description("client-mvc-app")]
        ClientId = 1,

        [Description("https://localhost:44379/signin-oidc")]
        RedirectUri = 2,

        [Description("https://localhost:44379/")]
        PostLogoutRedirectUri = 3
    }
}
