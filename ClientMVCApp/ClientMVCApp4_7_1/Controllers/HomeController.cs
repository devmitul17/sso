using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.OpenIdConnect;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ClientMVCApp4_7_1.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly UserInfoService _userInfoService = new UserInfoService();

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        [HttpPost]
        public void Logout()
        {
            // Trigger OIDC + cookie sign-out
            HttpContext.GetOwinContext().Authentication.SignOut(
                CookieAuthenticationDefaults.AuthenticationType,
                OpenIdConnectAuthenticationDefaults.AuthenticationType);
        }

        [AllowAnonymous]
        public ActionResult SignOutCallback()
        {
            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        public async Task<ActionResult> Profile()
        {
            var authResult = await HttpContext.GetOwinContext().Authentication.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationType);

            if (authResult?.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Index", "Home");
            }

            var accessToken = authResult.Properties.Dictionary.TryGetValue("access_token", out var token) ? token : null;

            if (string.IsNullOrEmpty(accessToken))
            {
                // No access token found, maybe user needs to re-login
                return RedirectToAction("Index", "Home");
            }

            var userInfo = await _userInfoService.GetUserInfoAsync(accessToken);

            return View(userInfo);  // Pass to your strongly typed view
        }
    }
}