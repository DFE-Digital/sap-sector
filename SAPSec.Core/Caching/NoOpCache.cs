namespace SAPSec.Core.Caching;

/// <summary>
/// Implementation of <see cref="ICache"/> that does nothing - this is used when caching is turned off but an implementation
/// of <see cref="ICache"/> is still expected, e.g. in automated tests when cleardown is done after every test, or
/// <see cref="CachedUseCase{TRequest, TResponse}"/> which expects an <see cref="ICache"/> instance.
/// </summary>
public class NoOpCache : ICache
{
    public Task<TValue?> GetAsync<TValue>(string key)
        where TValue : class => Task.FromResult((TValue?)null);

    public Task SetAsync<TValue>(string key, TValue value)
        where TValue : class => Task.CompletedTask;

    public Task ClearAsync() => Task.CompletedTask;

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}