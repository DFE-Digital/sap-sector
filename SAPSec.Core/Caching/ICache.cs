namespace SAPSec.Core.Caching;

public interface ICache : IAsyncDisposable
{
    Task<TValue?> GetAsync<TValue>(string key) where TValue : class;
    Task SetAsync<TValue>(string key, TValue value) where TValue : class;
    Task ClearAsync();
}
