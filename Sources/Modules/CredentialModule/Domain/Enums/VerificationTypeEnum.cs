namespace CredentialModule.Domain.Enums;

public enum VerificationTypeEnum : byte
{
    Registration = 0,
    EmailChange = 10,
    PhoneNumberChange = 11,
    PasswordReset = 20,
    AccountRecovery = 31,
    AccountDeletion = 32,
}
