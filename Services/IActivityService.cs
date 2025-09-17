using EasyBus.Models;

namespace EasyBus.Services
{
    public interface IActivityService
    {
        Task LogActivityAsync(int connectionId, string connectionName, ActivityType activityType, string description, string? entityName = null, string? errorMessage = null, bool isSuccess = true);
        Task<List<ConnectionActivity>> GetRecentActivitiesAsync(int count = 50);
        Task<List<ConnectionActivity>> GetConnectionActivitiesAsync(int connectionId, int count = 20);
        Task ClearOldActivitiesAsync(int daysToKeep = 30);
    }
}
