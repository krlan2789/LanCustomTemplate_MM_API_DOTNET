using CredentialModule.Domain.Enums;

namespace CredentialModule.Application.Commands;

public record class VerifyRegistrationCommand(VerificationTypeEnum VerificationType, string VerificationToken) : BaseVerificationCommand(VerificationType, VerificationToken);
