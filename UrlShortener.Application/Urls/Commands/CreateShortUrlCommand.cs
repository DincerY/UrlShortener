using MediatR;

namespace UrlShortener.Application.Urls.Commands
{
    public class CreateShortUrlCommand : IRequest<string>
    {
        public string OriginalUrl { get; set; } = string.Empty;
    }
}
