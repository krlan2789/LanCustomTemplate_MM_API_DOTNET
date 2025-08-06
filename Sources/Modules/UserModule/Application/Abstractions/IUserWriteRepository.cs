using Core.Abstractions;

namespace UserModule.Application.Abstractions;

public interface IUserWriteRepository : IBaseWriteRepository
{
    public Task DeleteByUsernameAsync(string username);
    public Task DeleteByEmailAsync(string email);
}
