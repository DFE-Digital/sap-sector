
using SAPSec.Core.Caching;

namespace SAPSec.Web.Caching;

/// <summary>
/// Implementation of <see cref="ICache"/> that caches values in the current <see cref="HttpContext"/> using the
/// <see cref="HttpContext.Items"/> collection. This is used as a small performance enhanceement to ensure an 
/// expensive-to-generate object is only retrieved once per HTTP request. Commonly used in combination with
/// <see cref="NestedCache{TOuterCache, TInnerCache}"/> to reduce network requests e.g. when looking up the same
/// cached value in Redis. No caching is performed if there is no current HTTP context.s
/// </summary>
/// <param name="contextAccessor">The HTTP context accessor</param>
public class HttpRequestCache(IHttpContextAccessor contextAccessor) : ICache
{
    public Task<TValue?> GetAsync<TValue>(string key)
        where TValue : class
    {
        var httpContext = contextAccessor.HttpContext;

        // If HttpContext is null (e.g. on application startup) bypass cache altogether
        if (httpContext is null || !httpContext.Items.TryGetValue(key, out var item))
        {
            return Task.FromResult((TValue?)null);
        }

        return Task.FromResult((TValue?)item);
    }

    public Task SetAsync<TValue>(string key, TValue value)
        where TValue : class
    {
        var httpContext = contextAccessor.HttpContext;

        // If HttpContext is null (e.g. on application startup) bypass cache altogether
        if (httpContext is null)
        {
            return Task.CompletedTask;
        }

        httpContext.Items[key] = value;

        return Task.CompletedTask;
    }

    public Task ClearAsync()
    {
        var httpContext = contextAccessor.HttpContext;
        if (httpContext is null)
        {
            return Task.CompletedTask;
        }

        httpContext.Items.Clear();

        return Task.CompletedTask;
    }

    public ValueTask DisposeAsync()
    {
        return ValueTask.CompletedTask;
    }
}