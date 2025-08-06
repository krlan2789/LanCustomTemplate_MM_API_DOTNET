namespace Shared.Events.Credential;

public record class VerificationEmailEvent
(
    string RecipientEmail,
    string RecipientName,
    string Subject,
    string Message
) : IDomainEvent;
