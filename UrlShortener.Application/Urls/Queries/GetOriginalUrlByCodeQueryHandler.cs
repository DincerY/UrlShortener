using MediatR;
using Microsoft.EntityFrameworkCore;
using UrlShortener.Application.Common.Interfaces;

namespace UrlShortener.Application.Urls.Queries
{
    public class GetOriginalUrlByCodeQueryHandler : IRequestHandler<GetOriginalUrlByCodeQuery, string?>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICacheService _cache;

        public GetOriginalUrlByCodeQueryHandler(IApplicationDbContext context, ICacheService cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<string?> Handle(GetOriginalUrlByCodeQuery request, CancellationToken cancellationToken)
        {
            var cached = await _cache.GetAsync(request.ShortCode);
            if (!string.IsNullOrEmpty(cached))
                return cached;

            var shortUrl = await _context.ShortUrls
                .FirstOrDefaultAsync(x => x.ShortCode == request.ShortCode, cancellationToken);

            if (shortUrl is null)
                return null;

            shortUrl.IncrementVisit();
            await _context.SaveChangesAsync(cancellationToken);

            await _cache.SetAsync(shortUrl.ShortCode, shortUrl.OriginalUrl, TimeSpan.FromHours(6));

            return shortUrl.OriginalUrl;
        }
    }
}
