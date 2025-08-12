using Microsoft.Extensions.Caching.Memory;
using UrlShortener.Application.Common.Interfaces;


namespace UrlShortener.Infrastructure.Services
{
    public class InMemoryCacheService : ICacheService
    {
        private readonly IMemoryCache _memoryCache;

        public InMemoryCacheService(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public Task<string?> GetAsync(string key)
        {
            if (_memoryCache.TryGetValue(key, out string? value))
                return Task.FromResult<string?>(value);

            return Task.FromResult<string?>(null);
        }

        public Task SetAsync(string key, string value, TimeSpan? expiry = null)
        {
            var options = new MemoryCacheEntryOptions();

            if (expiry.HasValue)
                options.SetAbsoluteExpiration(expiry.Value);

            _memoryCache.Set(key, value, options);
            return Task.CompletedTask;
        }
    }
}