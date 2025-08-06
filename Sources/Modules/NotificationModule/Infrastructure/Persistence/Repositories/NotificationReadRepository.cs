using Core.Persistence;
using Microsoft.EntityFrameworkCore;
using NotificationModule.Contracts;
using NotificationModule.Entities;
using NotificationModule.Entities.Enums;

namespace NotificationModule.Persistence.Repositories;

public class NotificationReadRepository(NotificationDatabaseContext dbContext) : BaseReadRepository<NotificationDatabaseContext>(dbContext), INotificationReadRepository
{
    public async Task<List<NotificationOutboxEntity>> GetPendingAsync(byte limit = 8, CancellationToken ct = default)
    {
        return await _dbContext.NotificationOutbox
            .Where(n => n.Status == NotificationStatusEnum.PENDING || n.Status == NotificationStatusEnum.RETRYING && n.ScheduledAt <= DateTime.UtcNow)
            .OrderBy(n => n.ScheduledAt)
            .Take(limit) // batch size, configurable
            .ToListAsync(ct);
    }
}