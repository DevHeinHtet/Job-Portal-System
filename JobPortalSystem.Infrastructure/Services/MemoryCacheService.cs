using JobPortalSystem.Application.Common.Interfaces;
using JobPortalSystem.Infrastructure.Configurations;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace JobPortalSystem.Infrastructure.Services
{
    public class MemoryCacheService : ICacheService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly CacheSettings _cacheSettings;
        private readonly ILogger<MemoryCacheService> _logger;

        public MemoryCacheService(
            IMemoryCache memoryCache,
            IOptions<CacheSettings> cacheSettings,
            ILogger<MemoryCacheService> logger)
        {
            _memoryCache = memoryCache;
            _cacheSettings = cacheSettings.Value;
            _logger = logger;
        }

        public Task<T> GetAsync<T>(string key, CancellationToken cancellationToken = default)
        {
            try
            {
                var cacheKey = GetCacheKey(key);
                if (_memoryCache.TryGetValue(cacheKey, out T value))
                {
                    _logger.LogDebug("Cache hit for key: {Key}", key);
                    return Task.FromResult(value);
                }

                _logger.LogDebug("Cache miss for key: {Key}", key);
                return Task.FromResult(default(T));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting cache for key: {Key}", key);
                return Task.FromResult(default(T));
            }
        }

        public async Task<T> GetOrCreateAsync<T>(
            string key,
            Func<Task<T>> factory,
            TimeSpan? expiration = null,
            CancellationToken cancellationToken = default)
        {
            var cacheKey = GetCacheKey(key);

            if (_memoryCache.TryGetValue(cacheKey, out T cachedValue))
            {
                return cachedValue;
            }

            var value = await factory();

            if (value != null)
            {
                await SetAsync(key, value, expiration, cancellationToken);
            }

            return value;
        }

        public Task SetAsync<T>(
            string key,
            T value,
            TimeSpan? expiration = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var cacheKey = GetCacheKey(key);
                var cacheEntryOptions = new MemoryCacheEntryOptions
                {
                    SlidingExpiration = expiration ?? TimeSpan.FromMinutes(_cacheSettings.DefaultSlidingExpirationMinutes),
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(_cacheSettings.DefaultAbsoluteExpirationMinutes)
                };

                cacheEntryOptions.RegisterPostEvictionCallback((k, v, reason, state) =>
                {
                    _logger.LogDebug("Cache entry {Key} evicted. Reason: {Reason}", k, reason);
                });

                _memoryCache.Set(cacheKey, value, cacheEntryOptions);

                _logger.LogDebug("Cache set for key: {Key}", key);
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting cache for key: {Key}", key);
                return Task.CompletedTask;
            }
        }

        public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
        {
            try
            {
                var cacheKey = GetCacheKey(key);
                _memoryCache.Remove(cacheKey);
                _logger.LogDebug("Cache removed for key: {Key}", key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing cache for key: {Key}", key);
            }

            return Task.CompletedTask;
        }

        public Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default)
        {
            var cacheKey = GetCacheKey(key);
            var exists = _memoryCache.TryGetValue(cacheKey, out _);
            return Task.FromResult(exists);
        }

        public Task RefreshAsync(string key, CancellationToken cancellationToken = default)
        {
            try
            {
                var cacheKey = GetCacheKey(key);
                if (_memoryCache.TryGetValue(cacheKey, out object value))
                {
                    _memoryCache.Remove(cacheKey);
                    _memoryCache.Set(cacheKey, value, GetDefaultCacheEntryOptions());
                    _logger.LogDebug("Cache refreshed for key: {Key}", key);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error refreshing cache for key: {Key}", key);
            }

            return Task.CompletedTask;
        }

        public Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default)
        {
            // Note: IMemoryCache doesn't support scanning by prefix natively
            // This is a limitation of in-memory cache
            _logger.LogWarning("RemoveByPrefixAsync is not fully supported with IMemoryCache");
            return Task.CompletedTask;
        }

        public Task RemoveManyAsync(IEnumerable<string> keys, CancellationToken cancellationToken = default)
        {
            foreach (var key in keys)
            {
                RemoveAsync(key, cancellationToken);
            }

            return Task.CompletedTask;
        }

        public async Task<IDictionary<string, T>> GetManyAsync<T>(
            IEnumerable<string> keys,
            CancellationToken cancellationToken = default)
        {
            var result = new Dictionary<string, T>();

            foreach (var key in keys)
            {
                var value = await GetAsync<T>(key, cancellationToken);
                if (value != null)
                {
                    result[key] = value;
                }
            }

            return result;
        }

        public Task SetManyAsync<T>(
            IDictionary<string, T> values,
            TimeSpan? expiration = null,
            CancellationToken cancellationToken = default)
        {
            foreach (var kvp in values)
            {
                SetAsync(kvp.Key, kvp.Value, expiration, cancellationToken);
            }

            return Task.CompletedTask;
        }

        private string GetCacheKey(string key)
        {
            return $"{_cacheSettings.InstanceName}{key}";
        }

        private MemoryCacheEntryOptions GetDefaultCacheEntryOptions()
        {
            return new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(_cacheSettings.DefaultSlidingExpirationMinutes),
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(_cacheSettings.DefaultAbsoluteExpirationMinutes)
            };
        }
    }
}
