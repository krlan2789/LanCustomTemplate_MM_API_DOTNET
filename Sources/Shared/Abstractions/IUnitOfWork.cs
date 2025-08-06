using Core.Abstractions;

namespace Shared.Abstractions;

public interface IUnitOfWork
{
    public Task ExecuteAsync(Func<Task> action, IBaseRepository repository, CancellationToken cancellationToken = default);
}