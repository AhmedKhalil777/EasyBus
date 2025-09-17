using EasyBus.Data;
using EasyBus.Models;
using Microsoft.EntityFrameworkCore;

namespace EasyBus.Services
{
    public class ActivityService : IActivityService
    {
        private readonly EasyBusDbContext _context;
        private readonly ILogger<ActivityService> _logger;

        public ActivityService(EasyBusDbContext context, ILogger<ActivityService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task LogActivityAsync(int connectionId, string connectionName, ActivityType activityType, string description, string? entityName = null, string? errorMessage = null, bool isSuccess = true)
        {
            try
            {
                var activity = new ConnectionActivity
                {
                    ConnectionId = connectionId,
                    ConnectionName = connectionName,
                    ActivityType = activityType,
                    Description = description,
                    EntityName = entityName,
                    ErrorMessage = errorMessage,
                    IsSuccess = isSuccess,
                    Timestamp = DateTime.UtcNow
                };

                _context.ConnectionActivities.Add(activity);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Activity logged: {ActivityType} for connection {ConnectionName}", activityType, connectionName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logging activity for connection {ConnectionName}", connectionName);
            }
        }

        public async Task<List<ConnectionActivity>> GetRecentActivitiesAsync(int count = 50)
        {
            try
            {
                return await _context.ConnectionActivities
                    .Include(a => a.Connection)
                    .OrderByDescending(a => a.Timestamp)
                    .Take(count)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving recent activities");
                return new List<ConnectionActivity>();
            }
        }

        public async Task<List<ConnectionActivity>> GetConnectionActivitiesAsync(int connectionId, int count = 20)
        {
            try
            {
                return await _context.ConnectionActivities
                    .Include(a => a.Connection)
                    .Where(a => a.ConnectionId == connectionId)
                    .OrderByDescending(a => a.Timestamp)
                    .Take(count)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving activities for connection {ConnectionId}", connectionId);
                return new List<ConnectionActivity>();
            }
        }

        public async Task ClearOldActivitiesAsync(int daysToKeep = 30)
        {
            try
            {
                var cutoffDate = DateTime.UtcNow.AddDays(-daysToKeep);
                var oldActivities = await _context.ConnectionActivities
                    .Where(a => a.Timestamp < cutoffDate)
                    .ToListAsync();

                if (oldActivities.Any())
                {
                    _context.ConnectionActivities.RemoveRange(oldActivities);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Removed {Count} old activities older than {Days} days", oldActivities.Count, daysToKeep);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clearing old activities");
            }
        }
    }
}
