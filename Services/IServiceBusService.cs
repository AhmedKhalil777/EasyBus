using EasyBus.Models;

namespace EasyBus.Services
{
    public interface IServiceBusService
    {
        Task<List<ServiceBusEntity>> GetQueuesAsync(string connectionString);
        Task<List<ServiceBusEntity>> GetTopicsAsync(string connectionString);
        Task<List<ServiceBusEntity>> GetSubscriptionsAsync(string connectionString, string topicName);
        Task<ServiceBusEntity?> GetQueueDetailsAsync(string connectionString, string queueName);
        Task<ServiceBusEntity?> GetTopicDetailsAsync(string connectionString, string topicName);
        Task<bool> CreateQueueAsync(string connectionString, string queueName);
        Task<bool> CreateTopicAsync(string connectionString, string topicName);
        Task<bool> DeleteQueueAsync(string connectionString, string queueName);
        Task<bool> DeleteTopicAsync(string connectionString, string topicName);
    }
}
