using E_Commerce.Domain.Entities.Basket;

namespace E_Commerce.Domain.Contracts;

public interface IBasketRepository
{
    Task<CustomerBasket> GetBasketAsync(string basketId);
    Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? TTL = default);
    Task<bool> DeleteBasketasync(string basketId);
}
