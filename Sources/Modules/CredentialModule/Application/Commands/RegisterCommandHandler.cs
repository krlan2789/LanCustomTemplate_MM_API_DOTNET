using Core.Abstractions;
using CredentialModule.Application.Abstractions;
using CredentialModule.Domain.Entities;
using Microsoft.Extensions.Logging;
using Shared.Abstractions;

namespace CredentialModule.Application.Commands;

public class RegisterCommandHandler(ILogger<ICredentialReadRepository> _logger, ICredentialReadRepository _readRepository, ICredentialWriteRepository _writeRepository, IUnitOfWork _unitOfWork) : ICommandHandler<RegisterCommand>
{
    public async Task Handle(RegisterCommand command)
    {
        await _unitOfWork.ExecuteAsync(async () =>
        {
            if (command.Password != command.PasswordVerify)
            {
                _logger.LogError("Password and password verification do not match");
                throw new InvalidOperationException("Password and password verification do not match.");
            }

            var pendingRegistration = await _readRepository.FindPendingRegistrationByEmailAsync(command.Email);
            if (pendingRegistration != null && pendingRegistration.VerifiedAt != null)
            {
                _logger.LogError("User with email {Email} already exists", command.Email);
                throw new InvalidOperationException($"User with email {command.Email} already exists.");
            }
            
            if (pendingRegistration == null)
            {
                pendingRegistration = PendingRegistrationEntity.Create(command.Email, "" + command.Username, command.Fullname, command.Password);
                await _writeRepository.AddAsync(pendingRegistration);
            }
        }, _writeRepository);
    }
}
