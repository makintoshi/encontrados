using EuFuiEncontrado.Mvc.Repositories;
using EuFuiEncontrado.Mvc.Models;
using EuFuiEncontrado.Mvc.ViewModels.Admin;
using EuFuiEncontrado.Mvc.Services.Guide;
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
                GuideJourneyStarts = events.Count(x => x.EventType == "guide_journey_selected"),
                GuideSecondAnswers = events.Count(x => x.EventType == "guide_second_choice"),
                GuideResults = events.Count(x => x.EventType == "guide_result"),
                TopGuideJourneys = Rank(events.Where(x => x.EventType == "guide_journey_selected"), x =>
                    GuideFlowCatalog.FindJourney(x.JourneyId)?.Title ?? x.JourneyId ?? "Não identificado"),
                TopGuideNeeds = Rank(events.Where(x => x.EventType == "guide_second_choice"), x => GetSecondChoiceLabel(x.JourneyId, x.SecondChoiceId)),
                TopGuideThirdChoices = Rank(events.Where(x => x.EventType == "guide_third_choice"), x => GetThirdChoiceLabel(x.JourneyId, x.SecondChoiceId, x.ThirdChoiceId)),
                TopGuideResults = Rank(events.Where(x => x.EventType == "guide_result"), x =>
                    GuidePersonalizedResultCatalog.TryGet(x.JourneyId ?? "", x.SecondChoiceId ?? "", x.ThirdChoiceId ?? "", out var result)
                        ? result.Title : GetThirdChoiceLabel(x.JourneyId, x.SecondChoiceId, x.ThirdChoiceId)),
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

    private static string GetSecondChoiceLabel(string? journeyId, string? secondChoiceId)
    {
        var journey = GuideFlowCatalog.FindJourney(journeyId ?? string.Empty);
        return journey?.SecondQuestion.Choices.FirstOrDefault(x => x.Id == secondChoiceId)?.Text
            ?? secondChoiceId ?? "Não identificado";
    }

    private static string GetThirdChoiceLabel(string? journeyId, string? secondChoiceId, string? thirdChoiceId)
    {
        var journey = GuideFlowCatalog.FindJourney(journeyId ?? string.Empty);
        if (journey is not null && journey.ThirdQuestions.TryGetValue(secondChoiceId ?? string.Empty, out var question))
            return question.Choices.FirstOrDefault(x => x.Id == thirdChoiceId)?.Text ?? thirdChoiceId ?? "Não identificado";
        return thirdChoiceId ?? "Não identificado";
    }

    private static IReadOnlyList<AnalyticsRankItem> Rank(
        IEnumerable<AnalyticsEvent> events, Func<AnalyticsEvent, string> selector) =>
        events.GroupBy(selector)
            .Select(group => new AnalyticsRankItem(group.Key, group.Count()))
            .OrderByDescending(item => item.Count)
            .Take(10)
            .ToList();
}
