using Core.Abstractions;
using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Core.Persistence;

public abstract class BaseWriteRepository<TContext>(TContext _dbContext) : BaseRepository<TContext>(_dbContext), IBaseWriteRepository where TContext : DbContext
{
    public virtual async Task AddAsync<TEntity>(TEntity entity) where TEntity : BaseEntity
    {
        _dbContext.Set<TEntity>().Add(entity);
        await _dbContext.SaveChangesAsync();
    }

    public virtual async Task UpdateAsync<TEntity>(TEntity entity) where TEntity : BaseUpdatableEntity
    {
        var existingEntity = await _dbContext
            .Set<TEntity>()
            .FindAsync(entity.Id)
            ?? throw new KeyNotFoundException($"Entity of type {typeof(TEntity).Name} with ID {entity.Id} not found.");
        _dbContext.Set<TEntity>().Entry(existingEntity).CurrentValues.SetValues(entity);
        await _dbContext.SaveChangesAsync();
    }
    
    public virtual async Task AddOrUpdateAsync<TEntity>(TEntity entity) where TEntity : BaseUpdatableEntity
    {
        var isAlreadyExist = await _dbContext
            .Set<TEntity>()
            .FindAsync(entity.Id) != null;
        if (isAlreadyExist) await UpdateAsync(entity);
        else await AddAsync(entity);
    }

    public virtual async Task DeleteAsync<TEntity>(TEntity entity) where TEntity : BaseEntity
    {
        await _dbContext.
            Set<TEntity>()
            .Where(e => e.Id == entity.Id)
            .ExecuteDeleteAsync();
    }

    public virtual async Task SoftDeleteAsync<TEntity>(TEntity entity) where TEntity : BaseSoftDeletableEntity
    {
        entity.Delete();
        await UpdateAsync(entity);
    }
}
