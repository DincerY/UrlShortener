using MediatR;
using UrlShortener.Application.Common.Interfaces;
using UrlShortener.Domain.Entities;

namespace UrlShortener.Application.Urls.Commands
{

    public class CreateShortUrlCommandHandler : IRequestHandler<CreateShortUrlCommand, string>
    {
        private readonly IApplicationDbContext _context;

        public CreateShortUrlCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> Handle(CreateShortUrlCommand request, CancellationToken cancellationToken)
        {
            // Basit bir kısa kod üretici
            string shortCode = GenerateShortCode();

            // ShortUrl oluştur
            var entity = new ShortUrl(request.OriginalUrl, shortCode);
            _context.ShortUrls.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return shortCode;
        }

        private string GenerateShortCode()
        {
            var chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, 6)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
