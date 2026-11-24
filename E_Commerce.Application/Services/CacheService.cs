using E_Commerce.Application.Contracts;
using E_Commerce.Domain.Contracts;
using System.Text.Json;

namespace E_Commerce.Application.Services;

public class CacheService : ICacheService
{
    private readonly ICacheRepository cacheRepository;

    public CacheService(ICacheRepository cacheRepository)
    {
        this.cacheRepository = cacheRepository;
    }
    public async Task<string?> GetDataAsync(string cacheKey)
    => await cacheRepository.GetAsync(cacheKey);

    public async Task SetDataAsync(string cacheKey, object cacheValue, TimeSpan? TTL = null)
    {
        var jsonValue = JsonSerializer.Serialize(cacheValue, new JsonSerializerOptions()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
        await cacheRepository.SetAsync(cacheKey, jsonValue, TTL);
    }
}
