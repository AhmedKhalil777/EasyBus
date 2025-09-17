using EasyBus.Models;
using Microsoft.EntityFrameworkCore;

namespace EasyBus.Data
{
    public class EasyBusDbContext : DbContext
    {
        public EasyBusDbContext(DbContextOptions<EasyBusDbContext> options) : base(options)
        {
        }

        public DbSet<ServiceBusConnection> ServiceBusConnections { get; set; }
        public DbSet<ConnectionActivity> ConnectionActivities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ServiceBusConnection>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ConnectionString).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.Endpoint).HasMaxLength(200);
                entity.Property(e => e.SharedAccessKeyName).HasMaxLength(100);
                entity.HasIndex(e => e.Name).IsUnique();
            });

            modelBuilder.Entity<ConnectionActivity>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ConnectionName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).IsRequired().HasMaxLength(500);
                entity.Property(e => e.EntityName).HasMaxLength(200);
                entity.Property(e => e.ErrorMessage).HasMaxLength(1000);
                entity.HasIndex(e => e.Timestamp);
                entity.HasIndex(e => e.ConnectionId);
                
                entity.HasOne(e => e.Connection)
                    .WithMany()
                    .HasForeignKey(e => e.ConnectionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
