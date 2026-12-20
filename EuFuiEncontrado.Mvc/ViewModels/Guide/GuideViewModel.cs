using EuFuiEncontrado.Mvc.Models;
using EuFuiEncontrado.Mvc.Services.Guide;

namespace EuFuiEncontrado.Mvc.ViewModels.Guide;

public sealed class GuideViewModel
{
    public GuideFlowStep Flow { get; set; } = null!;
    public string? CurrentStep { get; set; }
    public string? JourneyId { get; set; }
    public string? SecondChoiceId { get; set; }
    public string? ThirdChoiceId { get; set; }
    public string? SelectedChoiceId { get; set; }
    public string? ValidationMessage { get; set; }

    public GuidePersonalizedResult? PersonalizedResult { get; set; }
    public string ResultImagePath => GuideResultImageCatalog.GetPath(JourneyId, SecondChoiceId, ThirdChoiceId);
    public Article? PrimaryArticle { get; set; }
    public IReadOnlyList<Article> ComplementaryArticles { get; set; } = [];

    public string? WhatsAppUrl { get; set; }
    public bool HasResult => Flow?.IsComplete == true;
}
