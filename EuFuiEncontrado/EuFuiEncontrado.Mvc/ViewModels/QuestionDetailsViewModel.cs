using EuFuiEncontrado.Mvc.Models;

namespace EuFuiEncontrado.Mvc.ViewModels;

public sealed class QuestionDetailsViewModel
{
    public Question Question { get; init; } = new();
    public IReadOnlyList<Article> RecommendedArticles { get; init; } = [];
}
