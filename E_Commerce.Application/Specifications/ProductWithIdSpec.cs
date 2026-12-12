using E_Commerce.Domain.Entities.Product;
using System.Linq.Expressions;

namespace E_Commerce.Application.Specifications;

public class ProductWithIdSpec : BaseSpecification<Product, int>
{
    public ProductWithIdSpec(HashSet<int> productIds) : base(p=>productIds.Contains(p.Id))
    {
    }
}
