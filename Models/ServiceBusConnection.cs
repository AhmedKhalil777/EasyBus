using System.ComponentModel.DataAnnotations;

namespace EasyBus.Models
{
    public class ServiceBusConnection
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        public string ConnectionString { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? LastUsed { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        // Connection details extracted from connection string
        public string? Endpoint { get; set; }
        public string? SharedAccessKeyName { get; set; }
    }
}
