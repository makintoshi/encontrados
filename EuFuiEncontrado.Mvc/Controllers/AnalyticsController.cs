using EuFuiEncontrado.Mvc.Models;
using EuFuiEncontrado.Mvc.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace EuFuiEncontrado.Mvc.Controllers;

[ApiController]
[Route("analytics")]
public sealed class AnalyticsController(
    IAnalyticsRepository repository,
    ILogger<AnalyticsController> logger) : ControllerBase
{
    private static readonly HashSet<string> AllowedEventTypes =
    [
        "page_view", "article_view", "question_view", "collection_view",
        "guide_view", "whatsapp_click", "content_navigation", "guide_journey_selected", "guide_second_choice", "guide_third_choice", "guide_result"
    ];

    [AllowAnonymous]
    [HttpPost("event")]
    [IgnoreAntiforgeryToken]
    [RequestSizeLimit(4096)]
    public async Task<IActionResult> Track(
        [FromBody] AnalyticsEventRequest request,
        CancellationToken cancellationToken)
    {
        if (request is null ||
            string.IsNullOrWhiteSpace(request.EventType) ||
            !AllowedEventTypes.Contains(request.EventType) ||
            string.IsNullOrWhiteSpace(request.VisitorId) ||
            !Guid.TryParse(request.VisitorId, out _) ||
            string.IsNullOrWhiteSpace(request.Path) ||
            request.Path.Length > 300 ||
            !request.Path.StartsWith('/') ||
            request.Path.StartsWith("//"))
        {
            return BadRequest();
        }

        // Admin routes, query strings, IPs, user agents and personal data are never stored.
        if (request.Path.StartsWith("/admin", StringComparison.OrdinalIgnoreCase))
            return NoContent();

        try
        {
            var path = CleanPath(request.Path);
            var previousPath = string.IsNullOrWhiteSpace(request.PreviousPath)
                ? null
                : CleanPath(request.PreviousPath);
            var contentId = Limit(request.ContentId, 120);
            var contentTitle = Limit(request.ContentTitle, 180);
            var referrerHost = LimitHost(request.ReferrerHost);
            var deviceType = request.DeviceType is "mobile" or "tablet" or "desktop"
                ? request.DeviceType
                : "unknown";

            await repository.SaveAsync(new AnalyticsEvent
            {
                EventType = request.EventType,
                OccurredAtUtc = DateTime.UtcNow,
                VisitorId = request.VisitorId,
                Path = path,
                PreviousPath = previousPath,
                ContentId = contentId,
                ContentTitle = contentTitle,
                ReferrerHost = referrerHost,
                DeviceType = deviceType,
                JourneyId = Limit(request.JourneyId, 80),
                SecondChoiceId = Limit(request.SecondChoiceId, 80),
                ThirdChoiceId = Limit(request.ThirdChoiceId, 80)
            }, cancellationToken);

            return NoContent();
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Não foi possível registrar um evento de analytics.");
            return StatusCode(StatusCodes.Status503ServiceUnavailable);
        }
    }

    private static string CleanPath(string value)
    {
        var path = value.Split('?', '#')[0];
        return path.Length <= 300 ? path : path[..300];
    }

    private static string? Limit(string? value, int maxLength) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim()[..Math.Min(value.Trim().Length, maxLength)];

    private static string? LimitHost(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var host = value.Trim().ToLowerInvariant();
        return Regex.IsMatch(host, @"^[a-z0-9.-]{1,180}$") ? host : null;
    }
}
