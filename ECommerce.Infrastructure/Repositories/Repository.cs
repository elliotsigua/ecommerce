using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public class Repository<TEntity>(ECommerceDbContext context) : IRepository<TEntity>
    where TEntity : class, IBaseEntity
{
    protected readonly ECommerceDbContext _context = context;

    public IQueryable<TEntity> Table => _context.Set<TEntity>();
    public IQueryable<TEntity> TableNoTracking => _context.Set<TEntity>().AsNoTracking();

    public virtual async Task<long[]> AddAsync(params TEntity[] entities)
    {
        if (entities == null || entities.Length == 0) return [];

        await _context.Set<TEntity>().AddRangeAsync(entities);
        await _context.SaveChangesAsync();

        return [.. entities.Select(e => e.Id)];
    }

    public virtual async Task<long[]> DeleteAsync(params long[] entityIds)
    {
        if (entityIds == null || entityIds.Length == 0) return [];

        var deletedIds = await _context.Set<TEntity>()
            .Where(e => entityIds.Contains(e.Id))
            .Select(e => e.Id)
            .ToListAsync();

        await _context.Set<TEntity>()
            .Where(e => entityIds.Contains(e.Id))
            .ExecuteDeleteAsync();

        return [.. deletedIds];
    }

    public virtual async Task<TEntity?> GetById(long id)
    {
        if (id <= 0) return null;

        return await _context.Set<TEntity>()
            .AsNoTracking()
            .SingleOrDefaultAsync(e => e.Id == id);
    }

    public virtual async Task<long[]> UpdateAsync(params TEntity[] entities)
    {
        if (entities == null || entities.Length == 0) return [];

        _context.Set<TEntity>().UpdateRange(entities);
        await _context.SaveChangesAsync();

        return [.. entities.Select(e => e.Id)];
    }
}
