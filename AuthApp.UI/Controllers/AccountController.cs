using AuthApp.UI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity.UI.Services;
using Newtonsoft.Json.Linq;
using System.Reflection;

namespace AuthApp.UI.Controllers;
/// <summary>
/// Controller for managing user account operations such as login and two-factor authentication (2FA).
/// </summary>
public class AccountController : Controller
{
    private readonly SignInManager<User> _signInManager;
    private readonly UserManager<User> _userManager;

    private readonly IConfiguration _configuration;
    private readonly IEmailSender _emailSender;
    private readonly IHttpClientFactory _httpClientFactory;

    /// <summary>
    /// AccountController constructor
    /// </summary>
    /// <param name="userManager"></param>
    /// <param name="signInManager"></param>
    /// <param name="emailSender"></param>
    /// <param name="configuration"></param>
    public AccountController(UserManager<User> userManager, SignInManager<User> signInManager, IEmailSender emailSender, IConfiguration configuration, IHttpClientFactory httpClientFactory)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _emailSender = emailSender;
        _configuration = configuration;
        _httpClientFactory = httpClientFactory;
    }

    #region Login and 2FA
    /// <summary>
    /// Renders the login view.
    /// </summary>
    /// <param name="returnUrl"></param>
    /// <returns></returns>
    public IActionResult Login(string returnUrl = null)
    {
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }
    /// <summary>
    /// Handles user login requests.
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.FindByEmailAsync(model.Username);
        if (user != null)
        {
            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: false);
            // 2FA required → redirect to 2FA
            if (result.RequiresTwoFactor)
            {
                return RedirectToAction("LoginWith2FA", new { returnUrl = model.ReturnUrl, rememberMe = model.RememberMe });
            }
            // Success → redirect
            if (result.Succeeded)
            {
                var ignoreHub = _configuration.GetValue<bool>("Authentication:IgnoreHub");
                if (ignoreHub)
                {
                    return Redirect($"{_configuration["Authentication:OIDCServer"]}{model.ReturnUrl}");
                }
                else
                {
                    var hubUrl = _configuration["Authentication:OIDCHub"];
                    var originalReturnUrl = model.ReturnUrl ?? "/";
                    return Redirect($"{hubUrl}?returnUrl={Uri.EscapeDataString(originalReturnUrl)}");
                }                    
            }
            // Optional: Handle lockout
            if (result.IsLockedOut)
            {
                TempData["Message"] = "Your account is locked. Please try again later.";
                ModelState.AddModelError(string.Empty, "Your account is locked. Please try again later.");
                return View(model);
            }
        }

        TempData["Message"] = "Invalid username or password.";
        ModelState.AddModelError(string.Empty, "Invalid username or password.");
        return View(model);
    }
    /// <summary>
    /// Renders the 2FA login view and sends the 2FA code via email.
    /// </summary>
    /// <param name="returnUrl"></param>
    /// <param name="rememberMe"></param>
    /// <returns></returns>
    [HttpGet]
    public async Task<IActionResult> LoginWith2FA(string returnUrl = null, bool rememberMe = false)
    {
        var user = await _signInManager.GetTwoFactorAuthenticationUserAsync();
        if (user == null)
            return Redirect($"{_configuration["Authentication:OIDCServer"]}{returnUrl}");

        // Generate the code
        var code = await _userManager.GenerateTwoFactorTokenAsync(user, TokenOptions.DefaultEmailProvider);

        var template = await GetTemplate("otp-email");
        template = template.Replace("{{Email}}", user.Email).Replace("{{code}}", code);
        // Send it via email
        await _emailSender.SendEmailAsync(user.Email!, "Your Two-Factor Authentication (2FA) Code", template);

        return View(new LoginWith2FAViewModel { ReturnUrl = returnUrl, RememberMe = rememberMe });
    }
    /// <summary>
    /// Handles 2FA login submissions.
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> LoginWith2FA(LoginWith2FAViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _signInManager.GetTwoFactorAuthenticationUserAsync();
        if (user == null)
            return Redirect($"{_configuration["Authentication:OIDCServer"]}{model.ReturnUrl}");

        var result = await _signInManager.TwoFactorSignInAsync(TokenOptions.DefaultEmailProvider, model.TwoFactorCode, model.RememberMe, rememberClient: false);

        if (result.Succeeded)
        {
            if (!string.IsNullOrEmpty(model.ReturnUrl))
            {
                var ignoreHub = _configuration.GetValue<bool>("Authentication:IgnoreHub");
                if (ignoreHub)
                {
                    return Redirect($"{_configuration["Authentication:OIDCServer"]}{model.ReturnUrl}");
                }
                else
                {
                    var hubUrl = _configuration["Authentication:OIDCHub"];
                    var originalReturnUrl = model.ReturnUrl ?? "/";
                    return Redirect($"{hubUrl}?returnUrl={Uri.EscapeDataString(originalReturnUrl)}");
                }
            }
        }

        if (result.IsLockedOut)
            TempData["Message"] = "Your account is locked. Please try again later.";

        ModelState.AddModelError(string.Empty, "Invalid code.");
        return View(model);
    }
    /// <summary>
    /// Resends the 2FA code to the user's email.
    /// </summary>
    /// <param name="returnUrl"></param>
    /// <param name="rememberMe"></param>
    /// <returns></returns>
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Resend2FACode(string returnUrl, bool rememberMe)
    {
        var user = await _signInManager.GetTwoFactorAuthenticationUserAsync();
        if (user == null)
            return Redirect($"{_configuration["Authentication:OIDCServer"]}{returnUrl}");

        var code = await _userManager.GenerateTwoFactorTokenAsync(user, TokenOptions.DefaultEmailProvider);
        var template = await GetTemplate("otp-email");
        template = template.Replace("{{Email}}", user.Email).Replace("{{code}}", code);
        await _emailSender.SendEmailAsync(user.Email!, "Your Two-Factor Authentication (2FA) Code", template);

        return Ok(new { message = "Code sent successfully" });
    }
    #endregion Login and 2FA

    #region Reset Password
    /// <summary>
    /// Reset Password
    /// </summary>
    /// <param name="token"></param>
    /// <param name="email"></param>
    /// <returns></returns>
    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> ResetPassword(string token, string email, string returnUrl)
    {
        if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
        {
            return BadRequest("Invalid password reset link.");
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return BadRequest("Invalid password reset link.");
        }

        string redirectPart = GetQueryPart(returnUrl, "redirect_uri=");
        var redirectTo = Uri.UnescapeDataString(redirectPart.Replace("redirect_uri=", ""));
        if (Uri.TryCreate(redirectTo, UriKind.Absolute, out var uri))
        {
            redirectTo = $"{uri.Scheme}://{uri.Host}" + (uri.IsDefaultPort ? "" : $":{uri.Port}");
        }
        var model = new ResetPasswordViewModel
        {
            Token = token,
            Email = email,
            ReturnUrl = redirectPart
        };

        return View(model);
    }
    /// <summary>
    /// Renders the password reset view.
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    [HttpPost, AllowAnonymous]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            TempData["Message"] = "Your password has been reset successfully.";
            return View(model);
        }

        var apiUrl = $"{_configuration["Authentication:OIDCServer"]}/api/email/password/reset";
        var payload = new
        {
            email = model.Email,
            token = model.Token,
            newpassword = model.Password,
            confirmPassword = model.ConfirmPassword,
            returnUrl = model.ReturnUrl
        };

        var httpClient = _httpClientFactory.CreateClient("ApiClient");
        var response = await httpClient.PutAsJsonAsync(apiUrl, payload);
        if (response.IsSuccessStatusCode)
        {
            string redirectPart = GetQueryPart(model.ReturnUrl, "redirect_uri=");
            var redirectTo = Uri.UnescapeDataString(redirectPart.Replace("redirect_uri=", ""));
            if (Uri.TryCreate(redirectTo, UriKind.Absolute, out var uri))
            {
                redirectTo = $"{uri.Scheme}://{uri.Host}" + (uri.IsDefaultPort ? "" : $":{uri.Port}");
            }
            TempData["Message"] = "Your password has been reset successfully.";
            return Redirect(redirectTo);
        }
        else
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", $"Reset failed: {errorContent}");
            return View(model);
        }
    }
    /// <summary>
    /// Get Request Password Reset
    /// </summary>
    /// <returns></returns>
    [HttpGet, AllowAnonymous]
    public IActionResult RequestPasswordReset(string returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        var model = new RequestPasswordResetViewModel
        {
            ReturnUrl = returnUrl
        };
        return View(model);
    }
    /// <summary>
    /// Post Request Password Reset
    /// </summary>
    /// <param name="email"></param>
    /// <param name="returnUrl"></param>
    /// <returns></returns>
    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> RequestPasswordReset(RequestPasswordResetViewModel model)
    {
        if (string.IsNullOrEmpty(model.Email) || !ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            TempData["Message"] = "A password reset link has been sent to your registered email.";
            return View(model);
        }

        var apiUrl = $"{_configuration["Authentication:OIDCServer"]}/api/email/password/reset/request";
        var httpClient = _httpClientFactory.CreateClient("ApiClient");
        var response = await httpClient.PostAsJsonAsync(apiUrl, new { Email = model.Email, returnUrl = model.ReturnUrl });
        if (response.IsSuccessStatusCode)
        {
            TempData["Message"] = "A password reset link has been sent to your registered email.";
        }
        else
        {
            ModelState.AddModelError("", "There was an error sending the reset link. Please try again.");
        }

        return View(model);
    }
    #endregion Reset Password

    #region Accept Invitation
    /// <summary>
    /// Accept Invitation
    /// </summary>
    /// <param name="token"></param>
    /// <param name="email"></param>
    /// <returns></returns>
    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> AcceptInvite(string token, string email, string returnUrl)
    {
        if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
        {
            return BadRequest("Invalid invite link.");
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user != null && user.EmailConfirmed)
        {
            TempData["Message"] = "Invalid or Expired invite link";
            return Redirect($"{returnUrl}");
        }

        var model = new AcceptInvitationViewModel
        {
            Token = token,
            Email = email,
            ReturnUrl = returnUrl
        };
        return View(model);
    }
    /// <summary>
    /// Handles user invitation acceptance.
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    [HttpPost, AllowAnonymous]
    public async Task<IActionResult> AcceptInvite(AcceptInvitationViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            TempData["Message"] = "Invalid or Expired invite link";
            return View(model);
        }

        if (user.EmailConfirmed)
        {
            TempData["Message"] = "Invalid or Expired invite link";
            return View(model);
        }

        var apiUrl = $"{_configuration["Authentication:OIDCServer"]}/api/email/invitation/accept";
        var httpClient = _httpClientFactory.CreateClient("ApiClient");
        var response = await httpClient.PostAsJsonAsync(apiUrl, model);
        if (response.IsSuccessStatusCode && !string.IsNullOrWhiteSpace(model.ReturnUrl))
        {
            TempData["Message"] = "Welcome! You’ve successfully joined";
            return Redirect($"{model.ReturnUrl}");
        }
        else
        {
            TempData["Message"] = "Invalid or Expired invite link";
            var error = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", error);
            return View(model);
        }
    }
    #endregion Accept Invitation
    #region UnAuthorized
    [HttpGet]
    public async Task<IActionResult> AccessDenied()
    {
        return View();
    }
    #endregion UnAuthorized
    #region Generic Methods 
    /// <summary>
    /// 
    /// </summary>
    /// <param name="templateName"></param>
    /// <returns></returns>
    public async Task<string> GetTemplate(string templateName)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var resourceName = $"AuthApp.UI.Templates.Email.{templateName}.html";
        using var stream = assembly.GetManifestResourceStream(resourceName);
        if (stream == null)
            return string.Empty;

        using var reader = new StreamReader(stream);
        return await reader.ReadToEndAsync();
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="url"></param>
    /// <param name="part"></param>
    /// <returns></returns>
    public string GetQueryPart(string url, string part)
    {
        string redirectPart = "";
        int startIndex = url.IndexOf(part);
        if (startIndex >= 0)
        {
            redirectPart = url.Substring(startIndex);
            int endIndex = redirectPart.IndexOf('&');
            if (endIndex >= 0)
            {
                redirectPart = redirectPart.Substring(0, endIndex);
            }
        }
        return redirectPart;
    }
    #endregion Generic Methods
}