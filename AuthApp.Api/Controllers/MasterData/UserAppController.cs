using AuthApp.Api.Controllers.Base;
using AuthApp.Api.Models;
using AuthApp.Core.Consts;
using AuthApp.Core.Models.UserApp;
using AuthApp.Core.Models.UserGroup;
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
    [Route("api/user-app"), Tags("Master Data"), AuthorizeAttribute(RoleTypes.Admin)]
    public class UserAppController : ApiControllerBase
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
        public UserAppController(IMasterDataService masterDataService, IAppResourceAccessor appResourceAccessor, IUserContextAccessor userContextAccessor)
        {
            _masterDataService = masterDataService;
            _appResourceAccessor = appResourceAccessor;
            _userContextAccessor = userContextAccessor;
        }

        #region User App
        /// <summary>
        /// Add Or Update User App
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<int>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<bool>))]
        public async Task<IActionResult> AddorUpdateUserApp([FromBody] UserAppRequestModel model)
        {
            var result = await _masterDataService.AddOrUpdateUserApp(model);
            return Success(result);

        }
        /// <summary>
        /// Delete User App
        /// </summary>
        /// <param name="id">Delete UserApp</param>
        /// <returns>ResponseViewModel</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<bool>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<bool>))]
        public async Task<IActionResult> DeleteUserApp(int id)
        {
            var result = await _masterDataService.DeleteUserApp(id);
            return Success(result);

        }
        /// <summary>
        /// Get User App
        /// </summary>
        /// <param name="filter">Get All UserApp</param>
        /// <returns>ResponseViewModel</returns>
        [HttpPost("list")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PagedResponse<UserAppListModel>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<object>))]
        public async Task<IActionResult> GetAllUserAppResponse([FromBody] UserAppFilterModel filter)
        {
            var result = await _masterDataService.GetAllUserAppResponse(filter);
            return (result == null && result?.TotalRecords == 0 ? Warning<string>(_appResourceAccessor.GetResource("General:NoRecordsAvailable")) : Success(result?.UserAppRecords, filter.Pagination, (result?.TotalRecords ?? 0)));

        }
        #endregion User App
    }
}
