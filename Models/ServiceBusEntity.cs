namespace EasyBus.Models
{
    public enum EntityType
    {
        Queue,
        Topic,
        Subscription
    }

    public class ServiceBusEntity
    {
        public string Name { get; set; } = string.Empty;
        public EntityType Type { get; set; }
        public long MessageCount { get; set; }
        public long ActiveMessageCount { get; set; }
        public long DeadLetterMessageCount { get; set; }
        public TimeSpan? DefaultMessageTimeToLive { get; set; }
        public TimeSpan? DuplicateDetectionHistoryTimeWindow { get; set; }
        public bool RequiresDuplicateDetection { get; set; }
        public bool RequiresSession { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public long SizeInBytes { get; set; }
        public int MaxDeliveryCount { get; set; }
        
        // For subscriptions
        public string? TopicName { get; set; }
        public string? ForwardTo { get; set; }
        public string? ForwardDeadLetteredMessagesTo { get; set; }
    }
}
