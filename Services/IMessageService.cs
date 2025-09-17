using EasyBus.Models;

namespace EasyBus.Services
{
    public interface IMessageService
    {
        Task<List<Models.ServiceBusMessage>> PeekMessagesAsync(string connectionString, string entityName, EntityType entityType, int maxMessages = 10);
        Task<List<Models.ServiceBusMessage>> ReceiveMessagesAsync(string connectionString, string entityName, EntityType entityType, int maxMessages = 10, bool completeMessage = false);
        Task<bool> SendMessageAsync(string connectionString, string entityName, EntityType entityType, string messageBody, Dictionary<string, object>? properties = null);
        Task<bool> SendBatchMessagesAsync(string connectionString, string entityName, EntityType entityType, List<string> messageBodies);
        Task<List<Models.ServiceBusMessage>> PeekDeadLetterMessagesAsync(string connectionString, string entityName, EntityType entityType, int maxMessages = 10);
        Task<bool> CompleteMessageAsync(string connectionString, string entityName, EntityType entityType, string lockToken);
        Task<bool> AbandonMessageAsync(string connectionString, string entityName, EntityType entityType, string lockToken);
        Task<bool> DeadLetterMessageAsync(string connectionString, string entityName, EntityType entityType, string lockToken, string reason, string description);
    }
}
