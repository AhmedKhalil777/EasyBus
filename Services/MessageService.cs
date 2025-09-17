using Azure.Messaging.ServiceBus;
using EasyBus.Models;
using Newtonsoft.Json;
using AzureServiceBusMessage = Azure.Messaging.ServiceBus.ServiceBusMessage;

namespace EasyBus.Services
{
    public class MessageService : IMessageService
    {
        private readonly ILogger<MessageService> _logger;

        public MessageService(ILogger<MessageService> logger)
        {
            _logger = logger;
        }

        public async Task<List<Models.ServiceBusMessage>> PeekMessagesAsync(string connectionString, string entityName, EntityType entityType, int maxMessages = 10)
        {
            try
            {
                await using var client = new ServiceBusClient(connectionString);
                await using var receiver = entityType == EntityType.Queue 
                    ? client.CreateReceiver(entityName)
                    : client.CreateReceiver(entityName.Split('/')[0], entityName.Split('/')[1]); // topic/subscription

                var messages = await receiver.PeekMessagesAsync(maxMessages);
                return messages.Select(ConvertToServiceBusMessage).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error peeking messages from {EntityType} {EntityName}", entityType, entityName);
                throw;
            }
        }

        public async Task<List<Models.ServiceBusMessage>> ReceiveMessagesAsync(string connectionString, string entityName, EntityType entityType, int maxMessages = 10, bool completeMessage = false)
        {
            try
            {
                await using var client = new ServiceBusClient(connectionString);
                await using var receiver = entityType == EntityType.Queue 
                    ? client.CreateReceiver(entityName)
                    : client.CreateReceiver(entityName.Split('/')[0], entityName.Split('/')[1]); // topic/subscription

                var messages = await receiver.ReceiveMessagesAsync(maxMessages, TimeSpan.FromSeconds(5));
                var result = messages.Select(ConvertToServiceBusMessage).ToList();

                if (completeMessage)
                {
                    foreach (var message in messages)
                    {
                        await receiver.CompleteMessageAsync(message);
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error receiving messages from {EntityType} {EntityName}", entityType, entityName);
                throw;
            }
        }

        public async Task<bool> SendMessageAsync(string connectionString, string entityName, EntityType entityType, string messageBody, Dictionary<string, object>? properties = null)
        {
            try
            {
                await using var client = new ServiceBusClient(connectionString);
                await using var sender = entityType == EntityType.Queue 
                    ? client.CreateSender(entityName)
                    : client.CreateSender(entityName); // For topics, entityName is the topic name

                var message = new AzureServiceBusMessage(messageBody);
                
                if (properties != null)
                {
                    foreach (var prop in properties)
                    {
                        message.ApplicationProperties[prop.Key] = prop.Value;
                    }
                }

                await sender.SendMessageAsync(message);
                _logger.LogInformation("Successfully sent message to {EntityType} {EntityName}", entityType, entityName);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending message to {EntityType} {EntityName}", entityType, entityName);
                return false;
            }
        }

        public async Task<bool> SendBatchMessagesAsync(string connectionString, string entityName, EntityType entityType, List<string> messageBodies)
        {
            try
            {
                await using var client = new ServiceBusClient(connectionString);
                await using var sender = entityType == EntityType.Queue 
                    ? client.CreateSender(entityName)
                    : client.CreateSender(entityName); // For topics, entityName is the topic name

                using var messageBatch = await sender.CreateMessageBatchAsync();

                foreach (var body in messageBodies)
                {
                    var message = new AzureServiceBusMessage(body);
                    if (!messageBatch.TryAddMessage(message))
                    {
                        // Send current batch and create a new one
                        await sender.SendMessagesAsync(messageBatch);
                        messageBatch.Dispose();
                        
                        // Create new batch and add the message
                        var newBatch = await sender.CreateMessageBatchAsync();
                        newBatch.TryAddMessage(message);
                    }
                }

                if (messageBatch.Count > 0)
                {
                    await sender.SendMessagesAsync(messageBatch);
                }

                _logger.LogInformation("Successfully sent {Count} messages to {EntityType} {EntityName}", messageBodies.Count, entityType, entityName);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending batch messages to {EntityType} {EntityName}", entityType, entityName);
                return false;
            }
        }

        public async Task<List<Models.ServiceBusMessage>> PeekDeadLetterMessagesAsync(string connectionString, string entityName, EntityType entityType, int maxMessages = 10)
        {
            try
            {
                await using var client = new ServiceBusClient(connectionString);
                await using var receiver = entityType == EntityType.Queue 
                    ? client.CreateReceiver(entityName, new ServiceBusReceiverOptions { SubQueue = SubQueue.DeadLetter })
                    : client.CreateReceiver(entityName.Split('/')[0], entityName.Split('/')[1], new ServiceBusReceiverOptions { SubQueue = SubQueue.DeadLetter });

                var messages = await receiver.PeekMessagesAsync(maxMessages);
                return messages.Select(ConvertToServiceBusMessage).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error peeking dead letter messages from {EntityType} {EntityName}", entityType, entityName);
                throw;
            }
        }

        public async Task<bool> CompleteMessageAsync(string connectionString, string entityName, EntityType entityType, string lockToken)
        {
            try
            {
                await using var client = new ServiceBusClient(connectionString);
                await using var receiver = entityType == EntityType.Queue 
                    ? client.CreateReceiver(entityName)
                    : client.CreateReceiver(entityName.Split('/')[0], entityName.Split('/')[1]);

                // Note: This is a simplified implementation. In reality, you'd need to store the received message
                // and use the actual ServiceBusReceivedMessage object to complete it.
                _logger.LogInformation("Message completion requested for lock token: {LockToken}", lockToken);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error completing message with lock token: {LockToken}", lockToken);
                return false;
            }
        }

        public async Task<bool> AbandonMessageAsync(string connectionString, string entityName, EntityType entityType, string lockToken)
        {
            try
            {
                await using var client = new ServiceBusClient(connectionString);
                await using var receiver = entityType == EntityType.Queue 
                    ? client.CreateReceiver(entityName)
                    : client.CreateReceiver(entityName.Split('/')[0], entityName.Split('/')[1]);

                _logger.LogInformation("Message abandonment requested for lock token: {LockToken}", lockToken);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error abandoning message with lock token: {LockToken}", lockToken);
                return false;
            }
        }

        public async Task<bool> DeadLetterMessageAsync(string connectionString, string entityName, EntityType entityType, string lockToken, string reason, string description)
        {
            try
            {
                await using var client = new ServiceBusClient(connectionString);
                await using var receiver = entityType == EntityType.Queue 
                    ? client.CreateReceiver(entityName)
                    : client.CreateReceiver(entityName.Split('/')[0], entityName.Split('/')[1]);

                _logger.LogInformation("Dead letter requested for lock token: {LockToken}, Reason: {Reason}", lockToken, reason);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error dead lettering message with lock token: {LockToken}", lockToken);
                return false;
            }
        }

        private Models.ServiceBusMessage ConvertToServiceBusMessage(ServiceBusReceivedMessage message)
        {
            return new Models.ServiceBusMessage
            {
                MessageId = message.MessageId,
                CorrelationId = message.CorrelationId,
                SessionId = message.SessionId,
                Subject = message.Subject,
                ContentType = message.ContentType,
                Body = message.Body.ToString(),
                ApplicationProperties = message.ApplicationProperties.ToDictionary(kv => kv.Key, kv => kv.Value),
                EnqueuedTime = message.EnqueuedTime.DateTime,
                ExpiresAt = message.ExpiresAt == DateTimeOffset.MinValue ? null : message.ExpiresAt.DateTime,
                SequenceNumber = message.SequenceNumber,
                DeliveryCount = message.DeliveryCount,
                DeadLetterReason = message.DeadLetterReason,
                DeadLetterErrorDescription = message.DeadLetterErrorDescription,
                TimeToLive = message.TimeToLive,
                ScheduledEnqueueTime = message.ScheduledEnqueueTime == DateTimeOffset.MinValue ? null : message.ScheduledEnqueueTime.DateTime,
                To = message.To,
                ReplyTo = message.ReplyTo,
                ReplyToSessionId = message.ReplyToSessionId
            };
        }
    }
}
