using Microsoft.EntityFrameworkCore;
using NotificationModule.Entities;
using NotificationModule.Entities.Enums;

namespace NotificationModule.Persistence;

public class NotificationDatabaseContext(DbContextOptions<NotificationDatabaseContext> options) : DbContext(options)
{
    public DbSet<NotificationOutboxEntity> NotificationOutbox => Set<NotificationOutboxEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NotificationOutboxEntity>(entity =>
        {
            entity.HasQueryFilter(e => e.Status != NotificationStatusEnum.SENT);
            entity.HasIndex(e => e.Channel).IsUnique();
            entity.Property(e => e.Status).HasConversion<byte>();
        });
    }
}
