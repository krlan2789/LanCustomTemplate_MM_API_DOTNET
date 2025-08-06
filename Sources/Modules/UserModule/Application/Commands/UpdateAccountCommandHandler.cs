using Core.Abstractions;
using Microsoft.Extensions.Logging;
using Shared.Abstractions;
using UserModule.Application.Abstractions;
using UserModule.Domain.Entities;

namespace UserModule.Application.Commands;

public class UpdateAccountCommandHandler(ILogger<IUserReadRepository> _logger, IUserReadRepository _readRepository, IUserWriteRepository _writeRepository, IUnitOfWork _unitOfWork) : ICommandHandler<UpdateAccountCommand>
{
    public async Task Handle(UpdateAccountCommand command)
    {
        await _unitOfWork.ExecuteAsync(async () => {
            UserEntity? currentUser = await _readRepository.FindByUsernameAsync(command.Username);
            if (currentUser == null)
            {
                _logger.LogWarning("User with username {Username} not found", command.Username);
                throw new InvalidOperationException($"User with username {command.Username} not found.");
            }
            
            currentUser
                .SetFullname(command.Fullname)
                .SetUsername(command.Username)
                .SetPhoneNumber(command.PhoneNumber);
            await _writeRepository.UpdateAsync(currentUser);
        }, _writeRepository);
    }
}
