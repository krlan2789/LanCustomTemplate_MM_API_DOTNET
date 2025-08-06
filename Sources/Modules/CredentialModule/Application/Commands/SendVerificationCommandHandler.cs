using Core.Abstractions;
using CredentialModule.Application.Abstractions;
using CredentialModule.Domain.Entities;
using CredentialModule.Domain.Enums;
using Microsoft.Extensions.Logging;
using NotificationModule.Contracts;
using Shared.Abstractions;
using Shared.Contracts.Internal.Interfaces;
using Shared.Utilities;

namespace CredentialModule.Application.Commands;

public class SendVerificationCommandHandler(ILogger<ICredentialReadRepository> _logger, ICredentialReadRepository _readRepository, ICredentialWriteRepository _writeRepository, IUserProvider _userProvider, INotificationPublisher _notifier, IUnitOfWork _unitOfWork) : ICommandHandler<SendVerificationCommand>
{
    public async Task Handle(SendVerificationCommand command)
    {
        await _unitOfWork.ExecuteAsync(async () =>
        {
            if (command.VerificationType == VerificationTypeEnum.Registration)
            {
                var pendingRegistration = await _readRepository.FindPendingRegistrationByEmailAsync("" + command.Email)
                    ?? throw new InvalidOperationException("No pending registration found");
                command = command with
                {
                    Email = pendingRegistration.Email,
                    Username = pendingRegistration.Username,
                };
            }
            else
            {
                var userToken = await _readRepository.FindAccessTokenByTokenAsync(command.AccessToken);
                if (userToken == null)
                {
                    _logger.LogError("User token not found: {Token}", command.AccessToken);
                    throw new InvalidOperationException("Invalid token");
                }

                if (string.IsNullOrWhiteSpace(command.Email) || string.IsNullOrWhiteSpace(command.Username))
                {
                    var currentUser = await _userProvider.GetUserByIdAsync(userToken.UserId) ?? throw new InvalidOperationException("Invalid account");
                    command = command with
                    {
                        Email = currentUser.Email,
                        Username = currentUser.Username,
                    };
                }
            }

            var verificationToken = VerificationTokenEntity.Create(command.Email, command.Username, command.VerificationType);
            await _writeRepository.AddAsync(verificationToken);

            var verificationLink = $"{command.Host}/{command.VerificationType}/{verificationToken.Token}";
            if (!string.IsNullOrWhiteSpace(command.AccessToken)) verificationLink += $"/{command.AccessToken}";

            string emailSubject = command.VerificationType switch
            {
                VerificationTypeEnum.EmailChange => "Email Change Verification",
                //VerificationTypeEnum.PhoneNumberChange => "Phone Number Change Verification",
                VerificationTypeEnum.PasswordReset => "Password Reset Verification",
                //VerificationTypeEnum.AccountRecovery => "Account Recovery Verification",
                VerificationTypeEnum.AccountDeletion => "Account Deletion Verification",
                VerificationTypeEnum.Registration => "Email Verification",
                _ => throw new NotImplementedException("Invalid verification type"),
            };
            string emailContent = command.VerificationType switch
            {
                VerificationTypeEnum.EmailChange => "Thank you for using our services,<br/><br/>Please confirm to change your email",
                //VerificationTypeEnum.PhoneNumberChange => "Thank you for using our services,<br/><br/>Please confirm to change your phone number",
                VerificationTypeEnum.PasswordReset => "Thank you for using our services,<br/><br/>Please confirm to resetting your old password",
                //VerificationTypeEnum.AccountRecovery => "Thank you for using our services,<br/><br/>Please confirm your account recovery",
                VerificationTypeEnum.AccountDeletion => "Thank you for using our services,<br/><br/>Please confirm your account deletion",
                VerificationTypeEnum.Registration => "Thank you for registering,<br/><br/>Please verify your registration",
                _ => throw new NotImplementedException("Invalid verification type"),
            } + " by clicking the following link:";

            await _notifier.SendEmailVerificationAsync(
                command.Email,
                command.Username,
                emailSubject,
                EmailHelper.GenerateVerificationWithLink(
                    command.Username,
                    emailSubject,
                    emailContent,
                    verificationLink
                )
            );
            _logger.LogInformation("Email verification has been sent. Link: {verificationLink}", verificationLink);
        }, _writeRepository);
    }
}
