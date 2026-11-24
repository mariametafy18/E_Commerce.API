using E_Commerce.Domain.Entities.Common;

namespace E_Commerce.Domain.Entities.Product;

public class ProductType : BaseEntity<int>
{
    public string Name { get; set; }
}
