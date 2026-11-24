namespace E_Commerce.Application.Contracts;

public interface ICacheService
{
    Task<string?> GetDataAsync(string cacheKey);
    Task SetDataAsync(string cacheKey, object cacheValue, TimeSpan? TTL = default);;   
}
