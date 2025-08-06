using Core.Persistence;
using Core.Utilities;
using Microsoft.EntityFrameworkCore;
using UserModule.Application.Abstractions;
using UserModule.Domain.Entities;

namespace UserModule.Infrastructure.Persistence.Repositories;

public class UserReadRepository(UserDatabaseContext dbContext) : BaseReadRepository<UserDatabaseContext>(dbContext), IUserReadRepository
{
    private new readonly UserDatabaseContext _dbContext = dbContext;

    public async Task<UserEntity?> FindByUsernameAsync(string username)
    {
        return await _dbContext.Users
            .AsNoTracking()
            .Where(u => u.Username == username)
            .Select(u => u)
            .FirstOrDefaultAsync();
    }

    public async Task<UserEntity?> FindSecureAsync(string username, string password)
    {
        var currentUser = await _dbContext.Users
            .Where(u => u.Username == username)
            .Select(u => u)
            .FirstOrDefaultAsync();
        if (currentUser != null && password.VerifyHashed(currentUser.PasswordHash)) return currentUser;
        return null;
    }

    public async Task<UserEntity?> FindByEmailAsync(string email)
    {
        return await _dbContext.Users
            .AsNoTracking()
            .Where(u => u.Email == email)
            .Select(u => u)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> ExistsByUsernameAsync(string username)
    {
        return await _dbContext.Users
            .AsNoTracking()
            .Where(u => u.Username == username)
            .AnyAsync();
    }

    public async Task<bool> ExistsByEmailAsync(string email)
    {
        return await _dbContext.Users
            .AsNoTracking()
            .Where(u => u.Email == email)
            .AnyAsync();
    }
}
