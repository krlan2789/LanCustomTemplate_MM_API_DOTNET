using CredentialModule.Domain.Enums;

namespace CredentialModule.Application.Commands;

public record class SendVerificationCommand
(
    string AccessToken,
    VerificationTypeEnum VerificationType,
    string? Email,
    string? Username,
    string Host
);