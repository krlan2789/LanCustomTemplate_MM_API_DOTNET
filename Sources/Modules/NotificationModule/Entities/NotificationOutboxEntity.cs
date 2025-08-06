using Core.Entities;
using Microsoft.EntityFrameworkCore;
using NotificationModule.Contracts;
using NotificationModule.Entities.Enums;
using NotificationModule.Utilities;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace NotificationModule.Entities;

[Table("NotificationOutbox"), Index(nameof(Channel), IsUnique = true)]
public class NotificationOutboxEntity : BaseUpdatableEntity
{
    public required string Channel { get; set; }
    public string PayloadJson { get; set; } = "";
    public ushort Attempts { get; set; } = 0;
    public NotificationStatusEnum Status { get; set; } = NotificationStatusEnum.PENDING;
    public string? LastError { get; set; }

    public DateTime ScheduledAt { get; set; } = DateTime.UtcNow;

    [NotMapped]
    public INotificationChannelPayload? Payload {
        get => JsonSerializer.Deserialize<INotificationChannelPayload>(PayloadJson, _options);
        set => PayloadJson = JsonSerializer.Serialize(value, _options);
    }

    private static readonly JsonSerializerOptions _options = new() {
        Converters = { new NotificationPayloadConverter() },
        PropertyNameCaseInsensitive = true
    };

    public static NotificationOutboxEntity Create(string channel, INotificationChannelPayload payload)
    {
        return new NotificationOutboxEntity
        {
            Channel = channel,
            Payload = payload,
        };
    }

    public void MarkSent() => Status = NotificationStatusEnum.SENT;

    public void RegisterFailure(string message)
    {
        Attempts++;
        Status = Attempts >= 8 ? NotificationStatusEnum.FAILED : NotificationStatusEnum.RETRYING;
        LastError = message;
        ScheduledAt = DateTime.UtcNow.AddSeconds(Attempts * 4); // backoff
    }
}