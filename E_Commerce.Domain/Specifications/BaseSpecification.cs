using System.Linq.Expressions;

namespace E_Commerce.Domain.Specifications;

public abstract class BaseSpecification<T> : ISpecification<T>
{
    // ── Criteria (Where) ──────────────────────────────────────────────────
    public Expression<Func<T, bool>>? Criteria { get; private set; }

    // ── Includes ──────────────────────────────────────────────────────────
    public ICollection<Expression<Func<T, object>>> Includes { get; }
        = new List<Expression<Func<T, object>>>();

    // ── Sorting ───────────────────────────────────────────────────────────
    public Expression<Func<T, object>>? OrderBy { get; private set; }
    public Expression<Func<T, object>>? OrderByDescending { get; private set; }

    // ── Pagination ────────────────────────────────────────────────────────
    public int Skip { get; private set; }
    public int Take { get; private set; }
    public bool IsPaginationEnabled { get; private set; }

    // ── Protected helpers (called by derived specs) ───────────────────────
    protected void AddCriteria(Expression<Func<T, bool>> criteria)
        => Criteria = criteria;

    protected void AddInclude(Expression<Func<T, object>> include)
        => Includes.Add(include);

    protected void AddOrderBy(Expression<Func<T, object>> orderBy)
        => OrderBy = orderBy;

    protected void AddOrderByDescending(Expression<Func<T, object>> orderByDescending)
        => OrderByDescending = orderByDescending;

    protected void ApplyPagination(int pageIndex, int pageSize)
    {
        IsPaginationEnabled = true;
        Skip = pageSize * (pageIndex - 1);
        Take = pageSize;
    }
}
