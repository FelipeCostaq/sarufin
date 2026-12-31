using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaruFin.Application.Interfaces;

namespace SaruFin.Api.Controllers;

[Authorize]
[ApiController]
[Route("market")]
public class MarketController(IMarketCalendar calendar, IQuoteProvider quotes, TimeProvider clock) : ControllerBase
{
    [HttpGet("status")]
    public IActionResult Status()
    {
        return Ok(
            new
            {
                marketOpen = calendar.IsOpen(clock.GetUtcNow().UtcDateTime)
            });
    }

    [HttpGet("quotes/{ticker}")]
    public async Task<IActionResult> Quote(string ticker, CancellationToken ct)
    {
        var quote = await quotes.GetQuoteAsync(ticker.ToUpperInvariant(), ct);

        if (quote is null)
            return NotFound();

        return Ok(quote);
    }
}