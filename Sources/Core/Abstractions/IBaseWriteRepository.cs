using Core.Entities;

namespace Core.Abstractions;

public interface IBaseWriteRepository : IBaseRepository
{
    public Task AddAsync<TEntity>(TEntity entity) where TEntity : BaseEntity;
    public Task UpdateAsync<TEntity>(TEntity entity) where TEntity : BaseUpdatableEntity;
    public Task AddOrUpdateAsync<TEntity>(TEntity entity) where TEntity : BaseUpdatableEntity;
    public Task DeleteAsync<TEntity>(TEntity entity) where TEntity : BaseEntity;
    public Task SoftDeleteAsync<TEntity>(TEntity entity) where TEntity : BaseSoftDeletableEntity;
}
