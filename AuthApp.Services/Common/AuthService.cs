using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using AuthApp.DBL.Stores;
using AuthApp.Core.Exceptions;
using AuthApp.DBL.Entities;
using AuthApp.Core.Settings;
using AuthApp.Core.Consts;
using AuthApp.Resources;
using AuthApp.Services.Interfaces;
using AuthApp.Core.Models.Auth;
using AuthApp.Core.Models.User;
using AuthApp.Core.Utilities.Cipher;
using AuthApp.Core.Utilities.General;
using System.Linq;

namespace AuthApp.Services.Common
{
    public class AuthService : IAuthService
    {
        private readonly ApiSettings _apiSettings;
        private readonly UserStore _userStore;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IAppResourceAccessor _appResourceAccessor;
        private readonly IGeneralUtilities _generalUtilities;

        public AuthService(IOptions<ApiSettings> apiSettings, IHttpContextAccessor httpContextAccessor, UserStore userStore, IAppResourceAccessor appResourceAccessor, IGeneralUtilities generalUtilities)
        {
            _apiSettings = apiSettings.Value;
            _userStore = userStore;
            _httpContextAccessor = httpContextAccessor;
            _appResourceAccessor = appResourceAccessor;
            _generalUtilities = generalUtilities;
        }
        public async Task<UserDetailModel> SignUp(SignUpRequestModel model)
        {
            //Validate
            var hasUser = await _userStore.HasUser(model.Emailaddress);
            if (hasUser)
            {
                throw new ApiException(_appResourceAccessor.GetResource("SignIn:UserAlreadyExists"));
            }

            //Genrate hash and add user
            var (hash, salt) = CipherUtils.GenerateHash(model.Password);
            return new UserDetailModel
            {
                Firstname = model.Firstname,
                Lastname = model.Lastname,
                PhoneNumber = model.Mobilenumber,
            };
        }
        public async Task<SignInResponseModel> SignIn(SignInModel model)
        {
            return null; // This method is not implemented in the provided code snippet.
        }
        public async Task<SignInResponseModel> RefreshToken()
        {
            return null; // This method is not implemented in the provided code snippet.
        }
        private TokenModel SetJwtToken(HttpContext httpContext, string role, string email, int userId, int? priority, DateTime? experationTime = null)
        {
            //_httpContextAccessor.HttpContext.Response.Cookies.Delete(AuthOptions.CookieKey);
            var now = DateTime.UtcNow;
            var claims = new List<Claim>
            {
                new Claim(ClaimsIdentity.DefaultNameClaimType, email),
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            };

            if (!string.IsNullOrEmpty(role))
            {
                claims.Add(new Claim(ClaimsIdentity.DefaultRoleClaimType, role));
            }

            if (priority.HasValue)
            {
                claims.Add(new Claim(AuthOptions.Priority, priority?.ToString()));
            }

            claims.Add(new Claim(AuthOptions.Environment, (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development")));

            experationTime = experationTime ?? now.Add(TimeSpan.FromMinutes(AuthOptions.Lifetime));

            var claimsIdentity = new ClaimsIdentity(claims, "Token", ClaimsIdentity.DefaultNameClaimType, ClaimsIdentity.DefaultRoleClaimType);
            var jwt = new JwtSecurityToken(
                AuthOptions.Issuer,
                _apiSettings.AppUrl,
                claimsIdentity.Claims,
                notBefore: now,
                experationTime,
                signingCredentials: new SigningCredentials(CipherUtils.GetSymmetricSecurityKey(AuthOptions.SecurityKey), SecurityAlgorithms.HmacSha256)
            );

            return new TokenModel
            {
                Access_Token = new JwtSecurityTokenHandler().WriteToken(jwt),
                ExpirationTime = experationTime
            };
        }
    }
}
