using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Baskets;

namespace E_Commerce.Application.Contracts;

public interface IBasketService
{
    Task<Result<BasketDTO>> GetBasketAsync(string basketId);
    Task<Result<BasketDTO>> CreateOrUpdateBasketAsync(BasketDTO basket, TimeSpan? TTL = default);
    Task<Result<bool>> DeleteBasketAsync(string basketId);

}
