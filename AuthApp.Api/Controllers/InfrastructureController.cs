using AuthApp.Api.Controllers.Base;
using AuthApp.Core.Consts;
using AuthApp.DBL.DbContextConfiguration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthApp.Api.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [Route("api/infrastructure"), Tags("Infrastructure")]
    public class InfrastructureController : ApiControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly SSODbContext _SSODbContext;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="configuration"></param>
        /// <param name="SSODbContext"></param>
        public InfrastructureController(IConfiguration configuration, SSODbContext SSODbContext)
        {
            _configuration = configuration;
            _SSODbContext = SSODbContext;
        }

        /// <summary>
        /// Migrate Database manually
        /// </summary>
        /// <returns></returns>
        [HttpGet("db/migrate"), AuthorizeAttribute(RoleTypes.SuperAdmin)]
        public async Task<IActionResult> MigrateDb()
        {
            var defaultConnectionString = _configuration.GetConnectionString("DefaultConnection");
            _SSODbContext.Database.SetConnectionString(defaultConnectionString);
            await _SSODbContext.Database.MigrateAsync();
            _SSODbContext.ChangeTracker.Clear();

            return Success();
        }
    }
}
