using EuFuiEncontrado.Mvc.Models;

namespace EuFuiEncontrado.Mvc.ViewModels.Guide;

public sealed class GuideViewModel
{
    public string? SelectedOption { get; set; }
    public string? ResultTitle { get; set; }
    public string? ResultMessage { get; set; }
    public string? ResultQuestionSlug { get; set; }
    public bool HasResult { get; set; }
    public string? ExploreQuestionsUrl { get; set; }
    public IReadOnlyList<Article> RecommendedArticles { get; set; } = [];
    public IReadOnlyList<GuideOption> Options { get; } = GuideOptions.All;
}
