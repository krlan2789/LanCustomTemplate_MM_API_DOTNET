using Core.Abstractions;
using NotificationModule.Entities;

namespace NotificationModule.Contracts;

public interface INotificationReadRepository : IBaseReadRepository
{
    public Task<List<NotificationOutboxEntity>> GetPendingAsync(byte limit = 8, CancellationToken ct = default);
}
