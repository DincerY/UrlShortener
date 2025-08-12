using MediatR;

namespace UrlShortener.Application.Urls.Queries
{
    public class GetOriginalUrlByCodeQuery : IRequest<string?>
    {
        public string ShortCode { get; set; }

        public GetOriginalUrlByCodeQuery(string shortCode)
        {
            ShortCode = shortCode;
        }
    }
}
