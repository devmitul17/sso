using System.Threading.Tasks;

namespace AuthApp.Services.Interfaces
{
    public interface IUserActivityService
    {
        Task<bool> ReadUserActivity(int activityId);
        Task<bool> ReadAllUserActivities(string type);
    }
}
