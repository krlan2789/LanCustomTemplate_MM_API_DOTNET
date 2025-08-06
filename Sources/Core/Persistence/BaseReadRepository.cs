using Core.Abstractions;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Core.Persistence;

public abstract class BaseReadRepository<TContext>(TContext _dbContext) : BaseRepository<TContext>(_dbContext), IBaseReadRepository where TContext : DbContext
{
    protected static DbSet<TEntity> GetDbSet<TEntity>(DbContext context) where TEntity : BaseEntity
    {
        return context.Set<TEntity>();
    }

    public virtual async Task<IEnumerable<TEntity>?> GetAllAsync<TEntity>() where TEntity : BaseEntity
    {
        return await _dbContext.Set<TEntity>().AsNoTracking().ToListAsync();
    }

    public virtual async Task<TEntity?> FindByIdAsync<TEntity>(string id) where TEntity : BaseEntity
    {
        return await _dbContext.Set<TEntity>().FindAsync(id);
    }

    public virtual async Task<TEntity?> FindByFiltersAsync<TEntity>(Dictionary<string, object> filters) where TEntity : BaseEntity
    {
        IQueryable<TEntity> query = _dbContext.Set<TEntity>().AsNoTracking();

        var parameter = Expression.Parameter(typeof(TEntity), "e");
        Expression finalExpression = Expression.Constant(true);

        foreach (var filter in filters)
        {
            var property = Expression.Property(parameter, filter.Key);
            var value = Expression.Constant(filter.Value);
            var equals = Expression.Equal(property, value);
            finalExpression = Expression.AndAlso(finalExpression, equals);
        }

        var lambda = Expression.Lambda<Func<TEntity, bool>>(finalExpression, parameter);
        return await query.Where(lambda).FirstOrDefaultAsync();
    }
}
