using AuthApp.Api.Controllers.Base;
using AuthApp.Api.Models;
using AuthApp.Core.Consts;
using AuthApp.Core.Models.ClientAuth;
using AuthApp.Core.Utilities.Auth;
using AuthApp.Resources;
using AuthApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthApp.Api.Controllers
{

    /// <summary>
    /// 
    /// </summary>
    [Route("api/auth-app"), Tags("Master Data")]

    public class AuthAppController : ApiControllerBase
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
        public AuthAppController(IMasterDataService masterDataService, IAppResourceAccessor appResourceAccessor, IUserContextAccessor userContextAccessor)
        {
            _masterDataService = masterDataService;
            _appResourceAccessor = appResourceAccessor;
            _userContextAccessor = userContextAccessor;
        }
        #region Client Auth App
        /// <summary>
        /// Add Or Update Auth App
        /// </summary>
        /// <param name="model">Add or Update Auth App </param>
        /// <returns>ResponseViewModel</returns>
        [HttpPost]
        [AuthorizeAttribute(RoleTypes.SuperAdmin)]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<int>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<object>))]
        public async Task<IActionResult> AddorUpdateAuthApp([FromBody] ClientAuthAppRequestModel model)
        {

            var result = await _masterDataService.AddorUpdateAuthApp(model);
            return Success(result);

        }
        /// <summary>
        /// Delete Auth App
        /// </summary>
        /// <param name="id">Delete Auth App</param>
        /// <returns>ResponseViewModel</returns>
        [HttpDelete]
        [AuthorizeAttribute(RoleTypes.SuperAdmin)]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<bool>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<object>))]
        public async Task<IActionResult> DeleteAuthApp(int id)
        {
            var result = await _masterDataService.DeleteAuthApp(id);
            return Success(result);
        }
        /// <summary>
        /// Get Auth Apps
        /// </summary>
        /// <param name="filter"></param>
        /// <returns>ResponseViewModel</returns>
        [HttpPost("list")]
        [AuthorizeAttribute(RoleTypes.Admin, RoleTypes.User)]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PagedResponse<ClientAuthAppListModel>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<object>))]
        public async Task<IActionResult> GetAllAuthApp([FromBody] ClientAuthAppFilterModel filter)
        {
            var result = await _masterDataService.GetAllAuthApp(filter);
            return result == null && result?.TotalRecords == 0 ? Warning<string>(_appResourceAccessor.GetResource("General:NoRecordsAvailable")) : Success(result?.ClientAuthAppRecords, filter.Pagination, result?.TotalRecords ?? 0);
        }
        /// <summary>
        /// Get Auth App By Client Id
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet, AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<string>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<object>))]
        public async Task<IActionResult> GetAuthAppByClientId(string clientId)
        {
            var result = await _masterDataService.GetAuthAppByClientId(clientId);
            return Success(result);
        }
        #endregion Client Auth App
    }
}
