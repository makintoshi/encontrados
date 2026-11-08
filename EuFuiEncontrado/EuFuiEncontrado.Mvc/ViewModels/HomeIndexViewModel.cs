using EuFuiEncontrado.Mvc.Models;

namespace EuFuiEncontrado.Mvc.ViewModels;

public sealed class HomeIndexViewModel
{
    public IReadOnlyList<Question> FeaturedQuestions { get; init; } = [];
    public IReadOnlyList<Article> KnowingJesusArticles { get; init; } = [];
    public bool IsUsingFallbackContent { get; init; }
}
