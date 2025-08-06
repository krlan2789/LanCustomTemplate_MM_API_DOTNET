using NotificationModule.Contracts;

namespace NotificationModule.Channels.Email;

public record class EmailChannelPayload
(
    string RecipientEmail,
    string? RecipientName,
    string? Subject,
    string? Message
) : INotificationChannelPayload;