namespace EasyBus.Models
{
    public class ServiceBusMessage
    {
        public string MessageId { get; set; } = string.Empty;
        public string? CorrelationId { get; set; }
        public string? SessionId { get; set; }
        public string? Subject { get; set; }
        public string? ContentType { get; set; }
        public string Body { get; set; } = string.Empty;
        public Dictionary<string, object> ApplicationProperties { get; set; } = new();
        public DateTime EnqueuedTime { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public long SequenceNumber { get; set; }
        public int DeliveryCount { get; set; }
        public string? DeadLetterReason { get; set; }
        public string? DeadLetterErrorDescription { get; set; }
        public TimeSpan TimeToLive { get; set; }
        public DateTime? ScheduledEnqueueTime { get; set; }
        public string? To { get; set; }
        public string? ReplyTo { get; set; }
        public string? ReplyToSessionId { get; set; }
        public string State { get; set; } = "Active";
    }
}
