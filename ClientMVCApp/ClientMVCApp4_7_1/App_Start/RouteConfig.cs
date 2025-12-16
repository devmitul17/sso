using System.Web.Mvc;
using System.Web.Routing;

namespace ClientMVCApp4_7_1
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "SignOutCallback",
                url: "signout-callback-oidc",
                defaults: new { controller = "Home", action = "SignOutCallback" }
            );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
