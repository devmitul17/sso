using AuthApp.Core.Models.ActivityLog;
using AuthApp.DBL.Stores;
using AuthApp.Services.Interfaces;
using System;
using System.Threading.Tasks;

namespace AuthApp.Services.Common
{
    public class ActivityLogService : IActivityLogService
    {
        private readonly ActivityLogStore _activityLogStore;

        public ActivityLogService(ActivityLogStore activityLogStore) 
        { 
            _activityLogStore = activityLogStore;
        }

        public async Task<Guid?> AddActivityLogs(ActivityLogModel model)
        {
            return await _activityLogStore.AddActivityLogs(model);
        }
    }
}
