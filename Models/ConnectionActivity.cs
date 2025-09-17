namespace EasyBus.Models
{
    public enum ActivityType
    {
        ConnectionCreated,
        ConnectionUpdated,
        ConnectionDeleted,
        ConnectionTested,
        ConnectionUsed,
        QueueAccessed,
        TopicAccessed,
        MessageSent,
        MessageReceived,
        MessagePeeked,
        Error
    }

    public class ConnectionActivity
    {
        public int Id { get; set; }
        public int ConnectionId { get; set; }
        public string ConnectionName { get; set; } = string.Empty;
        public ActivityType ActivityType { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string? EntityName { get; set; }
        public string? ErrorMessage { get; set; }
        public bool IsSuccess { get; set; } = true;
        
        // Navigation property
        public ServiceBusConnection? Connection { get; set; }
    }
}
