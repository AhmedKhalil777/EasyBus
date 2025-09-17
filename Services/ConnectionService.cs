using Azure.Messaging.ServiceBus;
using EasyBus.Data;
using EasyBus.Models;
using Microsoft.EntityFrameworkCore;

namespace EasyBus.Services
{
    public class ConnectionService : IConnectionService
    {
        private readonly EasyBusDbContext _context;
        private readonly ILogger<ConnectionService> _logger;

        public ConnectionService(EasyBusDbContext context, ILogger<ConnectionService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<ServiceBusConnection>> GetAllConnectionsAsync()
        {
            return await _context.ServiceBusConnections
                .OrderByDescending(c => c.LastUsed ?? c.CreatedAt)
                .ToListAsync();
        }

        public async Task<ServiceBusConnection?> GetConnectionByIdAsync(int id)
        {
            return await _context.ServiceBusConnections.FindAsync(id);
        }

        public async Task<ServiceBusConnection> CreateConnectionAsync(ServiceBusConnection connection)
        {
            try
            {
                // Extract connection details
                ExtractConnectionDetails(connection);

                _context.ServiceBusConnections.Add(connection);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Created new Service Bus connection: {Name}", connection.Name);
                return connection;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating Service Bus connection: {Name}", connection.Name);
                throw;
            }
        }

        public async Task<ServiceBusConnection> UpdateConnectionAsync(ServiceBusConnection connection)
        {
            try
            {
                // Extract connection details
                ExtractConnectionDetails(connection);

                _context.ServiceBusConnections.Update(connection);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Updated Service Bus connection: {Name}", connection.Name);
                return connection;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating Service Bus connection: {Name}", connection.Name);
                throw;
            }
        }

        public async Task DeleteConnectionAsync(int id)
        {
            try
            {
                var connection = await _context.ServiceBusConnections.FindAsync(id);
                if (connection != null)
                {
                    _context.ServiceBusConnections.Remove(connection);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Deleted Service Bus connection: {Name}", connection.Name);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting Service Bus connection with ID: {Id}", id);
                throw;
            }
        }

        public async Task<bool> TestConnectionAsync(string connectionString)
        {
            try
            {
                await using var client = new ServiceBusClient(connectionString);
                
                // Try to get namespace info to test connection
                await using var receiver = client.CreateReceiver("test-queue-that-doesnt-exist");
                
                return true;
            }
            catch (Exception ex)
            {
                // Check if it's just a queue not found error, which means connection is valid
                if (ex.Message.Contains("The messaging entity") && ex.Message.Contains("could not be found"))
                {
                    return true;
                }
                
                _logger.LogWarning("Connection test failed: {Error}", ex.Message);
                return false;
            }
        }


        public async Task UpdateLastUsedAsync(int id)
        {
            try
            {
                var connection = await _context.ServiceBusConnections.FindAsync(id);
                if (connection != null)
                {
                    connection.LastUsed = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating last used time for connection ID: {Id}", id);
            }
        }

        private void ExtractConnectionDetails(ServiceBusConnection connection)
        {
            try
            {
                var connectionString = connection.ConnectionString;
                var parts = connectionString.Split(';');
                
                foreach (var part in parts)
                {
                    var keyValue = part.Split('=', 2);
                    if (keyValue.Length == 2)
                    {
                        var key = keyValue[0].Trim();
                        var value = keyValue[1].Trim();
                        
                        switch (key.ToLowerInvariant())
                        {
                            case "endpoint":
                                connection.Endpoint = value;
                                break;
                            case "sharedaccesskeyname":
                                connection.SharedAccessKeyName = value;
                                break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Could not extract connection details: {Error}", ex.Message);
            }
        }
    }
}
