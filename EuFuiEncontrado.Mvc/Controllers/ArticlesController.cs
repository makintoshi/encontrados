using EuFuiEncontrado.Mvc.Repositories;
using EuFuiEncontrado.Mvc.Content;
using Microsoft.AspNetCore.Mvc;

namespace EuFuiEncontrado.Mvc.Controllers;

public class ArticlesController(IArticleRepository articleRepository, MarkdownContentRenderer markdownRenderer) : Controller
{
    [HttpGet("/colecao/conhecendo-jesus")]
    public async Task<IActionResult> Collection(CancellationToken cancellationToken)
    {
        var articles = await articleRepository.GetPublishedCollectionAsync(
            "conhecendo-jesus", cancellationToken);

        ViewData["AnalyticsEventType"] = "collection_view";
        return View("Collection", articles);
    }

    [HttpGet("/artigos/{slug}")]
    public async Task<IActionResult> Details(string slug, CancellationToken cancellationToken)
    {
        var article = await articleRepository.GetPublishedBySlugAsync(slug, cancellationToken);
        if (article is null) return NotFound();
        ViewData["BodyHtml"] = markdownRenderer.ToSafeHtml(article.Body);

        var relatedIds = article.RelatedArticleIds
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Where(id => !string.Equals(id, article.Id, StringComparison.OrdinalIgnoreCase)
                      && !string.Equals(id, article.Slug, StringComparison.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(3)
            .ToList();

        ViewData["RelatedArticles"] = relatedIds.Count == 0
            ? Array.Empty<EuFuiEncontrado.Mvc.Models.Article>()
            : await articleRepository.GetPublishedByIdsAsync(relatedIds, cancellationToken);

        ViewData["AnalyticsEventType"] = "article_view";
        ViewData["AnalyticsContentId"] = article.Slug;
        ViewData["AnalyticsContentTitle"] = article.Title;
        return View(article);
    }
}
