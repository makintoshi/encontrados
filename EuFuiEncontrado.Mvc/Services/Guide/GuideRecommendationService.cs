using EuFuiEncontrado.Mvc.Models;
using EuFuiEncontrado.Mvc.Repositories;

namespace EuFuiEncontrado.Mvc.Services.Guide;

public sealed record GuideRecommendedContent(Article? PrimaryArticle, IReadOnlyList<Article> ComplementaryArticles);

public interface IGuideRecommendationService
{
    Task<GuideRecommendedContent> GetAsync(string journeyId, string secondChoiceId, string thirdChoiceId, CancellationToken cancellationToken = default);
}

public sealed class GuideRecommendationService(IArticleRepository articleRepository) : IGuideRecommendationService
{
    public async Task<GuideRecommendedContent> GetAsync(
        string journeyId,
        string secondChoiceId,
        string thirdChoiceId,
        CancellationToken cancellationToken = default)
    {
        if (!GuideRecommendationCatalog.TryGet(journeyId, secondChoiceId, thirdChoiceId, out var recommendation))
            return new GuideRecommendedContent(null, []);

        var ids = new[] { recommendation.PrimaryArticleId }
            .Concat(recommendation.ComplementaryArticleIds)
            .ToArray();

        var articles = await articleRepository.GetPublishedByIdsAsync(ids, cancellationToken);
        var byId = articles.ToDictionary(x => x.Id, StringComparer.Ordinal);

        byId.TryGetValue(recommendation.PrimaryArticleId, out var primary);
        var complementary = recommendation.ComplementaryArticleIds
            .Where(byId.ContainsKey)
            .Select(id => byId[id])
            .ToList();

        return new GuideRecommendedContent(primary, complementary);
    }
}
