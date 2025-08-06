using Core.Abstractions;
using CredentialModule.Application.Abstractions;
using Microsoft.Extensions.Logging;
using Shared.Abstractions;
using Shared.Contracts.Internal.Interfaces;

namespace CredentialModule.Application.Commands;

public class VerifyEmailChangeCommandHandler(ILogger<ICredentialReadRepository> _logger, ICredentialReadRepository _readRepository, ICredentialWriteRepository _writeRepository, IUserManagement _userManagement, IUnitOfWork _unitOfWork) : ICommandHandler<VerifyEmailChangeCommand>
{
    public async Task Handle(VerifyEmailChangeCommand command)
    {
        await _unitOfWork.ExecuteAsync(async () =>
        {
            if (string.IsNullOrWhiteSpace(command.AccessToken) || string.IsNullOrWhiteSpace(command.VerificationToken))
            {
                _logger.LogError("Token or verification tokens cannot be empty");
                throw new InvalidOperationException("Token or verification tokens cannot be empty.");
            }

            if (await _readRepository.FindAccessTokenByTokenAsync(command.AccessToken) == null)
            {
                _logger.LogError("Access token {Token} not found", command.AccessToken);
                throw new InvalidOperationException($"You are unauthorized.");
            }

            var verificationToken = await _readRepository.FindValidVerificationTokenAsync(command.VerificationToken, command.VerificationType);
            if (verificationToken == null)
            {
                _logger.LogError("Verification token {Token} has expired", command.VerificationToken);
                throw new InvalidOperationException($"Verification token has expired.");
            }
            verificationToken.Verify();
            await _writeRepository.UpdateAsync(verificationToken);

            if (!string.IsNullOrWhiteSpace(verificationToken.UserId)) await _userManagement.UpdateEmailByUserIdAsync(verificationToken.UserId, verificationToken.Email);
            else throw new InvalidOperationException("User not found");
        }, _writeRepository);
    }
}
