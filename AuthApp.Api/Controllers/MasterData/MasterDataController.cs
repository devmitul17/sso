using AuthApp.Api.Controllers.Base;
using AuthApp.Api.Models;
using AuthApp.Api.Models.EmailTemplate;
using AuthApp.Core.Consts;
using AuthApp.Core.Models.EmailTemplate;
using AuthApp.Core.Models.UserApp;
using AuthApp.Core.Models.UserGroup;
using AuthApp.Core.Utilities.Auth;
using AuthApp.Resources;
using AuthApp.Services.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace AuthApp.Api.Controllers.MasterData;

/// <summary>
/// 
/// </summary>
[Route("api/master-data"), Tags("Master Data"), AuthorizeAttribute(RoleTypes.Admin)]
public class MasterDataController : ApiControllerBase
{
    private readonly IAppResourceAccessor _appResourceAccessor;
    private readonly IUserContextAccessor _userContextAccessor;
    private readonly IMasterDataService _masterDataService;
    /// <summary>
    /// 
    /// </summary>
    /// <param name="masterDataService"></param>
    /// <param name="appResourceAccessor"></param>
    /// <param name="userContextAccessor"></param>
    public MasterDataController(IMasterDataService masterDataService, IAppResourceAccessor appResourceAccessor, IUserContextAccessor userContextAccessor)
    {
        _masterDataService = masterDataService;
        _appResourceAccessor = appResourceAccessor;
        _userContextAccessor = userContextAccessor;
    }

    #region Email Template
    /// <summary>
    /// Add Or Update Email Template
    /// </summary>
    /// <param name="model">Add Email </param>
    /// <returns>ResponseViewModel</returns>
    [HttpPost("email-template")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<int>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<object>))]
    public async Task<IActionResult> AddorUpdateEmailTemplate([FromBody] EmailTemplateRequestModel model)
    {
        var result = await _masterDataService.AddOrUpdateEmailTemplate(model);
        return Success(result);
    }
    /// <summary>
    /// Delete Email Template
    /// </summary>
    /// <param name="id">Delete Email Template</param>
    /// <returns>ResponseViewModel</returns>
    [HttpDelete("email-template")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<bool>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<object>))]
    public async Task<IActionResult> DeleteEmailTemplate(int id)
    {
        var result = await _masterDataService.DeleteEmailTemplate(id);
        return Success(result);
    }
    /// <summary>
    /// Get email templates
    /// </summary>
    /// <param name="filter"></param>
    /// <returns>ResponseViewModel</returns>
    [HttpPost("email-template/list")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PagedResponse<EmailTemplateListModel>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<object>))]
    public async Task<IActionResult> GetAllEmailTemplate([FromBody] EmailTemplateFilterModel filter)
    {
        var result = await _masterDataService.GetAllEmailTemplate(filter);
        return result == null && result?.TotalRecords == 0 ? Warning<string>(_appResourceAccessor.GetResource("General:NoRecordsAvailable")) : Success(result?.EmailTemplateRecords, filter.Pagination, result?.TotalRecords ?? 0);
    }
    #endregion Email Template
}