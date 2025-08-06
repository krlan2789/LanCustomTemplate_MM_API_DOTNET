using CredentialModule.Domain.Enums;

namespace CredentialModule.Application.Commands;

public record class VerifyPasswordResetCommand(VerificationTypeEnum VerificationType, string VerificationToken, string AccessToken)
: BaseVerificationCommand(VerificationType, VerificationToken, AccessToken);
