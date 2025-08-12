
namespace UrlShortener.Application.Common.Interfaces
{
    public interface ICacheService
    {
        Task<string?> GetAsync(string key);
        Task SetAsync(string key, string value, TimeSpan? expiry = null);
    }
}
