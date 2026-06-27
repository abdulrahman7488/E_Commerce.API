using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Specifications;

/// <summary>
/// Same filters as ProductWithBrandAndTypeSpecification
/// but WITHOUT pagination — used to get total count for the pagination header.
/// </summary>
public class ProductCountSpecification : BaseSpecification<Product>
{
    public ProductCountSpecification(ProductSpecParams specParams)
    {
        AddCriteria(p =>
            (!specParams.BrandId.HasValue || p.BrandId == specParams.BrandId.Value) &&
            (!specParams.TypeId.HasValue  || p.TypeId  == specParams.TypeId.Value)  &&
            (string.IsNullOrEmpty(specParams.Search) || p.Name.ToLower().Contains(specParams.Search))
        );
    }
}
