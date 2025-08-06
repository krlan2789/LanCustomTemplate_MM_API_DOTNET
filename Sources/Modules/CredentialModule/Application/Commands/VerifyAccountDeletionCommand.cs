using CredentialModule.Domain.Enums;

namespace CredentialModule.Application.Commands;

public record class VerifyAccountDeletionCommand(VerificationTypeEnum VerificationType, string VerificationToken, string AccessToken) : BaseVerificationCommand(VerificationType, VerificationToken, AccessToken);
