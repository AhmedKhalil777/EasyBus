using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using EasyBus.Models;

namespace EasyBus.Services
{
    public class ServiceBusService : IServiceBusService
    {
        private readonly ILogger<ServiceBusService> _logger;

        public ServiceBusService(ILogger<ServiceBusService> logger)
        {
            _logger = logger;
        }

        public async Task<List<ServiceBusEntity>> GetQueuesAsync(string connectionString)
        {
            try
            {
                var client = new ServiceBusAdministrationClient(connectionString);
                var queues = new List<ServiceBusEntity>();

                await foreach (var queueProperties in client.GetQueuesAsync())
                {
                    var runtimeProperties = await client.GetQueueRuntimePropertiesAsync(queueProperties.Name);
                    
                    queues.Add(new ServiceBusEntity
                    {
                        Name = queueProperties.Name,
                        Type = EntityType.Queue,
                        MessageCount = runtimeProperties.Value.TotalMessageCount,
                        ActiveMessageCount = runtimeProperties.Value.ActiveMessageCount,
                        DeadLetterMessageCount = runtimeProperties.Value.DeadLetterMessageCount,
                        DefaultMessageTimeToLive = queueProperties.DefaultMessageTimeToLive,
                        DuplicateDetectionHistoryTimeWindow = queueProperties.DuplicateDetectionHistoryTimeWindow,
                        RequiresDuplicateDetection = queueProperties.RequiresDuplicateDetection,
                        RequiresSession = queueProperties.RequiresSession,
                        Status = queueProperties.Status.ToString(),
                        CreatedAt = runtimeProperties.Value.CreatedAt.DateTime,
                        UpdatedAt = runtimeProperties.Value.UpdatedAt.DateTime,
                        SizeInBytes = runtimeProperties.Value.SizeInBytes,
                        MaxDeliveryCount = queueProperties.MaxDeliveryCount
                    });
                }

                return queues;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving queues");
                throw;
            }
        }

        public async Task<List<ServiceBusEntity>> GetTopicsAsync(string connectionString)
        {
            try
            {
                var client = new ServiceBusAdministrationClient(connectionString);
                var topics = new List<ServiceBusEntity>();

                await foreach (var topicProperties in client.GetTopicsAsync())
                {
                    var runtimeProperties = await client.GetTopicRuntimePropertiesAsync(topicProperties.Name);
                    
                    topics.Add(new ServiceBusEntity
                    {
                        Name = topicProperties.Name,
                        Type = EntityType.Topic,
                        DefaultMessageTimeToLive = topicProperties.DefaultMessageTimeToLive,
                        DuplicateDetectionHistoryTimeWindow = topicProperties.DuplicateDetectionHistoryTimeWindow,
                        RequiresDuplicateDetection = topicProperties.RequiresDuplicateDetection,
                        Status = topicProperties.Status.ToString(),
                        CreatedAt = runtimeProperties.Value.CreatedAt.DateTime,
                        UpdatedAt = runtimeProperties.Value.UpdatedAt.DateTime,
                        SizeInBytes = runtimeProperties.Value.SizeInBytes
                    });
                }

                return topics;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving topics");
                throw;
            }
        }

        public async Task<List<ServiceBusEntity>> GetSubscriptionsAsync(string connectionString, string topicName)
        {
            try
            {
                var client = new ServiceBusAdministrationClient(connectionString);
                var subscriptions = new List<ServiceBusEntity>();

                await foreach (var subscriptionProperties in client.GetSubscriptionsAsync(topicName))
                {
                    var runtimeProperties = await client.GetSubscriptionRuntimePropertiesAsync(topicName, subscriptionProperties.SubscriptionName);
                    
                    subscriptions.Add(new ServiceBusEntity
                    {
                        Name = subscriptionProperties.SubscriptionName,
                        Type = EntityType.Subscription,
                        TopicName = topicName,
                        MessageCount = runtimeProperties.Value.TotalMessageCount,
                        ActiveMessageCount = runtimeProperties.Value.ActiveMessageCount,
                        DeadLetterMessageCount = runtimeProperties.Value.DeadLetterMessageCount,
                        DefaultMessageTimeToLive = subscriptionProperties.DefaultMessageTimeToLive,
                        RequiresSession = subscriptionProperties.RequiresSession,
                        Status = subscriptionProperties.Status.ToString(),
                        CreatedAt = runtimeProperties.Value.CreatedAt.DateTime,
                        UpdatedAt = runtimeProperties.Value.UpdatedAt.DateTime,
                        MaxDeliveryCount = subscriptionProperties.MaxDeliveryCount,
                        ForwardTo = subscriptionProperties.ForwardTo,
                        ForwardDeadLetteredMessagesTo = subscriptionProperties.ForwardDeadLetteredMessagesTo
                    });
                }

                return subscriptions;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving subscriptions for topic {TopicName}", topicName);
                throw;
            }
        }

        public async Task<ServiceBusEntity?> GetQueueDetailsAsync(string connectionString, string queueName)
        {
            try
            {
                var client = new ServiceBusAdministrationClient(connectionString);
                var queueProperties = await client.GetQueueAsync(queueName);
                var runtimeProperties = await client.GetQueueRuntimePropertiesAsync(queueName);

                return new ServiceBusEntity
                {
                    Name = queueProperties.Value.Name,
                    Type = EntityType.Queue,
                    MessageCount = runtimeProperties.Value.TotalMessageCount,
                    ActiveMessageCount = runtimeProperties.Value.ActiveMessageCount,
                    DeadLetterMessageCount = runtimeProperties.Value.DeadLetterMessageCount,
                    DefaultMessageTimeToLive = queueProperties.Value.DefaultMessageTimeToLive,
                    DuplicateDetectionHistoryTimeWindow = queueProperties.Value.DuplicateDetectionHistoryTimeWindow,
                    RequiresDuplicateDetection = queueProperties.Value.RequiresDuplicateDetection,
                    RequiresSession = queueProperties.Value.RequiresSession,
                    Status = queueProperties.Value.Status.ToString(),
                    CreatedAt = runtimeProperties.Value.CreatedAt.DateTime,
                    UpdatedAt = runtimeProperties.Value.UpdatedAt.DateTime,
                    SizeInBytes = runtimeProperties.Value.SizeInBytes,
                    MaxDeliveryCount = queueProperties.Value.MaxDeliveryCount
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving queue details for {QueueName}", queueName);
                return null;
            }
        }

        public async Task<ServiceBusEntity?> GetTopicDetailsAsync(string connectionString, string topicName)
        {
            try
            {
                var client = new ServiceBusAdministrationClient(connectionString);
                var topicProperties = await client.GetTopicAsync(topicName);
                var runtimeProperties = await client.GetTopicRuntimePropertiesAsync(topicName);

                return new ServiceBusEntity
                {
                    Name = topicProperties.Value.Name,
                    Type = EntityType.Topic,
                    DefaultMessageTimeToLive = topicProperties.Value.DefaultMessageTimeToLive,
                    DuplicateDetectionHistoryTimeWindow = topicProperties.Value.DuplicateDetectionHistoryTimeWindow,
                    RequiresDuplicateDetection = topicProperties.Value.RequiresDuplicateDetection,
                    Status = topicProperties.Value.Status.ToString(),
                    CreatedAt = runtimeProperties.Value.CreatedAt.DateTime,
                    UpdatedAt = runtimeProperties.Value.UpdatedAt.DateTime,
                    SizeInBytes = runtimeProperties.Value.SizeInBytes
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving topic details for {TopicName}", topicName);
                return null;
            }
        }

        public async Task<bool> CreateQueueAsync(string connectionString, string queueName)
        {
            try
            {
                var client = new ServiceBusAdministrationClient(connectionString);
                await client.CreateQueueAsync(queueName);
                _logger.LogInformation("Successfully created queue: {QueueName}", queueName);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating queue: {QueueName}", queueName);
                return false;
            }
        }

        public async Task<bool> CreateTopicAsync(string connectionString, string topicName)
        {
            try
            {
                var client = new ServiceBusAdministrationClient(connectionString);
                await client.CreateTopicAsync(topicName);
                _logger.LogInformation("Successfully created topic: {TopicName}", topicName);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating topic: {TopicName}", topicName);
                return false;
            }
        }

        public async Task<bool> DeleteQueueAsync(string connectionString, string queueName)
        {
            try
            {
                var client = new ServiceBusAdministrationClient(connectionString);
                await client.DeleteQueueAsync(queueName);
                _logger.LogInformation("Successfully deleted queue: {QueueName}", queueName);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting queue: {QueueName}", queueName);
                return false;
            }
        }

        public async Task<bool> DeleteTopicAsync(string connectionString, string topicName)
        {
            try
            {
                var client = new ServiceBusAdministrationClient(connectionString);
                await client.DeleteTopicAsync(topicName);
                _logger.LogInformation("Successfully deleted topic: {TopicName}", topicName);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting topic: {TopicName}", topicName);
                return false;
            }
        }
    }
}
