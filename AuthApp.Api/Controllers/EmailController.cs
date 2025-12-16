using AuthApp.Api.Controllers.Base;
using AuthApp.Api.Models;
using AuthApp.Core.Consts;
using AuthApp.Core.Models.User;
using AuthApp.Resources;
using AuthApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthApp.Api.Controllers;

/// <summary>
/// 
/// </summary>
[Tags("Users"), Authorize(RoleTypes.Admin)]

public class EmailController : ApiControllerBase
{
    private readonly IUserService _userService;
    private readonly IAppResourceAccessor _appResourceAccessor;

    /// <summary>
    /// UserController constructor
    /// </summary>
    /// <param name="userService"></param>
    /// <param name="appResourceAccessor"></param>
    public EmailController(IUserService userService, IAppResourceAccessor appResourceAccessor)
    {
        _userService = userService;
        _appResourceAccessor = appResourceAccessor;
    }

    #region User Invitation 
    /// <summary>
    /// Send User Invitation Link
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    [HttpPost("invitation")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<bool>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<object>))]
    public async Task<IActionResult> SendUserInvitationLink([FromBody] UserInvitationLinkRequestModel model)
    {
        var result = await _userService.SendUserInvitationLink(model);
        return result ? Success(result) : Error(_appResourceAccessor.GetResource("SendInvitation:ErrorWhileSending"));
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    [HttpPost("invitation/accept"), AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<(bool result, string message)>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<object>))]
    public async Task<IActionResult> AcceptInvitation([FromBody] AcceptInvitationModel model)
    {
        var result = await _userService.AcceptInvitation(model);
        return result.result ? Success(result.message) : Error(result.message);
    }
    #endregion User Invitation
    #region Password Reset
    /// <summary>
    /// Change Password for the user based on the reset password code and new password.
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    [HttpPut("password/reset"), AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<(bool result, string message)>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<object>))]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordModel model)
    {
        var result = await _userService.ResetPassword(model);
        return result.result ? Success(result.message) : Error(result.message);
    }
    /// <summary>
    /// Send Email Link
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    [HttpPost("password/reset/request"), AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<bool>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<object>))]
    public async Task<IActionResult> SendPasswordResetLink([FromBody] PasswordResetLinkRequestModel model)
    {
        var result = await _userService.SendPasswordResetLink(model);
        return Success(result);
    }
    #endregion Password Reset
}
