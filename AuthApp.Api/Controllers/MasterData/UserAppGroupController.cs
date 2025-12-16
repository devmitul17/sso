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
    [Route("api/user-app-group"), Tags("Master Data"), AuthorizeAttribute(RoleTypes.Admin)]
    public class UserAppGroupController : ApiControllerBase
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
        public UserAppGroupController(IMasterDataService masterDataService, IAppResourceAccessor appResourceAccessor, IUserContextAccessor userContextAccessor)
        {
            _masterDataService = masterDataService;
            _appResourceAccessor = appResourceAccessor;
            _userContextAccessor = userContextAccessor;
        }

        #region User App Group
        /// <summary>
        /// Add Or Update User App Group
        /// </summary>
        /// <param name="model">Add UserApp Group</param>
        /// <returns>ResponseViewModel</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<int>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<object>))]
        public async Task<IActionResult> AddorUpdateUserGroup([FromBody] UserAppGroupRequestModel model)
        {
            var result = await _masterDataService.AddOrUpdateUserAppGroup(model);
            return Success(result);
        }
        /// <summary>
        /// Delete User App
        /// </summary>
        /// <param name="id">Delete UserApp Group</param>
        /// <returns>ResponseViewModel</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<bool>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<object>))]
        public async Task<IActionResult> DeleteUserAppGroup(int id)
        {
            var result = await _masterDataService.DeleteUserAppGroup(id);
            return Success(result);
        }
        /// <summary>
        /// Delete User App
        /// </summary>
        /// <param name="id">Delete UserApp Group</param>
        /// <returns>ResponseViewModel</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<bool>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<object>))]
        public async Task<IActionResult> GetUserAppGroupById(int id)
        {
            var result = await _masterDataService.GetUserAppGroupById(id);
            return Success(result);
        }
        /// <summary>
        /// Get User App
        /// </summary>
        /// <param name="filter">Get All UserApp Groups</param>
        /// <returns>ResponseViewModel</returns>
        [HttpPost("list")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PagedResponse<UserAppGroupListModel>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<object>))]
        public async Task<IActionResult> GetAllUserAppGroupResponse([FromBody] UserAppGroupFilterModel filter)
        {
            var result = await _masterDataService.GetAllUserAppGroupResponse(filter);
            return (result == null && result?.TotalRecords == 0 ? Warning<string>(_appResourceAccessor.GetResource("General:NoRecordsAvailable")) : Success(result?.UserAppGroupRecords, filter.Pagination, (result?.TotalRecords ?? 0)));
        }
        /// <summary>
        /// Get User App as Group By App
        /// </summary>
        /// <param name="filter">Get User App as Group By App</param>
        /// <returns>ResponseViewModel</returns>
        [HttpPost("grouped-by-app")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PagedResponse<UserAppGroupByAppListModel>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<object>))]
        public async Task<IActionResult> GetAllUserAppGrouplistResponse([FromBody] UserAppGroupFilterModel filter)
        {
            var result = await _masterDataService.GetAllUserAppGrouplistResponse(filter);
            return (result == null && result?.TotalRecords == 0 ? Warning<string>(_appResourceAccessor.GetResource("General:NoRecordsAvailable")) : Success(result?.UserAppGroupGroupedRecords, filter.Pagination, (result?.TotalRecords ?? 0)));
        }
        #endregion User App Group
    }

}
