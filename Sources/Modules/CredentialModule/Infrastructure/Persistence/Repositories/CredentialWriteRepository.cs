using Core.Persistence;
using CredentialModule.Application.Abstractions;
using CredentialModule.Domain.Entities;

namespace CredentialModule.Infrastructure.Persistence.Repositories;

public class CredentialWriteRepository(CredentialDatabaseContext dbContext) : BaseWriteRepository<CredentialDatabaseContext>(dbContext), ICredentialWriteRepository
{
    public async Task CreateAccessTokenAsync(string token, string userId)
    {
        var accessToken = AccessTokenEntity.Create(token, userId);
        await _dbContext.AddAsync(accessToken);
        await _dbContext.SaveChangesAsync();
    }
}
