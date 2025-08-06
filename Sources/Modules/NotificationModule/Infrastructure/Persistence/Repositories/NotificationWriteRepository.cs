using Core.Persistence;
using NotificationModule.Contracts;

namespace NotificationModule.Persistence.Repositories;

public class NotificationWriteRepository(NotificationDatabaseContext dbContext) : BaseWriteRepository<NotificationDatabaseContext>(dbContext), INotificationWriteRepository
{
}
