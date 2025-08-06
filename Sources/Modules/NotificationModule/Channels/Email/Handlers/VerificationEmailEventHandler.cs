using EventingModule.Contracts;
using NotificationModule.Contracts;
using NotificationModule.Entities;
using Shared.Abstractions;
using Shared.Events.Credential;

namespace NotificationModule.Channels.Email.Handlers;

public class VerificationEmailEventHandler(INotificationWriteRepository _writeRepository, IUnitOfWork _unitOfWork) : IEventHandler<VerificationEmailEvent>
{
    public async Task Handle(VerificationEmailEvent @event, CancellationToken ct = default)
    {
        await _unitOfWork.ExecuteAsync(async () =>
        {
            var payload = new EmailChannelPayload
            (
                @event.RecipientEmail,
                @event.RecipientName,
                @event.Subject,
                @event.Message
            );
            var entry = NotificationOutboxEntity.Create("email", payload);
            await _writeRepository.AddAsync(entry);
        }, _writeRepository, ct);
    }
}
