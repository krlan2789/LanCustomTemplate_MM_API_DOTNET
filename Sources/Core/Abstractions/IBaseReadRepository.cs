using Core.Entities;

namespace Core.Abstractions;

public interface IBaseReadRepository : IBaseRepository
{
    public Task<IEnumerable<TEntity>?> GetAllAsync<TEntity>() where TEntity : BaseEntity;
    public Task<TEntity?> FindByIdAsync<TEntity>(string id) where TEntity : BaseEntity;
    public Task<TEntity?> FindByFiltersAsync<TEntity>(Dictionary<string, object> filters) where TEntity : BaseEntity;
}
