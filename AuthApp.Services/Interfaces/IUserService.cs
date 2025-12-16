using AuthApp.Core.Models.User;
using AuthApp.Core.Models.UserGroup;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace AuthApp.Services.Interfaces;

/// <summary>
/// Service interface for managing user-related operations.
/// </summary>
public interface IUserService
{
    #region User Management
    /// <summary>
    /// Checks if a user exists based on the provided username (email).
    /// </summary>
    /// <param name="userName"></param>
    /// <returns></returns>
    Task<bool> HasUser(string userName);
    /// <summary>
    /// Adds or updates user registration details.
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    Task<(Guid? userId, bool mailFlag, string message)?> AddorUpdateUserRegistration(UserRegistrationModel model);
    /// <summary>
    /// Deletes a user detail based on the provided ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Task<bool> DeleteUserDetail(Guid id);
    /// <summary>
    /// Get a single user detail based on the provided ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Task<UserResponseModel> GetUserDetails(Guid id);
    /// <summary>
    /// Retrieves user details based on the provided email address.
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    Task<UserDetailListModel> GetAllUserDetails(UserDetailFilterModel model);
    /// <summary>
    /// Retrieves user roles based on the loggedIn User Role.
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    Task<UserRoleListModel> GetAllUserRoles(UserRoleFilterModel model);
    /// <summary>
    /// Retrieves a list of application names associated with the user ID.
    /// </summary>
    /// <returns></returns>
    Task<IEnumerable<string>> GetUseAppsByUserId(string userId);
    #endregion User Management
    #region User Invitation and Password Reset
    /// <summary>
    /// User Invitation Link based on User Id
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    Task<bool> SendUserInvitationLink(UserInvitationLinkRequestModel model);
    /// <summary>
    /// Get all roles
    /// </summary>
    /// <returns></returns>
    Task<IEnumerable<RoleModel>> GetUserRoles();
    /// <summary>
    /// Reset Password based on Login Id
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    Task<(bool result, string message)> ResetPassword(ResetPasswordModel model);
    /// <summary>
    /// Reset Password Link based on User Id
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    Task<bool> SendPasswordResetLink(PasswordResetLinkRequestModel model);
    /// <summary>
    /// Retrieves application groups associated with a specific user ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Task<IEnumerable<UserAppGroupRequestModel>> GetUserAppGroupsAsync(string id);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    Task<(bool result, string message)> AcceptInvitation(AcceptInvitationModel model);
    /// <summary>
    /// Imports users from a CSV stream and returns a list of error messages, if any.
    /// </summary>
    /// <param name="stream"></param>
    /// <returns></returns>
    Task<List<string>> ImportUsersFromCsvAsync(Stream stream);
    /// <summary>
    /// Imports users from an Excel stream and returns a list of error messages, if any.
    /// </summary>
    /// <param name="stream"></param>
    /// <returns></returns>
    Task<List<string>> ImportUsersFromExcelAsync(Stream stream);
    #endregion User Invitation and Password Reset
}
