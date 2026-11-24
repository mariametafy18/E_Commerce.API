using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Baskets;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Basket;

namespace E_Commerce.Application.Services;

public class BasketService : IBasketService
{
    private readonly IBasketRepository _basketRepository;
    private readonly IMapper mapper;

    public BasketService(IBasketRepository basketRepository, IMapper mapper)
    {
        _basketRepository = basketRepository;
        this.mapper = mapper;
    }
    public async Task<Result<BasketDTO>> CreateOrUpdateBasketAsync(BasketDTO basket, TimeSpan? TTL = null)
    {
        var customerBasket = mapper.Map<CustomerBasket>(basket);

        var basketResult = await _basketRepository.CreateOrUpdateBasketAsync(customerBasket, TTL);
        return basketResult == null ? Result<BasketDTO>.Fail(Error.Failure("BasketCreate.Failure", "Cannot  Create or Update Basket"))
            : Result<BasketDTO>.Ok(basket);
    }

    public async Task<Result<bool>> DeleteBasketAsync(string basketId)
    {
        var result = await _basketRepository.DeleteBasketasync(basketId);
        return result ? Result<bool>.Ok(true) : Result<bool>.Fail(Error.Failure("BasketDelete.Failure", "Cannot Delete Basket"));
    }

    public async Task<Result<BasketDTO>> GetBasketAsync(string basketId)
    {
        var basket = await _basketRepository.GetBasketAsync(basketId);
        return basket == null ? Result<BasketDTO>.Fail(Error.NotFound("Basket Not Found")) 
            : mapper.Map<BasketDTO>(basket);
    }
}
