namespace SAPSec.Core.Caching;

/// <summary>
/// Implementation of <see cref="ICache"/> that uses two other cache implementations to provide two
/// distinct levels of caching. The outer cache is first checked, and on a cache miss the inner cache
/// is then checked. This is indended to be used for when a cache implementation still has some overhead
/// e.g. a network request, so the outer cache can further optimise requests for same cache value.
/// </summary>
/// <typeparam name="TOuterCache">The cache to be used for the outer layer of caching e.g. a memory or HTTP request cache</typeparam>
/// <typeparam name="TInnerCache">The cache to be used for the inner layer of caching e.g. Redis or other network-based cache</typeparam>
/// <param name="outerCache">The outer cache</param>
/// <param name="innerCache">The inner cache</param>
public class NestedCache<TOuterCache, TInnerCache>(TOuterCache outerCache, TInnerCache innerCache)
    : ICache
    where TOuterCache : class, ICache
    where TInnerCache : class, ICache
{
    public async Task<TValue?> GetAsync<TValue>(string key)
        where TValue : class
    {
        var value = await outerCache.GetAsync<TValue>(key);
        if (value is null)
        {
            value = await innerCache.GetAsync<TValue>(key);
        }

        return value;
    }

    public async Task SetAsync<TValue>(string key, TValue value)
        where TValue : class
    {
        await outerCache.SetAsync(key, value);
        await innerCache.SetAsync(key, value);
    }

    public async Task ClearAsync()
    {
        await innerCache.ClearAsync();
        await outerCache.ClearAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await innerCache.DisposeAsync();
        await outerCache.DisposeAsync();
    }
}
