using Application.Interfaces;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Service;

public class CacheService(
    IMemoryCache _memorycache) : ICacheService
{
    private readonly IMemoryCache memoryCache = _memorycache;

    public Task<T?> GetAsync<T>(string key)
    {
        memoryCache.TryGetValue(key, out T? value);
        return Task.FromResult(value);
    }

    public Task RemoveAsync(string key)
    {
        memoryCache.Remove(key);
        return Task.CompletedTask;
    }

    public Task SetAsync<T>(string key, T value, TimeSpan? time = null)
    {
        memoryCache.Set(key, value, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = time ?? TimeSpan.FromMinutes(5)
        });
        return Task.CompletedTask;
    }

}
