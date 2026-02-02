using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace Client.SignalRServer.MiddlewareExtensions
{
    
    public static class LockExtension
    {
        static DistributedCacheEntryOptions defaultExtension = new()
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
        };
        public static async Task<T?> GetOrCreateAsync<T>(
            this IDistributedCache cache,
            string key,
            Func<CancellationToken, Task<T>> factory,
            DistributedCacheEntryOptions options = null,
            CancellationToken cancellationToken = default)
        {
            var CachedValue = await cache.GetStringAsync(key, cancellationToken);
            T? value;
            if (!string.IsNullOrWhiteSpace(CachedValue)) {
                value = JsonSerializer.Deserialize<T>(CachedValue);
                if (value is not null) {
                    return value;
                }
            }
            var hasAcquireLock = await Semaphore.WaitAsync(TimeSpan.FromSeconds(5));
            if (!hasAcquireLock){
                throw new TimeoutException("Could not acquire lock. try again later.");
            }

            value = await factory(cancellationToken);
            if (value is null) {
                return default;
            }
            await cache.SetStringAsync(key, JsonSerializer.Serialize(value), options ?? default, cancellationToken);
            return default;
        }
    }
}
