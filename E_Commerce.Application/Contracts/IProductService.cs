using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.Common;

namespace E_Commerce.Application.Contracts;

public interface IProductService
{
    Task<Result<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams);
    Task<Result<ProductDto>> GetProductByIdAsync(int id);
    Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync();
    Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync();
}
