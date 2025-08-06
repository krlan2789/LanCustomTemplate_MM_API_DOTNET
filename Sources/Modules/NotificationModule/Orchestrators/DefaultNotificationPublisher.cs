using Microsoft.Extensions.Logging;
using NotificationModule.Channels.Email;
using NotificationModule.Contracts;

namespace NotificationModule.Orchestrators;

public class DefaultNotificationPublisher(ILogger<DefaultNotificationPublisher> logger, INotificationChannel<EmailChannelPayload> emailingChannel) : INotificationPublisher
{
    private readonly ILogger<DefaultNotificationPublisher> _logger = logger;
    private readonly INotificationChannel<EmailChannelPayload> _emailingChannel = emailingChannel;

    public async Task SendEmailVerificationAsync(string recipientEmail, string recipientName, string subject, string message, CancellationToken ct = default)
    {
        try
        {
            await _emailingChannel.SendAsync(new EmailChannelPayload
            (
                recipientEmail,
                recipientName,
                subject,
                message
            ), ct);
        }
        catch(Exception e)
        {
            _logger.LogError("Error when sending email:\n{Message}", e.Message);
            throw new InvalidOperationException(e.Message);
        }
    }
}
