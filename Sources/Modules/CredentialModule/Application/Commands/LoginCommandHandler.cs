using Core.Abstractions;
using Core.Utilities;
using Microsoft.Extensions.Logging;
using Shared.Contracts.Internal.Interfaces;

namespace CredentialModule.Application.Commands;

public class LoginCommandHandler(ILogger<IUserProvider> _logger, IUserProvider _userProvider/*, IUnitOfWork _unitOfWork*/) : ICommandHandler<LoginCommand>
{
    public async Task Handle(LoginCommand command)
    {
        //await _unitOfWork.ExecuteAsync(async () =>
        //{
        //});
        if (string.IsNullOrWhiteSpace(command.Username) || string.IsNullOrWhiteSpace(command.Password))
        {
            _logger.LogError("Username or password cannot be empty");
            throw new InvalidOperationException("Username or password cannot be empty.");
        }

        var currentUser = await _userProvider.GetUserByUsernameAsync(command.Username);
        if (currentUser == null || !command.Password.VerifyHashed(currentUser.PasswordHash))
        {
            _logger.LogError("Invalid username or password for user: {Username}", command.Username);
            throw new InvalidOperationException("Invalid username or password.");
        }
    }
}
