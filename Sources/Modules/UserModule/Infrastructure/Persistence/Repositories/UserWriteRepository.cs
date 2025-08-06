using Core.Persistence;
using Microsoft.EntityFrameworkCore;
using UserModule.Application.Abstractions;
using UserModule.Domain.Entities;
using UserModule.Domain.Enums;

namespace UserModule.Infrastructure.Persistence.Repositories;

public class UserWriteRepository(UserDatabaseContext dbContext) : BaseWriteRepository<UserDatabaseContext>(dbContext), IUserWriteRepository
{
    private new readonly UserDatabaseContext _dbContext = dbContext;

    public async Task DeleteByUsernameAsync(string username)
    {
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Username == username)
            ?? throw new InvalidOperationException("User not found");
        user.DeletedAt = DateTime.UtcNow;
        user.AccountStatus = AccountStatusEnum.Deleted;
        await UpdateAsync(user);
    }

    public async Task DeleteByEmailAsync(string email)
    {
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Email == email)
            ?? throw new InvalidOperationException("User not found");
        user.DeletedAt = DateTime.UtcNow;
        user.AccountStatus = AccountStatusEnum.Deleted;
        await UpdateAsync(user);
    }

    public async Task AddAsync(UserEntity entity)
    {
        _dbContext.Users.Add(entity);
        await _dbContext.SaveChangesAsync();
    }
}
