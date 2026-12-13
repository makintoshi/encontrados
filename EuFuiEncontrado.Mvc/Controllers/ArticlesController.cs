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
        ViewData["AnalyticsEventType"] = "article_view";
        ViewData["AnalyticsContentId"] = article.Slug;
        ViewData["AnalyticsContentTitle"] = article.Title;
        return View(article);
    }
}
