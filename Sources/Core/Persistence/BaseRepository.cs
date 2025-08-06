using Core.Abstractions;

namespace Core.Persistence;

public abstract class BaseRepository<TContext>(TContext context) : IBaseRepository where TContext : class
{
    protected readonly TContext _dbContext = context;

    public object GetContext() => _dbContext;
}
