using Core.Abstractions;
using CredentialModule.Application.Abstractions;
using Microsoft.Extensions.Logging;
using Shared.Abstractions;
using Shared.Contracts.Internal.Interfaces;

namespace CredentialModule.Application.Commands;

public class VerifyRegistrationCommandHandler(ILogger<ICredentialReadRepository> _logger, ICredentialReadRepository _readRepository, ICredentialWriteRepository _writeRepository, IUserManagement _userManagement, IUserProvider _userProvider, IUnitOfWork _unitOfWork) : ICommandHandler<VerifyRegistrationCommand>
{
    public async Task Handle(VerifyRegistrationCommand command)
    {
        await _unitOfWork.ExecuteAsync(async () =>
        {
            if (string.IsNullOrWhiteSpace(command.VerificationToken))
            {
                _logger.LogError("Token or verification tokens cannot be empty");
                throw new InvalidOperationException("Token or verification tokens cannot be empty.");
            }

            var verificationToken = await _readRepository
                .FindValidVerificationTokenAsync(
                    command.VerificationToken,
                    command.VerificationType
                );
            if (verificationToken == null)
            {
                _logger.LogError("Verification token {Token} has expired", command.VerificationToken);
                throw new InvalidOperationException($"Verification token has expired.");
            }

            var pendingVerification = await _readRepository
                .FindPendingRegistrationByEmailAsync(verificationToken.Email);
            if (pendingVerification == null)
            {
                _logger.LogError("No pending registration found with email: {Email}", verificationToken.Email);
                throw new InvalidOperationException($"No pending verification found.");
            }
            pendingVerification.Verify();
            await _writeRepository.UpdateAsync(pendingVerification);

            await _userManagement.CreateVerifiedAsync(
                pendingVerification.Email,
                pendingVerification.Username,
                pendingVerification.Fullname,
                pendingVerification.PasswordHash
            );
            var currentUser = await _userProvider
                .GetUserByEmailAsync(pendingVerification.Email)
                ?? throw new InvalidOperationException("Failed to create new user");

            verificationToken.UserId = currentUser.Id;
            verificationToken.Verify();
            await _writeRepository.UpdateAsync(verificationToken);
        }, _writeRepository);
    }
}
