using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SAPSec.Core.Caching;
using StackExchange.Redis;
using System.Text.Json;

namespace SAPSec.Infrastructure.Redis;

/// <summary>
/// Redis implementation of <see cref="ICache"/>. 
/// </summary>
/// <param name="settings">Settings object containing the Redis connection string</param>
/// <param name="logger">Logger object</param>
public class RedisCache(IOptions<RedisSettings> settings, ILogger<RedisCache> logger) : ICache
{
    private Lazy<ConnectionMultiplexer> _conn = new Lazy<ConnectionMultiplexer>(
        () => ConnectionMultiplexer.Connect(settings.Value.ConnectionString),
        LazyThreadSafetyMode.ExecutionAndPublication);

    public async Task<TValue?> GetAsync<TValue>(string key)
        where TValue : class
    {
        var db = _conn.Value.GetDatabase();

        var json = (string?)(await db.StringGetAsync(key));

        try
        {
            if (json is not null && JsonSerializer.Deserialize<TValue>(json) is TValue cachedValue)
            {
                return cachedValue;
            }
        }
        catch (JsonException ex)
        {
            throw new ApplicationException($"Error deserializing cached value for key {key} to type {typeof(TValue).Name}: {ex.Message}{Environment.NewLine} {json}", ex);
        }

        return default;
    }

    public async Task SetAsync<TValue>(string key, TValue value)
        where TValue : class
    {
        var db = _conn.Value.GetDatabase();

        await db.StringSetAsync(key, JsonSerializer.Serialize(value));
    }

    public async Task ClearAsync()
    {
        var db = _conn.Value.GetDatabase();
        foreach (var server in _conn.Value.GetServers())
        {
            await foreach (var key in server.KeysAsync())
            {
                logger.LogInformation("Deleting key {Key}", key);
                await db.KeyDeleteAsync(key);
            }
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _conn.Value.DisposeAsync();
    }
}
