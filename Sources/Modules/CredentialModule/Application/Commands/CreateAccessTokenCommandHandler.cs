using Core.Abstractions;
using CredentialModule.Application.Abstractions;
using Microsoft.Extensions.Logging;
using Shared.Abstractions;

namespace CredentialModule.Application.Commands;

public class CreateAccessTokenCommandHandler(ILogger<ICredentialReadRepository> _logger, ICredentialWriteRepository _writeRepository/*, IUserProvider _userProvider*/, IUnitOfWork _unitOfWork) : ICommandHandler<CreateAccessTokenCommand>
{
    public async Task Handle(CreateAccessTokenCommand command)
    {
        await _unitOfWork.ExecuteAsync(async () =>
        {
            if (string.IsNullOrWhiteSpace(command.Token) || string.IsNullOrWhiteSpace(command.UserId))
            {
                _logger.LogError("Token or UserId cannot be empty");
                throw new InvalidOperationException("Token or UserId cannot be empty");
            }
            //var currentUser = await _userProvider.GetUserByUsernameAsync(command.Username);
            //if (currentUser == null)
            //{
            //    _logger.LogError("User id not found: {Username}", command.Username);
            //    throw new InvalidOperationException("User id not found");
            //}

            _logger.LogInformation("Token for User ID: {UserId} created: {Token}", command.UserId, command.Token);
            await _writeRepository.CreateAccessTokenAsync(command.Token, command.UserId);
        }, _writeRepository);
    }
}
