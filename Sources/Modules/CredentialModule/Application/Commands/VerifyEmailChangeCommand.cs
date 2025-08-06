using CredentialModule.Domain.Enums;

namespace CredentialModule.Application.Commands;

public record class VerifyEmailChangeCommand(VerificationTypeEnum VerificationType, string VerificationToken, string AccessToken) : BaseVerificationCommand(VerificationType, VerificationToken, AccessToken);
