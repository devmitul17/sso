using AuthApp.Core.Models.ActivityLog;
using AuthApp.Core.Utilities.Auth;
using AuthApp.DBL.DbContextConfiguration;
using AuthApp.DBL.Entities;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;
using System.Transactions;

namespace AuthApp.DBL.Stores
{
    public class ActivityLogStore : BaseStore
    {
        public ActivityLogStore(SSODbContext dbContext, IMapper mapper, IUserContextAccessor userContextAccessor, IConfiguration configuration) : base(dbContext, mapper, userContextAccessor, configuration) { }

        public async Task<Guid?> AddActivityLogs(ActivityLogModel model)
        {
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                ActivityLog data = new ActivityLog();
                data.Id = model.Id.Value;
                data.ActivityJson = model.ActivityJson;
                data.EventLocation = model.EventLocation;
                data.EventType = model.EventType;
                data.IPAddress = model.IPAddress;

                transaction.Complete();
                return data.Id;
            }
        }
    }
}
