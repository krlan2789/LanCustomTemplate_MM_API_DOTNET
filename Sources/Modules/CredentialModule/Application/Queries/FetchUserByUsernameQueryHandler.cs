using Core.Abstractions;
using CredentialModule.Application.Dtos;
using Microsoft.Extensions.Logging;
using Shared.Contracts.Internal.Interfaces;

namespace CredentialModule.Application.Queries;

public class FetchUserByUsernameQueryHandler(ILogger<IUserProvider> _logger, IUserProvider _userProvider) : IQueryHandler<FetchUserByUsernameQuery, UserDto?>
{
    public async Task<UserDto?> Handle(FetchUserByUsernameQuery query)
    {
        var user = await _userProvider.GetUserByUsernameAsync(query.Username);
        _logger.LogInformation("User Id of Username: {Id}", user?.Id);
        return user is null ? null : new UserDto(user.Id, user.Username, user.Email);
    }
}
