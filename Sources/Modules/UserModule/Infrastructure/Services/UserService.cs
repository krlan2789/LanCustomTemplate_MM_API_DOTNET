using Shared.Contracts.Internal.Interfaces;
using Shared.Contracts.Internal.Snapshots;
using UserModule.Application.Abstractions;
using UserModule.Domain.Entities;
using UserModule.Domain.Enums;

namespace UserModule.Infrastructure.Services;

public class UserService(IUserReadRepository _readRepository, IUserWriteRepository _writeRepository) : IUserManagement, IUserProvider
{
    async Task<bool> IUserProvider.UserExistsAsync(string email)
    {
        var user = await _readRepository.FindByFiltersAsync<UserEntity>(new() { { nameof(UserEntity.Email), email } });
        return user != null;
    }

    async Task<UserSnapshot?> IUserProvider.GetUserByIdAsync(string userId)
    {
        var user = await _readRepository.FindByIdAsync<UserEntity>(userId);
        return user == null ? null : new(user.Id, user.Email, user.Username, user.PasswordHash);
    }

    async Task<UserSnapshot?> IUserProvider.GetUserByEmailAsync(string email)
    {
        var user = await _readRepository.FindByEmailAsync(email);
        return user == null ? null : new(user.Id, user.Email, user.Username, user.PasswordHash);
    }

    async Task<UserSnapshot?> IUserProvider.GetUserByUsernameAsync(string username)
    {
        var user = await _readRepository.FindByUsernameAsync(username);
        return user == null ? null : new(user.Id, user.Email, user.Username, user.PasswordHash);
    }

    async Task IUserManagement.CreateUnverifiedAsync(string email, string username, string fullname, string passwordHash)
    {
        var user = await _readRepository.FindByEmailAsync(email);
        user ??= await _readRepository.FindByUsernameAsync(username);
        if (user != null) throw new InvalidOperationException("Email or username already registered");
        await _writeRepository.AddAsync(new UserEntity()
        {
            Fullname = fullname,
            Email = email,
            Username = username,
            PasswordHash = passwordHash,
            AccountType = AccountTypeEnum.Customer,
            AccountStatus = AccountStatusEnum.Unverified,
        });
    }

    async Task IUserManagement.CreateVerifiedAsync(string email, string username, string fullname, string passwordHash)
    {
        var user = await _readRepository.FindByEmailAsync(email);
        user ??= await _readRepository.FindByUsernameAsync(username);
        if (user != null) throw new InvalidOperationException("Email or username already registered");
        await _writeRepository.AddAsync(new UserEntity()
        {
            Fullname = fullname,
            Email = email,
            Username = username,
            PasswordHash = passwordHash,
            AccountType = AccountTypeEnum.Customer,
            AccountStatus = AccountStatusEnum.Verified,
        });
    }

    async Task IUserManagement.DeleteAccountAsync(string email)
    {
        await _writeRepository.DeleteByEmailAsync(email);
    }

    async Task IUserManagement.MarkAsVerifiedAsync(string email)
    {
        var user = await _readRepository.FindByEmailAsync(email) ?? throw new InvalidOperationException("Email not registered");
        user.AccountStatus = AccountStatusEnum.Verified;
        await _writeRepository.UpdateAsync(user);
    }

    async Task IUserManagement.ResetPasswordAsync(string email)
    {
        var user = await _readRepository.FindByEmailAsync(email) ?? throw new InvalidOperationException("Email not registered");
        user.PasswordHash = "";
        await _writeRepository.UpdateAsync(user);
    }

    async Task IUserManagement.UpdateEmailByUserIdAsync(string userId, string newEmail)
    {
        var user = await _readRepository.FindByIdAsync<UserEntity>(userId) ?? throw new InvalidOperationException("Username not found");
        user.Email = newEmail;
        await _writeRepository.UpdateAsync(user);
    }
}
