namespace NotificationModule.Contracts;

public interface INotificationChannel<TCommand> where TCommand : INotificationChannelPayload
{
    public string ChannelName { get; }
    public Task SendAsync(TCommand entry, CancellationToken ct = default);
}