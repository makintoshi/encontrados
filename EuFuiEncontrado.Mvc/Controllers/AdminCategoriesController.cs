using EuFuiEncontrado.Mvc.Models;
using EuFuiEncontrado.Mvc.Repositories;
using EuFuiEncontrado.Mvc.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
