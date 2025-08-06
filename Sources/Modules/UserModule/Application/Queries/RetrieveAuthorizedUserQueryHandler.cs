using Core.Abstractions;
using Microsoft.Extensions.Logging;
using UserModule.Application.Abstractions;
using UserModule.Application.Dtos;
using UserModule.Application.Factories;

namespace UserModule.Application.Queries;

public class RetrieveAuthorizedUserQueryHandler(ILogger<IUserReadRepository> _logger, IUserReadRepository _repository) : IQueryHandler<RetrieveAuthorizedUserQuery, AuthorizedUserDto>
{
    public async Task<AuthorizedUserDto> Handle(RetrieveAuthorizedUserQuery query)
    {
        var currentUser = await _repository.FindByUsernameAsync(query.Username);
        if (currentUser == null)
        {
            _logger.LogWarning("User with username {Username} not found", query.Username);
            throw new InvalidOperationException($"User with username {query.Username} not found.");
        }
        return currentUser.ToAuthorizedDto();
    }
}
