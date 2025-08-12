using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UrlShortener.Application.Urls.Queries;

namespace UrlShortener.Api.Controllers
{
    [ApiController]
    public class RedirectController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RedirectController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{shortCode}")]
        public async Task<IActionResult> RedirectToOriginal(string shortCode)
        {
            var originalUrl = await _mediator.Send(new GetOriginalUrlByCodeQuery(shortCode));

            if (originalUrl is null)
                return NotFound();

            return Redirect(originalUrl); // 302 Redirect
        }
    }
}
