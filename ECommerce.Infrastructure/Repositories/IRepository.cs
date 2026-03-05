using ECommerce.Domain.Entities;

namespace ECommerce.Infrastructure.Repositories;

public interface IRepository<TEntity>
    where TEntity : class, IBaseEntity
{
    IQueryable<TEntity> Table { get; }
    IQueryable<TEntity> TableNoTracking { get; }

    Task<TEntity?> GetById(long id);

    Task<long[]> AddAsync(params TEntity[] entities);
    Task<long[]> UpdateAsync(params TEntity[] entities);
    Task<long[]> DeleteAsync(params long[] entityIds);
}
