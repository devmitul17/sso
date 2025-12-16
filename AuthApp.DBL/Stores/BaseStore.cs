using AuthApp.Core.Utilities.Auth;
using AuthApp.DBL.DbContextConfiguration;
using AutoMapper;
using Microsoft.Extensions.Configuration;

namespace AuthApp.DBL.Stores
{
    public class BaseStore
    {
        protected readonly SSODbContext _dbContext;
        protected readonly IMapper _mapper;
        protected readonly IUserContextAccessor _userContextAccessor;
        protected readonly IConfiguration _configuration;

        public BaseStore(SSODbContext dbContext, IMapper mapper, IUserContextAccessor userContextAccessor, IConfiguration configuration)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _userContextAccessor = userContextAccessor;
            _configuration = configuration;
        }
    }
}
