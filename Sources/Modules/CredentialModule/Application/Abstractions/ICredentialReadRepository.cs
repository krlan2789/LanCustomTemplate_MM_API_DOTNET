using Core.Abstractions;
using CredentialModule.Domain.Entities;
using CredentialModule.Domain.Enums;

namespace CredentialModule.Application.Abstractions;

public interface ICredentialReadRepository : IBaseReadRepository
{
    public Task<AccessTokenEntity?> FindAccessTokenByUserIdAsync(string userId);
    public Task<AccessTokenEntity?> FindAccessTokenByTokenAsync(string email);
    public Task<VerificationTokenEntity?> FindValidVerificationTokenAsync(string token, VerificationTypeEnum verificationType);
    public Task<PendingRegistrationEntity?> FindPendingRegistrationByEmailAsync(string email);
}
