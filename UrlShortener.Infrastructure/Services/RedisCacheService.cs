using StackExchange.Redis;
using UrlShortener.Application.Common.Interfaces;

namespace UrlShortener.Infrastructure.Services
{
    public class RedisCacheService : ICacheService
    {
        private readonly StackExchange.Redis.IDatabase _cache;

        public RedisCacheService(IConnectionMultiplexer connectionMultiplexer)
        {
            _cache = connectionMultiplexer.GetDatabase();
        }

        public async Task<string?> GetAsync(string key)
        {
            return await GetOriginalUrlAsync(key);
        }
        public async Task SetAsync(string key, string value, TimeSpan? expiry = null)
        {
            await SetOriginalUrlAsync(key, value, expiry);
        }

        private async Task<string?> GetOriginalUrlAsync(string shortCode)
        {
            return await _cache.StringGetAsync(shortCode);
        }

        

        private async Task SetOriginalUrlAsync(string shortCode, string originalUrl, TimeSpan? expiry = null)
        {
            expiry ??= TimeSpan.FromDays(1); // 1 gün sakla
            await _cache.StringSetAsync(shortCode, originalUrl, expiry);
        }
    }
}
