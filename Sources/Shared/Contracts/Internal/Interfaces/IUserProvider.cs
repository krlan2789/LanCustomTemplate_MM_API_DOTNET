using Shared.Contracts.Internal.Snapshots;

namespace Shared.Contracts.Internal.Interfaces;

public interface IUserProvider
{
    internal Task<bool> UserExistsAsync(string email);
    internal Task<UserSnapshot?> GetUserByIdAsync(string userId);
    internal Task<UserSnapshot?> GetUserByEmailAsync(string email);
    internal Task<UserSnapshot?> GetUserByUsernameAsync(string username);
}
