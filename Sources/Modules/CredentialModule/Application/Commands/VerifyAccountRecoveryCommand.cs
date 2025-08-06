using CredentialModule.Domain.Enums;

namespace CredentialModule.Application.Commands;

public record class VerifyAccountRecoveryCommand(VerificationTypeEnum VerificationType, string VerificationToken, string AccessToken) : BaseVerificationCommand(VerificationType, VerificationToken, AccessToken);
