using E_Commerce.Application.Common;
using E_Commerce.Domain.Entities.Product;

namespace E_Commerce.Application.Specifications;

public class ProductCountSpecification : BaseSpecification<Product, int>
{
    public ProductCountSpecification(ProductQueryParams queryParams) :
        base(p => (!queryParams.BrandId.HasValue || p.ProductBrandId == queryParams.BrandId.Value)
                && (!queryParams.TypeId.HasValue || p.ProductTypeId == queryParams.TypeId.Value)
                && (string.IsNullOrEmpty(queryParams.SearchValue) || p.Name.ToLower().Contains(queryParams.SearchValue.ToLower())))
    {
    }
}
