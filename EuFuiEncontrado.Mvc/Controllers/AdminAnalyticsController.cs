using EuFuiEncontrado.Mvc.Repositories;
using EuFuiEncontrado.Mvc.Models;
using EuFuiEncontrado.Mvc.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EuFuiEncontrado.Mvc.Controllers;

[Authorize]
[Route("admin/analytics")]
public sealed class AdminAnalyticsController(IAnalyticsRepository repository, ILogger<AdminAnalyticsController> logger) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(int days = 30, CancellationToken cancellationToken = default)
    {
        days = days is 7 or 30 or 90 ? days : 30;
        try
        {
            var todayUtc = DateTime.UtcNow.Date;
            var startUtc = todayUtc.AddDays(-(days - 1));
            var events = await repository.GetSinceAsync(startUtc, cancellationToken);
            var pageViews = events.Where(x => x.EventType is "page_view" or "article_view" or "question_view" or "collection_view" or "guide_view").ToList();

            var model = new AnalyticsDashboardViewModel
            {
                PeriodDays = days,
                TotalViews = pageViews.Count,
                UniqueVisitors = pageViews.Select(x => x.VisitorId).Distinct().Count(),
                ArticleViews = events.Count(x => x.EventType == "article_view"),
                QuestionViews = events.Count(x => x.EventType == "question_view"),
                GuideViews = events.Count(x => x.EventType == "guide_view"),
                CollectionViews = events.Count(x => x.EventType == "collection_view"),
                WhatsAppClicks = events.Count(x => x.EventType == "whatsapp_click"),
                TopArticles = Rank(events.Where(x => x.EventType == "article_view"), x => x.ContentTitle ?? x.ContentId ?? x.Path),
                TopQuestions = Rank(events.Where(x => x.EventType == "question_view"), x => x.ContentTitle ?? x.ContentId ?? x.Path),
                DailyViews = Enumerable.Range(0, days)
                    .Select(offset => startUtc.AddDays(offset))
                    .Select(date => new AnalyticsDayItem(
                        date.ToString("dd/MM"),
                        pageViews.Count(x => x.OccurredAtUtc.Date == date)))
                    .ToList(),
                TopPreviousPages = Rank(pageViews.Where(x => !string.IsNullOrWhiteSpace(x.PreviousPath)), x => x.PreviousPath!),
                Devices = Rank(pageViews, x => x.DeviceType)
            };

            return View(model);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Falha ao carregar o painel de analytics.");
            TempData["AnalyticsError"] = "Não foi possível carregar os dados de Analytics. Verifique a conexão com o Firestore.";
            return View(new AnalyticsDashboardViewModel { PeriodDays = days });
        }
    }

    private static IReadOnlyList<AnalyticsRankItem> Rank(
        IEnumerable<AnalyticsEvent> events, Func<AnalyticsEvent, string> selector) =>
        events.GroupBy(selector)
            .Select(group => new AnalyticsRankItem(group.Key, group.Count()))
            .OrderByDescending(item => item.Count)
            .Take(10)
            .ToList();
}
