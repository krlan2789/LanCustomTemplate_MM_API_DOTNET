namespace NotificationModule.Contracts;

public interface INotificationPublisher
{
    public Task SendEmailVerificationAsync(string recipientEmail, string
        recipientName, string subject, string message, CancellationToken ct = default);
}
