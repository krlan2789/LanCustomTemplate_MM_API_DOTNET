using Core.Abstractions;
using Microsoft.Extensions.Logging;
using UserModule.Application.Abstractions;
using UserModule.Application.Dtos;
using UserModule.Application.Factories;

namespace UserModule.Application.Queries;

public class RetrieveUserByUsernameQueryHandler(ILogger<IUserReadRepository> _logger, IUserReadRepository _userRepository) : IQueryHandler<RetrieveUserByUsernameQuery, UserDto>
{
    public async Task<UserDto> Handle(RetrieveUserByUsernameQuery query)
    {
        var currentUser = await _userRepository.FindByUsernameAsync(query.Username);
        if (currentUser == null)
        {
            _logger.LogWarning("User with username {Username} not found", query.Username);
            throw new InvalidOperationException($"User with username {query.Username} not found.");
        }
        return currentUser.ToDto();
    }
}
