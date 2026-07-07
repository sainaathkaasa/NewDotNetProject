using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;

namespace NewDotNetRandomProject.Caching;

public sealed class DistributedCacheService(
    IDistributedCache cache,
    IOptions<CacheOptions> options,
    ILogger<DistributedCacheService> logger) : ICacheService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly TimeSpan _defaultExpiration = TimeSpan.FromMinutes(
        Math.Max(options.Value.DefaultExpirationMinutes, 1));

    public async Task<T> GetOrCreateAsync<T>(
        string key,
        Func<Task<T>> factory,
        TimeSpan? absoluteExpiration = null)
    {
        try
        {
            var cachedValue = await cache.GetStringAsync(key);
            if (!string.IsNullOrWhiteSpace(cachedValue))
            {
                logger.LogInformation("Cache hit for {CacheKey}.", key);
                return JsonSerializer.Deserialize<T>(cachedValue, JsonOptions)!;
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Cache read failed for {CacheKey}. Falling back to data source.", key);
            return await factory();
        }

        logger.LogInformation("Cache miss for {CacheKey}.", key);
        var value = await factory();

        try
        {
            await cache.SetStringAsync(
                key,
                JsonSerializer.Serialize(value, JsonOptions),
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = absoluteExpiration ?? _defaultExpiration
                });

            await TrackKeyAsync(key);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Cache write failed for {CacheKey}. Continuing without cache.", key);
        }

        return value;
    }

    public async Task RemoveAsync(string key)
    {
        try
        {
            await cache.RemoveAsync(key);
            logger.LogInformation("Removed cache key {CacheKey}.", key);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Cache remove failed for {CacheKey}.", key);
        }
    }

    public async Task RemoveByPrefixAsync(string prefix)
    {
        try
        {
            var keys = await GetTrackedKeysAsync();
            var matchingKeys = keys
                .Where(key => key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                .ToArray();

            foreach (var key in matchingKeys)
            {
                await cache.RemoveAsync(key);
            }

            if (matchingKeys.Length > 0)
            {
                var remainingKeys = keys.Except(matchingKeys, StringComparer.OrdinalIgnoreCase).ToArray();
                await cache.SetStringAsync(
                    CacheKeys.KeyIndex,
                    JsonSerializer.Serialize(remainingKeys, JsonOptions),
                    new DistributedCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(1)
                    });
            }

            logger.LogInformation("Removed {CacheCount} cache keys with prefix {CachePrefix}.",
                matchingKeys.Length,
                prefix);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Cache prefix remove failed for {CachePrefix}.", prefix);
        }
    }

    private async Task TrackKeyAsync(string key)
    {
        var keys = await GetTrackedKeysAsync();
        if (keys.Contains(key, StringComparer.OrdinalIgnoreCase))
        {
            return;
        }

        keys.Add(key);
        await cache.SetStringAsync(
            CacheKeys.KeyIndex,
            JsonSerializer.Serialize(keys, JsonOptions),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(1)
            });
    }

    private async Task<List<string>> GetTrackedKeysAsync()
    {
        var index = await cache.GetStringAsync(CacheKeys.KeyIndex);
        return string.IsNullOrWhiteSpace(index)
            ? []
            : JsonSerializer.Deserialize<List<string>>(index, JsonOptions) ?? [];
    }
}
