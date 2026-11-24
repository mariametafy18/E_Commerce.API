using E_Commerce.Domain.Entities.Common;

namespace E_Commerce.Domain.Entities.Product;

public class ProductBrand : BaseEntity<int>
{
    public string Name { get; set; }
}
