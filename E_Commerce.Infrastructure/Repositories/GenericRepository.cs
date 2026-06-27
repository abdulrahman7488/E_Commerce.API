using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Specifications;
using E_Commerce.Infrastructure.Data;
using E_Commerce.Infrastructure.Specifications;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repositories;

internal class GenericRepository<TEntity, TKey>(StoreDbContext dbContext)
    : IGenericRepository<TEntity, TKey>
    where TEntity : BaseEntity<TKey>
{
    public async Task<TEntity?> GetByIdAsync(TKey id)
        => await dbContext.Set<TEntity>().FindAsync(id);

    public async Task<IEnumerable<TEntity>> GetAllAsync()
        => await dbContext.Set<TEntity>().ToListAsync();

    // ── Specification Methods ─────────────────────────────────────────────

    public async Task<TEntity?> GetEntityWithSpecAsync(ISpecification<TEntity> spec)
        => await SpecificationEvaluator<TEntity, TKey>
            .GetQuery(dbContext.Set<TEntity>(), spec)
            .FirstOrDefaultAsync();

    public async Task<IEnumerable<TEntity>> GetAllWithSpecAsync(ISpecification<TEntity> spec)
        => await SpecificationEvaluator<TEntity, TKey>
            .GetQuery(dbContext.Set<TEntity>(), spec)
            .ToListAsync();

    public async Task<int> CountAsync(ISpecification<TEntity> spec)
        => await SpecificationEvaluator<TEntity, TKey>
            .GetQuery(dbContext.Set<TEntity>(), spec)
            .CountAsync();

    // ── Basic CRUD ────────────────────────────────────────────────────────

    public void Add(TEntity entity)    => dbContext.Set<TEntity>().Add(entity);
    public void Update(TEntity entity) => dbContext.Set<TEntity>().Update(entity);
    public void Delete(TEntity entity) => dbContext.Set<TEntity>().Remove(entity);
}
