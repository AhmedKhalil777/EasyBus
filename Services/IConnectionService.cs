using EasyBus.Models;

namespace EasyBus.Services
{
    public interface IConnectionService
    {
        Task<List<ServiceBusConnection>> GetAllConnectionsAsync();
        Task<ServiceBusConnection?> GetConnectionByIdAsync(int id);
        Task<ServiceBusConnection> CreateConnectionAsync(ServiceBusConnection connection);
        Task<ServiceBusConnection> UpdateConnectionAsync(ServiceBusConnection connection);
        Task DeleteConnectionAsync(int id);
        Task<bool> TestConnectionAsync(string connectionString);
        Task UpdateLastUsedAsync(int id);
    }
}
