using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Product;

namespace E_Commerce.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }
    public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync()
    {
        var brands = await unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync();
        var data = mapper.Map<IReadOnlyList<BrandDto>>(brands);

        //return data;
        return Result<IReadOnlyList<BrandDto>>.Ok(data);
    }

    public async Task<Result<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams)
    {
        var spec = new ProductWithTypeAndBrand(queryParams);
        var specCount = new ProductCountSpecification(queryParams);
        var Count = await unitOfWork.GetRepository<Product, int>().CountAsync(specCount);
        var products = mapper.Map<IReadOnlyList<ProductDto>>(await unitOfWork.GetRepository<Product, int>().GetAllAsync(spec));
        var result = new PaginatedResult<ProductDto>(queryParams.PageIndex, queryParams.PageSize, Count, products);
        return Result<PaginatedResult<ProductDto>>.Ok(result);
    }

    public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync()
    {
        var types = mapper.Map<IReadOnlyList<TypeDto>>(await unitOfWork.GetRepository<ProductType, int>().GetAllAsync());
        return Result<IReadOnlyList<TypeDto>>.Ok(types);
    }

    public async Task<Result<ProductDto>> GetProductByIdAsync(int id)
    {
        var spec = new ProductWithTypeAndBrand(id);
        var product = await unitOfWork.GetRepository<Product, int>().GetByIdAsync(spec);
        if (product == null)
            return Result<ProductDto>.Fail(Error.NotFound("Product.NotFound", $"Product eith Id : {id} id not found"));
        return mapper.Map<ProductDto>(product);
    }
}
