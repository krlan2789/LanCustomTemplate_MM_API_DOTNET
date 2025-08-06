using Core.Abstractions;
using UserModule.Domain.Entities;

namespace UserModule.Application.Abstractions;

public interface IUserReadRepository : IBaseReadRepository
{
    public Task<UserEntity?> FindByUsernameAsync(string username);
    public Task<UserEntity?> FindSecureAsync(string username, string password);
    public Task<UserEntity?> FindByEmailAsync(string email);
    public Task<bool> ExistsByUsernameAsync(string username);
    public Task<bool> ExistsByEmailAsync(string email);
}
