using AuthApp.Hub.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace AuthApp.Hub.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [Authorize]
    public class HubController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="httpClientFactory"></param>
        /// <param name="config"></param>
        /// <param name="httpContextAccessor"></param>
        public HubController(IHttpClientFactory httpClientFactory, IConfiguration config, IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        public async Task<IActionResult> Index(string returnUrl)
        {
            if (!User.Identity?.IsAuthenticated ?? false)
            {
                // Just to test
                return Challenge(); // This should redirect to login
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(ClaimTypes.Name);

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var allApps = await GetAuthApps();
            var userApps = await GetUserApp(userId);

            var adminApp = allApps.FirstOrDefault(a => a.DisplayName.Contains("admin", StringComparison.OrdinalIgnoreCase));
            ViewData["AdminApp"] = adminApp;
            
            return View(new HubViewModel
            {
                AllApps = allApps,
                AssignedApps = userApps,
                ReturnUrl = returnUrl
            });
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="appUrl"></param>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult AssignedApp(string appUrl, string returnUrl)
        {
            if (!User.Identity?.IsAuthenticated ?? false)
            {
                // Just to test
                return Challenge(); // This should redirect to login
            }

            if (string.IsNullOrWhiteSpace(appUrl))
                return BadRequest("Invalid selection");

            var separator = appUrl.Contains("?") ? "&" : "?";
            var redirect = !string.IsNullOrEmpty(returnUrl)
                ? $"{appUrl}{separator}returnUrl={Uri.EscapeDataString(returnUrl)}"
                : appUrl;

            return Redirect(redirect);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="UnauthorizedAccessException"></exception>
        public async Task<IEnumerable<ClientAuthApp>> GetAuthApps()
        {
            var httpClient = _httpClientFactory.CreateClient("ApiClient");
            var accessToken = await _httpContextAccessor?.HttpContext?.GetTokenAsync("access_token") ?? string.Empty;
            if (string.IsNullOrEmpty(accessToken))
                throw new UnauthorizedAccessException("No access token available.");

            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var apiUrl = $"{_config["Authentication:OIDCServer"]}/api/auth-app/list";
            var payload = new
            {
                searchString = "",
                status = "",
                pagination = new
                {
                    pageNumber = 1,
                    pageSize = 10
                }
            };

            var jsonPayload = JsonSerializer.Serialize(payload);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync(apiUrl, content);

            List<ClientAuthApp> apps = new();
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                var obj = JObject.Parse(data);
                apps = obj["data"]?.ToObject<List<ClientAuthApp>>() ?? new List<ClientAuthApp>();
            }

            return apps;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<string>> GetUserApp(string userId)
        {
            var httpClient = _httpClientFactory.CreateClient("ApiClient");
            // Get access token
            var accessToken = await HttpContext.GetTokenAsync("access_token");
            if (!string.IsNullOrEmpty(accessToken))
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            }

            var apiUrl = $"{_config["Authentication:OIDCServer"]}/api/user/apps/{userId}";
            var response = await httpClient.GetAsync(apiUrl);

            List<string> apps = new();
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var obj = JObject.Parse(content);
                apps = obj["data"]?.ToObject<List<string>>() ?? new List<string>();
            }

            return apps;
        }
    }
}
