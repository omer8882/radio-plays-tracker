using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RadioPlaysTracker.Core.Interfaces;

namespace RadioPlaysTracker.Api.Controllers;

/// <summary>
/// Anonymous usage counters. Stores daily totals only; see UsageCount.
/// </summary>
[ApiController]
[Route("api/usage")]
[ApiExplorerSettings(IgnoreApi = true)]
public class UsageController : ControllerBase
{
    public const string RateLimitPolicy = "Usage";

    // The endpoint is public, so only these exact pairs are accepted: a caller can
    // neither fill the table with junk rows nor smuggle personal data into it.
    // Keep in step with frontend/radio-plays/src/usage.js.
    private static readonly Dictionary<string, string[]> AllowedLabels = new()
    {
        ["page_view"] = ["home", "top_hits", "station", "song", "artist", "contact", "privacy"],
        ["song_open"] = [""],
        ["search_select"] = [""],
        ["time_search"] = [""],
        ["outbound"] = ["spotify", "apple_music", "youtube"]
    };

    private readonly IUsageRepository _usageRepository;

    public UsageController(IUsageRepository usageRepository)
    {
        _usageRepository = usageRepository;
    }

    // Query string rather than a body, so navigator.sendBeacon can call it
    // without a CORS preflight.
    [HttpPost]
    [EnableRateLimiting(RateLimitPolicy)]
    public async Task<IActionResult> Record(
        [FromQuery(Name = "event")] string? eventName,
        [FromQuery] string? label,
        CancellationToken cancellationToken)
    {
        label ??= "";
        if (eventName is null
            || !AllowedLabels.TryGetValue(eventName, out var labels)
            || !labels.Contains(label))
        {
            return BadRequest();
        }

        await _usageRepository.IncrementAsync(eventName, label, cancellationToken);
        return NoContent();
    }
}
