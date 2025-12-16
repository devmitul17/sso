using AuthApp.Api.Controllers.Base;
using AuthApp.Api.Models;
using AuthApp.Core.Consts;
using AuthApp.Core.Models.User;
using AuthApp.Resources;
using AuthApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace AuthApp.Api.Controllers;

/// <summary>
/// 
/// </summary>
[Tags("Users"), Authorize(RoleTypes.Admin)]

public class UserController : ApiControllerBase
{
    private readonly IUserService _userService;
    private readonly IAppResourceAccessor _appResourceAccessor;

    /// <summary>
    /// UserController constructor
    /// </summary>
    /// <param name="userService"></param>
    /// <param name="appResourceAccessor"></param>
    public UserController(IUserService userService, IAppResourceAccessor appResourceAccessor)
    {
        _userService = userService;
        _appResourceAccessor = appResourceAccessor;
    }

    #region User Management
    /// <summary>
    /// Get User Information
    /// </summary>
    /// <returns></returns>
    [HttpGet("~/connect/userinfo"), ApiExplorerSettings(IgnoreApi = true)]
    public IActionResult GetUserInformation()
    {
        var user = User;
        if (user?.Identity?.IsAuthenticated == false)
            return Unauthorized();

        var d = new
        {
            sub = user?.FindFirst(Claims.Subject)?.Value,
            name = user?.FindFirst(Claims.Name)?.Value,
            email = user?.FindFirst(Claims.Email)?.Value,
            roles = user?.FindAll(Claims.Role).Select(r => r.Value)
        };

        return Ok(d);
    }
    /// <summary>
    /// Add User or Update User
    /// </summary>
    /// <param name="model">Register or update User</param>
    /// <returns>ResponseViewModel</returns>
    [HttpPost("detail")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<Guid?>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<bool>))]
    public async Task<IActionResult> AddorUpdateUserRegistration([FromBody] UserRegistrationModel model)
    {
        var result = await _userService.AddorUpdateUserRegistration(model);
        return result?.userId == null
                ? Error(result?.message ?? _appResourceAccessor.GetResource("General:ErrorUpsertRecords"))
                : Success(new { 
                    userId = result?.userId,
                    mailFlag = result?.mailFlag,
                    resultMessage = result?.message
                });
    }
    /// <summary>
    /// Delete User Detail
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpDelete("detail/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<bool>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<bool>))]
    public async Task<IActionResult> DeleteUserDetail([FromRoute] Guid id)
    {
        return Success(await _userService.DeleteUserDetail(id));
    }
    /// <summary>
    /// Get Single User Details
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet("detail/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<UserResponseModel>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<object>))]
    public async Task<IActionResult> GetUserDetails([FromRoute] Guid id)
    {
        var result = await _userService.GetUserDetails(id);
        return (result == null ? Warning<string>(_appResourceAccessor.GetResource("General:NoRecordsAvailable")) : Success(result));
    }
    /// <summary>
    /// Get All User Details
    /// </summary>
    /// <param name="filter"></param>
    /// <returns></returns>
    [HttpPost("list")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PagedResponse<UserDetailListModel>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<object>))]
    public async Task<IActionResult> GetAllUserDetails([FromBody] UserDetailFilterModel filter)
    {
        var result = await _userService.GetAllUserDetails(filter);
        return (result == null && result?.TotalRecords == 0 ? Warning<string>(_appResourceAccessor.GetResource("General:NoRecordsAvailable")) : Success(result?.Records, filter.Pagination, (result?.TotalRecords ?? 0)));
    }
    /// <summary>
    /// Get All User Roles with filters like pagination, search text etc.
    /// </summary>
    /// <param name="filter"></param>
    /// <returns></returns>
    [HttpPost("role")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PagedResponse<UserRoleListModel>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<bool>))]
    public async Task<IActionResult> GetAllUserRoles([FromBody] UserRoleFilterModel filter)
    {
        var result = await _userService.GetAllUserRoles(filter);
        return (result == null && result?.TotalRecords == 0 ? Warning<string>(_appResourceAccessor.GetResource("General:NoRecordsAvailable")) : Success(result?.RoleRecords, filter.Pagination, (result?.TotalRecords ?? 0)));
    }
    /// <summary>
    /// Get All User Roles
    /// </summary>
    /// <returns></returns>
    [HttpGet("role")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<IEnumerable<RoleModel>>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<bool>))]
    public async Task<IActionResult> GetUserRoles()
    {
        var result = await _userService.GetUserRoles();
        return (result != null && result.Any() ? Success(result) : Warning<string>(_appResourceAccessor.GetResource("General:NoRecordsAvailable")));
    }
    /// <summary>
    /// Get User Apps by User Id
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    [HttpGet("apps/{userId}"), AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<IEnumerable<string>>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<bool>))]
    public async Task<IActionResult> GetUseAppsByUserId(string userId)
    {
        var result = await _userService.GetUseAppsByUserId(userId);
        return (result != null && result.Any() ? Success(result) : Warning<string>(_appResourceAccessor.GetResource("General:NoRecordsAvailable")));
    }
    /// <summary>
    /// Import Users from CSV or Excel file
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<IEnumerable<string>>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<bool>))]
    [HttpPost("import")]
    public async Task<IActionResult> ImportUsers(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return Error(_appResourceAccessor.GetResource("General:ErrorUpsertRecords"));

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        List<string> results;
        using var stream = file.OpenReadStream();
        if (extension == ".csv")
        {
            results = await _userService.ImportUsersFromCsvAsync(stream);
        }
        else if (extension == ".xlsx")
        {
            results = await _userService.ImportUsersFromExcelAsync(stream);
        }
        else
        {
            return Error(_appResourceAccessor.GetResource("General:ErrorUpsertRecords"));
        }

        return Success(results);
    }
    #endregion User Management
}
