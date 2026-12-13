using EuFuiEncontrado.Mvc.Models;
using EuFuiEncontrado.Mvc.Repositories;
using EuFuiEncontrado.Mvc.ViewModels.Admin;
using EuFuiEncontrado.Mvc.Content;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace EuFuiEncontrado.Mvc.Controllers;

[Authorize(Roles = "Administrator")]
[Route("admin/artigos")]
public class AdminArticlesController(IArticleRepository repository, ILogger<AdminArticlesController> logger, MarkdownContentRenderer markdownRenderer) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var articles = await repository.GetAllForAdminAsync(cancellationToken);
        return View(articles);
    }

    [HttpGet("exportar")]
    public async Task<IActionResult> Export(CancellationToken cancellationToken)
    {
        var articles = await repository.GetAllForAdminAsync(cancellationToken);
        var export = articles.Select(article => new
        {
            id = article.Id,
            slug = article.Slug,
            title = article.Title,
            summary = article.Summary,
            intro = article.Intro,
            body = article.Body,
            collectionId = article.CollectionId,
            collectionOrder = article.CollectionOrder,
            categoryIds = article.CategoryIds,
            relatedArticleIds = article.RelatedArticleIds,
            referenceTexts = article.ReferenceTexts,
            tags = article.Tags,
            coverImage = article.CoverImage,
            status = article.Status,
            createdAtUtc = article.CreatedAtUtc,
            updatedAtUtc = article.UpdatedAtUtc,
            publishedAtUtc = article.PublishedAtUtc,
            seoTitle = article.SeoTitle,
            seoDescription = article.SeoDescription
        }).ToList();

        var json = JsonSerializer.SerializeToUtf8Bytes(export, new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            WriteIndented = true
        });
        var fileName = $"artigos-eu-fui-encontrado-{DateTime.UtcNow:yyyyMMdd-HHmmss}.json";
        return File(json, "application/json; charset=utf-8", fileName);
    }

    [HttpGet("novo")]
    public IActionResult Create() => View("Edit", new ArticleEditViewModel());

    [HttpPost("novo")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ArticleEditViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View("Edit", model);

        var article = Map(model);
        article.Status = ContentStatus.Draft;
        try
        {
            var id = await repository.SaveAsync(article, cancellationToken);
            return RedirectToAction(nameof(Edit), new { id });
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Falha ao criar artigo {Slug}.", model.Slug);
            ModelState.AddModelError(string.Empty, "Não foi possível salvar o artigo. Verifique os logs do servidor.");
            return View("Edit", model);
        }
    }

    [HttpGet("{id}/editar")]
    public async Task<IActionResult> Edit(string id, CancellationToken cancellationToken)
    {
        var article = await repository.GetByIdAsync(id, cancellationToken);
        return article is null ? NotFound() : View(Map(article));
    }

    [HttpPost("{id}/editar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, ArticleEditViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);
        var existing = await repository.GetByIdAsync(id, cancellationToken);
        if (existing is null) return NotFound();

        var article = Map(model);
        article.Id = id;
        article.CreatedAtUtc = existing.CreatedAtUtc;
        article.Status = existing.Status;
        article.PublishedAtUtc = existing.PublishedAtUtc;

        try
        {
            await repository.SaveAsync(article, cancellationToken);
            return RedirectToAction(nameof(Edit), new { id });
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Falha ao atualizar artigo {Id}.", id);
            ModelState.AddModelError(string.Empty, "Não foi possível salvar o artigo. Verifique os logs do servidor.");
            return View(model);
        }
    }

    [HttpGet("{id}/preview")]
    public async Task<IActionResult> Preview(string id, CancellationToken cancellationToken)
    {
        var article = await repository.GetByIdAsync(id, cancellationToken);
        if (article is null) return NotFound();
        ViewData["BodyHtml"] = markdownRenderer.ToSafeHtml(article.Body);
        return View("~/Views/Articles/Details.cshtml", article);
    }

    [HttpPost("{id}/publicar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Publish(string id, CancellationToken cancellationToken)
    {
        var article = await repository.GetByIdAsync(id, cancellationToken);
        if (article is null) return NotFound();
        await repository.UpdateStatusAsync(id, ContentStatus.Published, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("{id}/arquivar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Archive(string id, CancellationToken cancellationToken)
    {
        var article = await repository.GetByIdAsync(id, cancellationToken);
        if (article is null) return NotFound();
        await repository.UpdateStatusAsync(id, ContentStatus.Archived, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    private static Article Map(ArticleEditViewModel model) => new()
    {
        Id = model.Id ?? string.Empty,
        Slug = model.Slug.Trim(),
        Title = model.Title.Trim(),
        Summary = model.Summary.Trim(),
        Intro = model.Intro.Trim(),
        Body = model.Body,
        CollectionId = model.CollectionId.Trim(),
        CollectionOrder = model.CollectionOrder,
        ReferenceTexts = Split(model.ReferenceTextsCsv),
        CategoryIds = Split(model.CategoryIdsCsv),
        RelatedArticleIds = Split(model.RelatedArticleIdsCsv),
        CoverImage = model.CoverImage,
        SeoTitle = model.SeoTitle,
        SeoDescription = model.SeoDescription
    };

    private static List<string> Split(string? value) =>
        (value ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Distinct().ToList();

    private static ArticleEditViewModel Map(Article article) => new()
    {
        Id = article.Id,
        Slug = article.Slug,
        Title = article.Title,
        Summary = article.Summary,
        Intro = article.Intro,
        Body = article.Body,
        CollectionId = article.CollectionId,
        CollectionOrder = article.CollectionOrder,
        ReferenceTextsCsv = string.Join(", ", article.ReferenceTexts),
        CategoryIdsCsv = string.Join(", ", article.CategoryIds),
        RelatedArticleIdsCsv = string.Join(", ", article.RelatedArticleIds),
        CoverImage = article.CoverImage,
        SeoTitle = article.SeoTitle,
        SeoDescription = article.SeoDescription
    };
}
