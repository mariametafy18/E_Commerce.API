using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Basket;
using StackExchange.Redis;
using System.Text.Json;

namespace E_Commerce.Infrastructure.Repositories;

public class BasketRepository : IBasketRepository
{
    private readonly IDatabase _database;
    public BasketRepository(IConnectionMultiplexer connection)
    {
        _database = connection.GetDatabase();
    }
    public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? TTL = null)
    {
        var value = JsonSerializer.Serialize(basket);
        // key => basketId
        // value => basket
        var result = await _database.StringSetAsync(basket.Id, value, TTL ?? TimeSpan.FromDays(7));
        return result ? basket : null;
    }

    public async Task<bool> DeleteBasketasync(string basketId)
    {
        return await _database.KeyDeleteAsync(basketId);
    }

    public async Task<CustomerBasket?> GetBasketAsync(string basketId)
    {
        var basket = await _database.StringGetAsync(basketId);

        return basket.IsNullOrEmpty ? null : JsonSerializer.Deserialize<CustomerBasket>(basket!);
    }
}
