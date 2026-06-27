using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Specifications;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Specifications;

public static class SpecificationEvaluator<TEntity, TKey>
    where TEntity : BaseEntity<TKey>
{
    public static IQueryable<TEntity> GetQuery(
        IQueryable<TEntity> inputQuery,
        ISpecification<TEntity> specification)
    {
        var query = inputQuery;

        // 1. Apply Where (Criteria)
        if (specification.Criteria is not null)
            query = query.Where(specification.Criteria);

        // 2. Apply all Includes
        query = specification.Includes
            .Aggregate(query, (current, include) => current.Include(include));

        // 3. Apply OrderBy / OrderByDescending
        if (specification.OrderBy is not null)
            query = query.OrderBy(specification.OrderBy);
        else if (specification.OrderByDescending is not null)
            query = query.OrderByDescending(specification.OrderByDescending);

        // 4. Apply Pagination (Skip / Take)
        if (specification.IsPaginationEnabled)
            query = query.Skip(specification.Skip).Take(specification.Take);

        return query;
    }
}
