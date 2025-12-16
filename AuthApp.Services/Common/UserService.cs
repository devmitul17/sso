using AuthApp.Core.Consts;
using AuthApp.Core.Exstensions;
using AuthApp.Core.Models.Email;
using AuthApp.Core.Models.User;
using AuthApp.Core.Models.UserGroup;
using AuthApp.Core.Utilities.Auth;
using AuthApp.DBL.Entities;
using AuthApp.DBL.Stores;
using AuthApp.Resources;
using AuthApp.Services.Interfaces;
using AutoMapper;
using ClosedXML.Excel;
using CsvHelper;
using CsvHelper.Configuration;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Formats.Asn1;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace AuthApp.Services.Common;
/// <summary>
/// Service for managing user-related operations.
/// </summary>
public class UserService : IUserService
{
    private readonly UserStore _userStore;
    private readonly MasterDataStore _masterDataStore;
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<Role> _roleManager;

    private readonly IMapper _mapper;
    private readonly IEmailSender _emailSender;
    private readonly IConfiguration _configuration;
    private readonly IUserContextAccessor _userContextAccessor;
    private readonly IAppResourceAccessor _appResourceAccessor;

    private readonly int _maxParallelEmails = 10;

    /// <summary>
    /// Constructor to initialize dependencies.
    /// </summary>
    /// <param name="mapper"></param>
    /// <param name="userStore"></param>
    /// <param name="emailService"></param>
    /// <param name="userContextAccessor"></param>
    /// <param name="configuration"></param>
    /// <param name="roleManager"></param>
    /// <param name="userManager"></param>
    /// <param name="appResourceAccessor"></param>
    public UserService(IMapper mapper, UserStore userStore, IEmailSender emailService, IUserContextAccessor userContextAccessor, IConfiguration configuration,
        RoleManager<Role> roleManager, UserManager<User> userManager, MasterDataStore masterDataStore, IAppResourceAccessor appResourceAccessor)
    {
        _mapper = mapper;
        _userStore = userStore;
        _emailSender = emailService;
        _configuration = configuration;
        _roleManager = roleManager;
        _userContextAccessor = userContextAccessor;
        _userManager = userManager;
        _masterDataStore = masterDataStore;
        _appResourceAccessor = appResourceAccessor;
    }
    #region User Management
    /// <summary>
    /// Get the user details based on the email address.
    /// </summary>
    /// <param name="email"></param>
    /// <returns></returns>
    public async Task<bool> HasUser(string email)
    {
        return await _userStore.HasUser(email);
    }
    /// <summary>
    /// Get the user ID based on the email address.
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    public async Task<(Guid? userId, bool mailFlag, string message)?> AddorUpdateUserRegistration(UserRegistrationModel model)
    {
        var exists = await _userManager.FindByEmailAsync(model.Email);
        if (exists != null && (model.Id == null || exists.Id != model.Id.ToString()))
            return (null, false, _appResourceAccessor.GetResource("SignIn:UserAlreadyExists"));

        var data = await _userStore.AddorUpdateUserRegistration(model);
        if (data == null)
            return (null, false, _appResourceAccessor.GetResource("User:CreationFailed"));

        var user = await _userManager.FindByIdAsync(data.ToString());
        var mailFlag = false;
        if (model?.Id == null && data != null && user?.EmailConfirmed == false)
        {
            mailFlag = await SendUserInvitationLink(new UserInvitationLinkRequestModel
            {
                Email = user?.Email,
            });
        }
        var resultMessage = mailFlag ? _appResourceAccessor.GetResource("User:CreationSuccessWithEmail") : _appResourceAccessor.GetResource("User:CreationSuccessWithoutEmail");
        return (data, mailFlag, resultMessage);
    }
    /// <summary>
    /// Update the password for the user based on the reset password code and new password.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<bool> DeleteUserDetail(Guid id)
    {
        return await _userStore.DeleteUserDetail(id);
    }
    /// <summary>
    /// Get Single user details based on provided id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<UserResponseModel> GetUserDetails(Guid id)
    {
        var data = await _userStore.GetUserDetails(id);
        data.UserName = data.UserDetails.FullName;
        return _mapper.Map<UserResponseModel>(data);
    }
    /// <summary>
    /// Get all user details based on the filter criteria.
    /// </summary>
    /// <param name="filter"></param>
    /// <returns></returns>
    public async Task<UserDetailListModel> GetAllUserDetails(UserDetailFilterModel filter)
    {
        var data = await _userStore.GetAllUserDetails(filter);
        var totalRecords = 0;
        if (filter.Pagination != null && filter.Pagination.PageNumber > 0 && filter.Pagination.PageSize > 0)
        {
            totalRecords = data?.Count() ?? 0;
            data = data?.Skip((filter.Pagination.PageNumber - 1) * filter.Pagination.PageSize).Take(filter.Pagination.PageSize);
        }
        return new UserDetailListModel
        {
            Records = _mapper.Map<List<UserResponseModel>>(data),
            TotalRecords = totalRecords
        };
    }
    /// <summary>
    /// Get all roles as per user loggedIn role.
    /// </summary>
    /// <param name="filter"></param>
    /// <returns></returns>
    public async Task<UserRoleListModel> GetAllUserRoles(UserRoleFilterModel filter)
    {
        var allRoles = await _roleManager.Roles.AsNoTracking().ToListAsync();
        var filteredRoles = allRoles
            .Where(r => Enum.TryParse<RoleTypes>(r.Name, out var roleType) &&
                        (int)roleType >= (int)_userContextAccessor.UserRole)
            .ToList();

        var totalRecords = filteredRoles.Count;

        if (filter.Pagination?.PageNumber > 0 && filter.Pagination.PageSize > 0)
        {
            filteredRoles = filteredRoles
                .Skip((filter.Pagination.PageNumber - 1) * filter.Pagination.PageSize)
                .Take(filter.Pagination.PageSize)
                .ToList();
        }

        return new UserRoleListModel
        {
            RoleRecords = _mapper.Map<List<RoleModel>>(filteredRoles),
            TotalRecords = totalRecords
        };
    }
    /// <summary>
    /// Get all roles
    /// </summary>
    /// <returns></returns>
    public async Task<IEnumerable<RoleModel>> GetUserRoles()
    {
        var allRoles = await _roleManager.Roles.AsNoTracking().ToListAsync();
        var data = allRoles.Where(r => Enum.TryParse<RoleTypes>(r.Name, out var roleType) &&
                                       (int)roleType >= (int)_userContextAccessor.UserRole).ToList();
        return data.Select(x => _mapper.Map<RoleModel>(x));
    }
    /// <summary>
    /// Get application groups associated with a specific user ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<IEnumerable<UserAppGroupRequestModel>> GetUserAppGroupsAsync(string id)
    {
        var data = await _userStore.GetUserAppGroupsAsync(id);
        return _mapper.Map<IEnumerable<UserAppGroupRequestModel>>(data);
    }
    /// <summary>
    /// Get a list of application names associated with the specified user ID.
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    public async Task<IEnumerable<string>> GetUseAppsByUserId(string userId)
    {
        return await _userStore.GetUseAppsByUserId(userId);
    }
    #endregion User Management
    #region Password Reset
    /// <summary>
    /// <summary>
    /// Resets the password for the currently logged-in user.
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    public async Task<(bool result, string message)> ResetPassword(ResetPasswordModel model)
    {
        if (model == null)
            return (false, "Invalid invitation data provided.");

        if (string.IsNullOrWhiteSpace(model.Email))
            return (false, "Email address is required to accept the invitation.");

        if (string.IsNullOrWhiteSpace(model.Token))
            return (false, "Verification token is missing or invalid.");

        if (string.IsNullOrWhiteSpace(model.NewPassword))
            return (false, "Please provide a password to secure your account.");

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
            return (false, $"No account found for the email '{model.Email}'. Please check and try again.");

        var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
        if (result.Succeeded)
        {
            await _userManager.UpdateSecurityStampAsync(user); // logs out other sessions
            return (true, "Invitation accepted successfully. Your account is now active.");
        }
        else
            return (false, "Failed to set your password. Please ensure it meets the required criteria.");
    }
    /// <summary>
    ///  Sends a password reset link to the user's email based on the provided user ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<bool> SendPasswordResetLink(PasswordResetLinkRequestModel model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            return false;
        }

        var userName = user.UserDetails?.FirstName ?? user.UserName ?? user.Email;
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        if (string.IsNullOrEmpty(token))
        {
            return false;
        }
        var resetLink = $"{_configuration["Authentication:OIDCLogin"]}{_configuration["Authentication:ResetPasswordPath"]}?token={WebUtility.UrlEncode(token)}&email={WebUtility.UrlEncode(model.Email)}&returnUrl={WebUtility.UrlEncode(model.ReturnUrl)}";
        var template = await _masterDataStore.GetEmailTemplateByType((int)EmailType.ResetPassword);
        string htmlContent = await GetTemplate("forgot-password-email");
        var body = htmlContent?.Replace("{{InvitationBody}}", template.Body);
        body = body?.Replace("{{InviterName}}", userName).Replace("{{ResetLink}}", resetLink);
        var subject = template?.Subject ?? "Confirm Your Password Reset Request";
        await _emailSender.SendEmailAsync(user.Email, subject, body);
        return true;
    }
    #endregion Password Reset
    #region Invitation
    /// <summary>
    ///  Sends a user invitation link to the user's email based on the provided user ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<bool> SendUserInvitationLink(UserInvitationLinkRequestModel model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
            return false;

        var userName = user?.UserDetails?.FirstName ?? user.UserName ?? user.Email;
        var roles = await _userManager.GetRolesAsync(user);
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        if (string.IsNullOrEmpty(token))
            return false;

        if (!user.EmailConfirmed)
        {
            var apps = await GetUseAppsByUserId(user.Id);
            var appName = !roles.Contains(RoleTypes.Admin.GetEnumDescriptionAttribute()) ? apps?.FirstOrDefault() : _configuration["Authentication:AdminClient"];
            var t = await _masterDataStore.GetAuthAppByClient(appName);
            if (Uri.TryCreate(t?.RedirectUri, UriKind.Absolute, out var uri))
            {
                model.ReturnUrl = $"{uri.Scheme}://{uri.Host}" + (uri.IsDefaultPort ? "" : $":{uri.Port}");
            }
            var invitationLink = $"{_configuration["Authentication:OIDCLogin"]}{_configuration["Authentication:AccountAcceptInvitePath"]}?token={WebUtility.UrlEncode(token)}&email={WebUtility.UrlEncode(model.Email)}&returnUrl={WebUtility.UrlEncode(model.ReturnUrl)}";
            var inviterUser = await _userManager.FindByIdAsync(_userContextAccessor.UserId);
            var template = await _masterDataStore.GetEmailTemplateByType((int)EmailType.Invitation);
            string htmlContent = await GetTemplate("invitation-email");
            var body = htmlContent?.Replace("{{InvitationBody}}", template?.Body);
            body = body?.Replace("{{UserName}}", userName)
                       .Replace("{{InviterName}}", inviterUser?.UserName)
                       .Replace("{{AcceptUrl}}", invitationLink)
                       .Replace("{{InvitationLink}}", invitationLink);

            string subject = (template?.Subject ?? "You've been invited to a secure workspace by {{InviterName}}").Replace("{{InviterName}}", inviterUser?.UserName);
            await _emailSender.SendEmailAsync(user.Email, subject, body);
            return true;
        }
        else
            return false;
    }
    /// <summary>
    /// Accept Invitation
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    public async Task<(bool result, string message)> AcceptInvitation(AcceptInvitationModel model)
    {
        if (model == null)
            return (false, _appResourceAccessor.GetResource("AcceptInvitation:InvalidInvitation"));

        if (string.IsNullOrWhiteSpace(model.Email))
            return (false, _appResourceAccessor.GetResource("AcceptInvitation:EmailAddressRequired"));

        if (string.IsNullOrWhiteSpace(model.Token))
            return (false, _appResourceAccessor.GetResource("AcceptInvitation:VerificationTokenMissing"));

        if (string.IsNullOrWhiteSpace(model.Password))
            return (false, _appResourceAccessor.GetResource("AcceptInvitation:ProvidePassword"));

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
            return (false, _appResourceAccessor
                .GetResource("AcceptInvitation:NoAccountFound")
                .Replace("{model.Email}", model.Email));

        if (user.EmailConfirmed)
            return (false, _appResourceAccessor.GetResource("AcceptInvitation:InvitationLinkExpired"));

        var confirmResult = await _userManager.ConfirmEmailAsync(user, model.Token);
        if (!confirmResult.Succeeded)
            return (false, _appResourceAccessor.GetResource("AcceptInvitation:EmailConfirmationFailed"));

        if (await _userManager.HasPasswordAsync(user))
        {
            var removeResult = await _userManager.RemovePasswordAsync(user);
            if (!removeResult.Succeeded)
                return (false, _appResourceAccessor.GetResource("AcceptInvitation:FailedToRemoveExistingPassword"));
        }

        var addPasswordResult = await _userManager.AddPasswordAsync(user, model.Password);
        if (!addPasswordResult.Succeeded)
            return (false, _appResourceAccessor.GetResource("AcceptInvitation:FailedToSetPassword"));

        return (true, _appResourceAccessor.GetResource("AcceptInvitation:InvitationAccepted"));
    }
    /// <summary>
    /// Get Email template
    /// </summary>
    /// <param name="templateName"></param>
    /// <returns></returns>
    public async Task<string> GetTemplate(string templateName)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var resourceName = $"AuthApp.Services.Templates.Email.{templateName}.html";
        using var stream = assembly.GetManifestResourceStream(resourceName);
        if (stream == null)
            return string.Empty;

        using var reader = new StreamReader(stream);
        return await reader.ReadToEndAsync();
    }
    /// <summary>
    /// Prepare user invitations
    /// </summary>
    /// <param name="users"></param>
    /// <returns></returns>
    public async Task<List<UserInvitationData>> PrepareInvitationsAsync(List<User> users)
    {
        var inviterUser = await _userManager.FindByIdAsync(_userContextAccessor.UserId);
        var template = await _masterDataStore.GetEmailTemplateByType((int)EmailType.Invitation);
        string htmlContent = await GetTemplate("invitation-email");

        var invitations = new List<UserInvitationData>();

        foreach (var user in users)
        {
            var userName = user?.UserDetails?.FirstName ?? user.UserName ?? user.Email;
            var roles = await _userManager.GetRolesAsync(user);
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            var apps = await GetUseAppsByUserId(user.Id);
            var appName = !roles.Contains(RoleTypes.Admin.GetEnumDescriptionAttribute()) ? apps?.FirstOrDefault() : _configuration["Authentication:AdminClient"];

            var returnUrl = "";
            var t = await _masterDataStore.GetAuthAppByClient(appName);

            if (Uri.TryCreate(t?.RedirectUri, UriKind.Absolute, out var uri))
            {
                returnUrl = $"{uri.Scheme}://{uri.Host}" + (uri.IsDefaultPort ? "" : $":{uri.Port}");
            }

            var invitationLink = $"{_configuration["Authentication:OIDCLogin"]}{_configuration["Authentication:AccountAcceptInvitePath"]}?token={WebUtility.UrlEncode(token)}&email={WebUtility.UrlEncode(user.Email)}&returnUrl={WebUtility.UrlEncode(returnUrl)}";

            var body = htmlContent?.Replace("{{InvitationBody}}", template?.Body)
                                   ?.Replace("{{UserName}}", userName)
                                   ?.Replace("{{InviterName}}", inviterUser?.UserName)
                                   ?.Replace("{{AcceptUrl}}", invitationLink)
                                   ?.Replace("{{InvitationLink}}", invitationLink);

            var subject = (template?.Subject ?? "You've been invited to a secure workspace by {{InviterName}}")
                          .Replace("{{InviterName}}", inviterUser?.UserName);

            invitations.Add(new UserInvitationData
            {
                Email = user.Email,
                UserName = userName,
                InviterName = inviterUser?.UserName,
                InvitationLink = invitationLink,
                Subject = subject,
                Body = body
            });
        }

        return invitations;
    }
    /// <summary>
    /// Send bulk user invitation emails
    /// </summary>
    /// <param name="invitations"></param>
    /// <returns></returns>
    private async Task SendBulkUserInvitationEmailsAsync(List<UserInvitationData> invitations)
    {
        int maxParallel = 10;
        var throttler = new SemaphoreSlim(maxParallel);

        var tasks = invitations.Select(async invite =>
        {
            await throttler.WaitAsync();
            try
            {
                await _emailSender.SendEmailAsync(invite.Email, invite.Subject, invite.Body);
            }
            finally
            {
                throttler.Release();
            }
        });

        await Task.WhenAll(tasks);
    }
    /// <summary>
    /// Send bulk invitations
    /// </summary>
    /// <param name="users"></param>
    /// <returns></returns>
    private async Task SendBulkInvitationsAsync(List<User> users)
    {
        var invitations = await PrepareInvitationsAsync(users);
        await SendBulkUserInvitationEmailsAsync(invitations);
    }
    #endregion Invitation
    #region Import Users
    /// <summary>
    /// Imports users from an Excel stream and returns a list of error messages, if any.
    /// </summary>
    /// <param name="stream"></param>
    /// <returns></returns>
    public async Task<List<string>> ImportUsersFromExcelAsync(Stream stream)
    {
        var results = new List<string>();
        var usersToInvite = new List<User>();

        using var workbook = new XLWorkbook(stream);
        var worksheet = workbook.Worksheets.First();
        var rows = worksheet.RangeUsed().RowsUsed();

        // Map header names to column indices
        var headerRow = rows.First();
        var headers = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var cell in headerRow.Cells())
            headers[cell.GetString().Trim()] = cell.Address.ColumnNumber;

        foreach (var row in rows.Skip(1))
        {
            try
            {
                var importModel = new UserRegistrationCsvModel
                {
                    UserName = row.Cell(headers["UserName"]).GetString(),
                    PhoneNumber = row.Cell(headers["PhoneNumber"]).GetString(),
                    Email = row.Cell(headers["Email"]).GetString(),
                    RoleId = row.Cell(headers["RoleId"]).GetString(),
                    UserAppId = row.Cell(headers["UserAppId"]).GetString(),
                    UserAppGroupId = row.Cell(headers["UserAppGroupId"]).GetString(),
                    TwoFactorEnabled = row.Cell(headers["TwoFactorEnabled"]).GetBoolean()
                };

                var model = _mapper.Map<UserRegistrationModel>(importModel);
                var userId = await AddOrUpdateUserRegistrationForImport(model);
                if (userId == null)
                {
                    results.Add($"Failed to add/update: {model.Email}");
                    continue;
                }

                results.Add($"Success: {model.Email}");

                // Newly created user, get user entity and check email confirmed
                if (model.Id == null)
                {
                    var user = await _userManager.FindByIdAsync(userId.ToString());
                    if (user != null && !user.EmailConfirmed)
                        usersToInvite.Add(user);
                }
            }
            catch (Exception ex)
            {
                results.Add($"Error in row {row.RowNumber()}: {ex.Message}");
            }
        }

        // After all import rows processed, send bulk invitations
        if (usersToInvite.Any())
        {
            await SendBulkInvitationsAsync(usersToInvite);
        }

        return results;
    }
    /// <summary>
    /// Imports users from a CSV stream and returns a list of error messages, if any.
    /// </summary>
    /// <param name="stream"></param>
    /// <returns></returns>
    public async Task<List<string>> ImportUsersFromCsvAsync(Stream stream)
    {
        var results = new List<string>();
        var usersToInvite = new List<User>();

        using var reader = new StreamReader(stream);
        var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            TrimOptions = TrimOptions.Trim,
            IgnoreBlankLines = true,
            PrepareHeaderForMatch = args => args.Header.ToLower()
        });

        var records = csv.GetRecords<UserRegistrationCsvModel>().ToList();

        foreach (var record in records)
        {
            try
            {
                var model = _mapper.Map<UserRegistrationModel>(record);

                var userId = await AddOrUpdateUserRegistrationForImport(model);
                if (userId == null)
                {
                    results.Add($"Failed to add/update: {model.Email}");
                    continue;
                }

                results.Add($"Success: {model.Email}");

                // Check if newly created and email not confirmed
                if (model.Id == null) // new user
                {
                    var user = await _userManager.FindByIdAsync(userId.ToString());
                    if (user != null && !user.EmailConfirmed)
                    {
                        usersToInvite.Add(user);
                    }
                }
            }
            catch (Exception ex)
            {
                results.Add($"Error for {record.Email}: {ex.Message}");
            }
        }

        // Bulk send invitations
        if (usersToInvite.Any())
        {
            await SendBulkInvitationsAsync(usersToInvite);
        }

        return results;
    }
    /// <summary>
    /// Add or Update User Registration without sending emails
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    private async Task<Guid?> AddOrUpdateUserRegistrationForImport(UserRegistrationModel model)
    {
        return await _userStore.AddorUpdateUserRegistration(model);
    }
    #endregion Import Users
}