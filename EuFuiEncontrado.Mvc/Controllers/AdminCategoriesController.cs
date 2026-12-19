using EuFuiEncontrado.Mvc.Models;
using EuFuiEncontrado.Mvc.Repositories;
using EuFuiEncontrado.Mvc.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace EuFuiEncontrado.Mvc.Controllers;

[Authorize(Roles = "Administrator")]
[Route("admin/temas")]
public class AdminCategoriesController(ICategoryRepository categories, IArticleRepository articles, ILogger<AdminCategoriesController> logger) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken ct) => View(await categories.GetAllForAdminAsync(ct));

    [HttpGet("novo")]
    public async Task<IActionResult> Create(CancellationToken ct) => View("Edit", await BuildModelAsync(new CategoryEditViewModel(), ct));

    [HttpPost("novo")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryEditViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View("Edit", await BuildModelAsync(model, ct));
        var item = Map(model);
        item.Status = ContentStatus.Draft;
        try { var id = await categories.SaveAsync(item, ct); await SyncArticleCategoriesAsync(id, model.SelectedArticleIds, ct); return RedirectToAction(nameof(Edit), new { id }); }
        catch (Exception ex) { logger.LogError(ex, "Falha ao criar tema {Slug}.", model.Slug); ModelState.AddModelError("", "Não foi possível salvar. Verifique os logs."); return View("Edit", await BuildModelAsync(model, ct)); }
    }

    [HttpGet("{id}/editar")]
    public async Task<IActionResult> Edit(string id, CancellationToken ct)
    {
        var item = await categories.GetByIdAsync(id, ct);
        return item is null ? NotFound() : View(await BuildModelAsync(Map(item), ct));
    }

    [HttpPost("{id}/editar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, CategoryEditViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(await BuildModelAsync(model, ct));
        var old = await categories.GetByIdAsync(id, ct);
        if (old is null) return NotFound();
        var item = Map(model); item.Id = id; item.Status = old.Status;
        try { await categories.SaveAsync(item, ct); await SyncArticleCategoriesAsync(id, model.SelectedArticleIds, ct); return RedirectToAction(nameof(Edit), new { id }); }
        catch (Exception ex) { logger.LogError(ex, "Falha ao atualizar tema {Id}.", id); ModelState.AddModelError("", "Não foi possível salvar. Verifique os logs."); return View(await BuildModelAsync(model, ct)); }
    }

    [HttpPost("{id}/publicar"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Publish(string id, CancellationToken ct) { if (await categories.GetByIdAsync(id, ct) is null) return NotFound(); await categories.UpdateStatusAsync(id, ContentStatus.Published, ct); return RedirectToAction(nameof(Index)); }

    [HttpPost("{id}/arquivar"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Archive(string id, CancellationToken ct) { if (await categories.GetByIdAsync(id, ct) is null) return NotFound(); await categories.UpdateStatusAsync(id, ContentStatus.Archived, ct); return RedirectToAction(nameof(Index)); }

    [HttpPost("preencher-relacionamentos")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AutoFillRelationships(CancellationToken ct)
    {
        try
        {
            var allCategories = await categories.GetAllForAdminAsync(ct);
            var allArticles = await articles.GetAllForAdminAsync(ct);
            var publishedArticles = allArticles
                .Where(article => article.Status == ContentStatus.Published)
                .ToList();

            var categoryLinksAdded = 0;
            var relatedLinksAdded = 0;
            var updatedArticleIds = new HashSet<string>(StringComparer.Ordinal);

            // Associa artigos publicados aos temas. A correspondência exata entre
            // Category.Slug e Article.CollectionId tem prioridade; na ausência dela,
            // utiliza palavras relevantes do nome/descrição do tema.
            foreach (var category in allCategories.Where(item => item.Status != ContentStatus.Archived))
            {
                var categoryTerms = GetTerms($"{category.Slug} {category.Name} {category.Description}");
                var matchingArticles = publishedArticles.Where(article =>
                {
                    if (string.Equals(article.CollectionId, category.Slug, StringComparison.OrdinalIgnoreCase))
                        return true;

                    var articleTerms = GetTerms($"{article.Slug} {article.Title} {article.Summary} {string.Join(" ", article.Tags ?? [])}");
                    var overlap = categoryTerms.Intersect(articleTerms).Count();
                    return overlap >= (categoryTerms.Count <= 2 ? 1 : 2);
                }).ToList();

                foreach (var article in matchingArticles)
                {
                    article.CategoryIds ??= [];
                    if (article.CategoryIds.Contains(category.Id, StringComparer.Ordinal))
                        continue;

                    article.CategoryIds.Add(category.Id);
                    categoryLinksAdded++;
                    updatedArticleIds.Add(article.Id);
                }
            }

            // Preenche até três artigos relacionados, sem apagar relações já
            // cadastradas manualmente. Artigos da mesma coleção recebem prioridade.
            foreach (var article in publishedArticles)
            {
                article.RelatedArticleIds ??= [];
                var current = article.RelatedArticleIds
                    .Where(id => !string.IsNullOrWhiteSpace(id) && id != article.Id)
                    .Distinct(StringComparer.Ordinal)
                    .ToList();

                if (current.Count >= 3)
                    continue;

                var currentSet = current.ToHashSet(StringComparer.Ordinal);
                var sourceTerms = GetTerms($"{article.Title} {article.Summary} {string.Join(" ", article.Tags ?? [])}");
                var ranked = publishedArticles
                    .Where(candidate => candidate.Id != article.Id && !currentSet.Contains(candidate.Id))
                    .Select(candidate =>
                    {
                        var score = 0;
                        if (!string.IsNullOrWhiteSpace(article.CollectionId) &&
                            string.Equals(article.CollectionId, candidate.CollectionId, StringComparison.OrdinalIgnoreCase))
                            score += 100;

                        var sharedCategories = (article.CategoryIds ?? []).Intersect(candidate.CategoryIds ?? [], StringComparer.Ordinal).Count();
                        score += sharedCategories * 30;
                        var sharedTags = (article.Tags ?? []).Intersect(candidate.Tags ?? [], StringComparer.OrdinalIgnoreCase).Count();
                        score += sharedTags * 15;
                        var candidateTerms = GetTerms($"{candidate.Title} {candidate.Summary} {string.Join(" ", candidate.Tags ?? [])}");
                        score += sourceTerms.Intersect(candidateTerms).Count() * 5;
                        return new { Candidate = candidate, Score = score };
                    })
                    .Where(item => item.Score > 0)
                    .OrderByDescending(item => item.Score)
                    .ThenBy(item => item.Candidate.Title, StringComparer.OrdinalIgnoreCase)
                    .Take(3 - current.Count)
                    .Select(item => item.Candidate.Id)
                    .ToList();

                if (ranked.Count == 0)
                    continue;

                article.RelatedArticleIds = current.Concat(ranked).Distinct(StringComparer.Ordinal).ToList();
                relatedLinksAdded += ranked.Count;
                updatedArticleIds.Add(article.Id);
            }

            foreach (var article in publishedArticles.Where(item => updatedArticleIds.Contains(item.Id)))
                await articles.SaveAsync(article, ct);

            TempData["RelationshipFillMessage"] =
                $"Preenchimento concluído: {categoryLinksAdded} associação(ões) de artigos a temas e {relatedLinksAdded} relação(ões) entre artigos. Foram atualizados {updatedArticleIds.Count} artigos. Nenhuma relação existente foi removida.";
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Falha ao preencher automaticamente as associações de temas e artigos relacionados.");
            TempData["RelationshipFillError"] = "Não foi possível concluir o preenchimento automático. Verifique os logs do servidor.";
        }

        return RedirectToAction(nameof(Index));
    }

    private static HashSet<string> GetTerms(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return [];
        var normalized = value.Normalize(NormalizationForm.FormD);
        var withoutDiacritics = new string(normalized.Where(character => CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark).ToArray());
        var words = Regex.Matches(withoutDiacritics.ToLowerInvariant(), "[a-z0-9]{3,}")
            .Select(match => match.Value)
            .Where(word => !StopWords.Contains(word));
        return words.ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    private static readonly HashSet<string> StopWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "para", "com", "como", "que", "uma", "uns", "das", "dos", "por", "mais", "sobre", "entre", "quando", "onde", "porque", "voce", "sua", "seu", "suas", "seus", "isso", "essa", "esse", "esta", "este", "aqui", "ate", "pelo", "pela", "pelos", "pelas", "nas", "nos", "numa", "num", "ser", "ter", "sao", "foi", "vida"
    };

    private async Task<CategoryEditViewModel> BuildModelAsync(CategoryEditViewModel model, CancellationToken ct)
    {
        model.Articles = (await articles.GetAllForAdminAsync(ct)).Where(a => a.Status != ContentStatus.Archived)
            .Select(a => new ArticleChoiceViewModel { Id = a.Id, Title = a.Title, CollectionId = a.CollectionId }).ToList();
        return model;
    }
    private async Task SyncArticleCategoriesAsync(string categoryId, List<string> selected, CancellationToken ct)
    {
        foreach (var article in await articles.GetAllForAdminAsync(ct))
        {
            var ids = article.CategoryIds ?? [];
            var has = ids.Contains(categoryId); var should = selected.Contains(article.Id);
            if (has == should) continue;
            if (should) ids.Add(categoryId); else ids.Remove(categoryId);
            article.CategoryIds = ids;
            await articles.SaveAsync(article, ct);
        }
    }
    private static Category Map(CategoryEditViewModel m) => new() { Id=m.Id ?? "", Name=m.Name.Trim(), Slug=m.Slug.Trim(), Description=m.Description.Trim(), DisplayOrder=m.DisplayOrder, CoverImage=m.CoverImage, IsFeatured=m.IsFeatured, Status=ContentStatus.Draft };
    private static CategoryEditViewModel Map(Category c) => new() { Id=c.Id, Name=c.Name, Slug=c.Slug, Description=c.Description, DisplayOrder=c.DisplayOrder, CoverImage=c.CoverImage, IsFeatured=c.IsFeatured };
}
