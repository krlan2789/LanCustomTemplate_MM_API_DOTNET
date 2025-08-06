using Core.Abstractions;
using Microsoft.EntityFrameworkCore;
using Shared.Abstractions;

namespace Shared.Utilities;

public class EfUnitOfWork : IUnitOfWork
{
    public async Task ExecuteAsync(Func<Task> action, IBaseRepository repository, CancellationToken cancellationToken = default)
    {
        DbContext dbContext = (DbContext)repository.GetContext();
        await using var tx = await 
            dbContext.Database
            .BeginTransactionAsync(cancellationToken);
        try
        {
            await action();
            await tx.CommitAsync(cancellationToken);
        }
        catch
        {
            await tx.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
