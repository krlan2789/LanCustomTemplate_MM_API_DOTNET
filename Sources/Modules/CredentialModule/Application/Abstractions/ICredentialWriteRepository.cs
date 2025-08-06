using Core.Abstractions;

namespace CredentialModule.Application.Abstractions;

public interface ICredentialWriteRepository : IBaseWriteRepository
{
    public Task CreateAccessTokenAsync(string userId, string accessToken);
}
