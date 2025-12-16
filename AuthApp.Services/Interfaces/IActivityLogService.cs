using AuthApp.Core.Models.ActivityLog;
using System;
using System.Threading.Tasks;

namespace AuthApp.Services.Interfaces
{
    public interface IActivityLogService
    {
        Task<Guid?> AddActivityLogs(ActivityLogModel model);
    }
}
