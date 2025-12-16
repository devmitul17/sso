using AuthApp.Api.Controllers.Base;
using AuthApp.Api.Models;
using AuthApp.Core.Consts;
using AuthApp.Core.Models.SystemFlag;
using AuthApp.Resources;
using AuthApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AuthApp.Api.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [Route("api/system-flag"), Tags("System Flag")]
    public class SystemFlagController : ApiControllerBase
    {
        /// <summary>
        /// 
        /// </summary>
        private readonly IMasterDataService _masterDataService;
        private readonly IAppResourceAccessor _appResourceAccessor;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="systemFlagService"></param>
        /// <param name="appResourceAccessor"></param>
        public SystemFlagController(IMasterDataService masterDataService, IAppResourceAccessor appResourceAccessor)
        {
            _masterDataService = masterDataService;
            _appResourceAccessor = appResourceAccessor;
        }
        /// <summary>
        /// Add or Update system flag
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost, AuthorizeAttribute(RoleTypes.Admin)]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<int>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<bool>))]
        public async Task<IActionResult> AddorUpdateSystemFlag([FromBody] SystemFlagRequestModel model)
        {
            var result = await _masterDataService.AddorUpdateSystemFlag(model);
            return Success(result);
        }
        /// <summary>
        /// Delete system flag
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}"), AuthorizeAttribute(RoleTypes.Admin)]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<bool>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<bool>))]
        public async Task<IActionResult> DeleteSystemFlag([FromRoute] int id)
        {
            var result = await _masterDataService.DeleteSystemFlag(id);
            return Success(result);
        }
        /// <summary>
        /// List of All System Flag
        /// </summary>
        /// <returns></returns>
        [HttpPost("list"), AuthorizeAttribute(RoleTypes.Admin)]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PagedResponse<SystemFlagListModel>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<object>))]
        public async Task<IActionResult> GetAllSystemFlags([FromBody] SystemFlagFilterModel filter)
        {
            var result = await _masterDataService.GetAllSystemFlags(filter);
            return (result == null && result?.TotalRecords == 0 ? Warning<string>(_appResourceAccessor.GetResource("General:NoRecordsAvailable")) : Success(result?.SystemFlagRecords, filter.Pagination, (result?.TotalRecords ?? 0)));
        }
        /// <summary>
        /// List of System Flag by tag
        /// </summary>
        /// <returns></returns>
        [HttpGet("list/{tag}"), AuthorizeAttribute(RoleTypes.Admin)]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PagedResponse<SystemFlagListModel>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<object>))]
        public async Task<IActionResult> GetSystemFlagByTag([FromRoute] string tag)
        {
            var result = await _masterDataService.GetSystemFlagsByTag(tag);
            return (result == null ? Warning<string>(_appResourceAccessor.GetResource("General:NoRecordsAvailable")) : Success(result));
        }
        /// <summary>
        /// Change flag status
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPut("{id}/status/{status}"), AuthorizeAttribute(RoleTypes.Admin)]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<bool>))]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<bool>))]
        public async Task<IActionResult> StatusChange([FromRoute] int id, [FromRoute] bool status)
        {
            var result = await _masterDataService.StatusChange(id, status);
            return Success(result);
        }
        /// <summary>
        /// Get flag details by flag name
        /// </summary>
        /// <param name="flagName"></param>
        /// <returns></returns>
        [HttpGet("{flagName}/details"), AuthorizeAttribute(RoleTypes.Admin)]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<SystemFlagRequestModel>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<object>))]
        public async Task<IActionResult> GetFlagDetailsByName([FromRoute] string flagName)
        {
            var result = await _masterDataService.GetFlagDetailsByName(flagName);
            return result == null ? Warning<string>(_appResourceAccessor.GetResource("General:NoRecordsAvailable")) : Success(result);
        }
        /// <summary>
        /// Check whether flag is exist or not
        /// </summary>
        /// <param name="flagName"></param>
        /// <returns></returns>
        [HttpGet("{flagName}/exists"), AuthorizeAttribute(RoleTypes.Admin)]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<bool>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<object>))]
        public async Task<IActionResult> CheckFlagExists([FromRoute] string flagName)
        {
            var result = await _masterDataService.CheckFlagExists(flagName);
            return Success(result);
        }
    }
}

