using Core.Persistence;
using CredentialModule.Application.Abstractions;
using CredentialModule.Domain.Entities;
using CredentialModule.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CredentialModule.Infrastructure.Persistence.Repositories;

public class CredentialReadRepository(CredentialDatabaseContext dbContext) : BaseReadRepository<CredentialDatabaseContext>(dbContext), ICredentialReadRepository
{
    private new readonly CredentialDatabaseContext _dbContext = dbContext;

    public async Task<AccessTokenEntity?> FindAccessTokenByUserIdAsync(string userId)
    {
        var accessToken = await _dbContext.AccessTokens
            .Where(e => e.UserId == userId)
            .OrderByDescending(e => e.CreatedAt)
            .FirstOrDefaultAsync();
        return accessToken;
    }
    
    public async Task<AccessTokenEntity?> FindAccessTokenByTokenAsync(string token)
    {
        var accessToken = await _dbContext.AccessTokens
            .Where(e => e.Token == token)
            .OrderByDescending(e => e.CreatedAt)
            .FirstOrDefaultAsync();
        return accessToken;
    }

    public async Task<VerificationTokenEntity?> FindValidVerificationTokenAsync(string token, VerificationTypeEnum verificationType)
    {
        var verificationToken = await _dbContext.VerificationTokens
            .Where(e => e.Token == token && e.VerificationType == verificationType && e.VerifiedAt == null && e.ExpiredAt.CompareTo(DateTime.UtcNow) > 0)
            .FirstOrDefaultAsync();
        return verificationToken;
    }

    public async Task<PendingRegistrationEntity?> FindPendingRegistrationByEmailAsync(string email)
    {
        var emailAlreadyRegistered = await _dbContext.PendingRegistrations
            .IgnoreQueryFilters()
            .Where(e => e.Email == email)
            .FirstOrDefaultAsync();
        return emailAlreadyRegistered;
    }
}
