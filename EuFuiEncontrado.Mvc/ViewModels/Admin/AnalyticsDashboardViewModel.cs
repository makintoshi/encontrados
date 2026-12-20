namespace EuFuiEncontrado.Mvc.ViewModels.Admin;

public sealed class AnalyticsDashboardViewModel
{
    public int PeriodDays { get; set; }
    public int TotalViews { get; set; }
    public int UniqueVisitors { get; set; }
    public int ArticleViews { get; set; }
    public int QuestionViews { get; set; }
    public int GuideViews { get; set; }
    public int CollectionViews { get; set; }
    public int WhatsAppClicks { get; set; }
    public int GuideJourneyStarts { get; set; }
    public int GuideSecondAnswers { get; set; }
    public int GuideResults { get; set; }
    public IReadOnlyList<AnalyticsRankItem> TopGuideJourneys { get; set; } = [];
    public IReadOnlyList<AnalyticsRankItem> TopGuideNeeds { get; set; } = [];
    public IReadOnlyList<AnalyticsRankItem> TopGuideThirdChoices { get; set; } = [];
    public IReadOnlyList<AnalyticsRankItem> TopGuideResults { get; set; } = [];
    public IReadOnlyList<AnalyticsRankItem> TopArticles { get; set; } = [];
    public IReadOnlyList<AnalyticsRankItem> TopQuestions { get; set; } = [];
    public IReadOnlyList<AnalyticsDayItem> DailyViews { get; set; } = [];
    public IReadOnlyList<AnalyticsRankItem> TopPreviousPages { get; set; } = [];
    public IReadOnlyList<AnalyticsRankItem> Devices { get; set; } = [];
}

public sealed record AnalyticsRankItem(string Label, int Count);
public sealed record AnalyticsDayItem(string DateLabel, int Count);
