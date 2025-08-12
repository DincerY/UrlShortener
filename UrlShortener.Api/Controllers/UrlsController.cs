using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UrlShortener.Application.Urls.Commands;

namespace UrlShortener.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UrlsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IConfiguration _configuration;

        public UrlsController(IMediator mediator, IConfiguration configuration)
        {
            _mediator = mediator;
            _configuration = configuration;
        }

        [HttpPost]
        public async Task<IActionResult> CreateShortUrl([FromBody] CreateShortUrlCommand command)
        {
            var shortCode = await _mediator.Send(command);

            var baseUrl = _configuration["BaseUrl"] ?? "https://localhost:5001";
            var shortUrl = $"{baseUrl}/{shortCode}";

            return Ok(new { shortUrl });
        }
    }
}
