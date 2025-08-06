namespace Shared.Contracts.Internal.Interfaces;

public interface IUserManagement
{
    internal Task CreateUnverifiedAsync(string email, string username, string fullname, string passwordHash);
    internal Task CreateVerifiedAsync(string email, string username, string fullname, string passwordHash);
    internal Task MarkAsVerifiedAsync(string email);
    internal Task UpdateEmailByUserIdAsync(string userId, string newEmail);
    internal Task ResetPasswordAsync(string email);
    internal Task DeleteAccountAsync(string email);
}
