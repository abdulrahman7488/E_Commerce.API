using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Specifications;

/// <summary>
/// Spec for: Get All Products OR Get By Id
/// Always includes Brand and Type.
/// Supports filtering, searching, sorting, and pagination.
/// </summary>
public class ProductWithBrandAndTypeSpecification : BaseSpecification<Product>
{
    // ── Get ALL products (with filters / sort / pagination) ───────────────
    public ProductWithBrandAndTypeSpecification(ProductSpecParams specParams)
    {
        // Includes
        AddInclude(p => p.Brand!);
        AddInclude(p => p.Type!);

        // Filtering + Search combined in one Criteria
        AddCriteria(p =>
            (!specParams.BrandId.HasValue || p.BrandId == specParams.BrandId.Value) &&
            (!specParams.TypeId.HasValue  || p.TypeId  == specParams.TypeId.Value)  &&
            (string.IsNullOrEmpty(specParams.Search) || p.Name.ToLower().Contains(specParams.Search))
        );

        // Sorting
        switch (specParams.Sort)
        {
            case "nameAsc":
                AddOrderBy(p => p.Name);
                break;
            case "nameDesc":
                AddOrderByDescending(p => p.Name);
                break;
            case "priceAsc":
                AddOrderBy(p => p.Price);
                break;
            case "priceDesc":
                AddOrderByDescending(p => p.Price);
                break;
            default:
                AddOrderBy(p => p.Name); // default sort
                break;
        }

        // Pagination
        ApplyPagination(specParams.PageIndex, specParams.PageSize);
    }

    // ── Get Product BY ID ─────────────────────────────────────────────────
    public ProductWithBrandAndTypeSpecification(int id)
    {
        AddInclude(p => p.Brand!);
        AddInclude(p => p.Type!);
        AddCriteria(p => p.Id == id);
    }
}
