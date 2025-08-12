namespace UrlShortener.Domain.Entities
{
    public class ShortUrl
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string OriginalUrl { get; private set; }
        public string ShortCode { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public int VisitCount { get; private set; } = 0;

        private ShortUrl() { } // EF Core için

        public ShortUrl(string originalUrl, string shortCode)
        {
            OriginalUrl = originalUrl;
            ShortCode = shortCode;
        }

        public void IncrementVisit()
        {
            VisitCount++;
        }
    }
}
