using E_Commerce.API.Attributes;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ApiBaseController
    {
        private readonly IProductService _productService;
        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }
        //BaseUrl/api/Products(controllertName)
        //Get(verb)
        [HttpGet]
        [RediCache(60)]
        public async Task<ActionResult<PaginatedResult<ProductDto>>> GetAllProducts([FromQuery]ProductQueryParams queryParams)
        {
            var result = await _productService.GetAllProductsAsync(queryParams);

            return ToActionResult(result);

        }
        //BaseUrl/api/Products(controllertName)/id
        //Get(verb)
        [Authorize]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductDto>> GetProductById(int id)
        {
            var result = await _productService.GetProductByIdAsync(id);

            return ToActionResult(result);
        }
        //BaseUrl/api/Products(controllertName)/Types
        //Get(verb)
        [HttpGet("Types")]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTypes()
        {
            var result = await _productService.GetAllTypesAsync();

            return ToActionResult(result);
        }
        //BaseUrl/api/Products(controllertName)/Brands
        //Get(verb)
        [HttpGet("Brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAllBrands()
        {
            var result = await _productService.GetAllBrandsAsync();

            return ToActionResult(result);
        }

    }
}
