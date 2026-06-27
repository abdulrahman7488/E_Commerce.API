using System.Linq.Expressions;

namespace E_Commerce.Domain.Specifications;

public interface ISpecification<T>
{
    // Where Condition
    Expression<Func<T, bool>>? Criteria { get; }

    // List of Includes (.Include(p => p.Brand))
    ICollection<Expression<Func<T, object>>> Includes { get; }

    // Sorting
    Expression<Func<T, object>>? OrderBy { get; }
    Expression<Func<T, object>>? OrderByDescending { get; }

    // Pagination
    int Skip { get; }
    int Take { get; }
    bool IsPaginationEnabled { get; }
}
