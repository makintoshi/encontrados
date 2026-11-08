using EuFuiEncontrado.Mvc.Models;
using EuFuiEncontrado.Mvc.Repositories;
using EuFuiEncontrado.Mvc.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EuFuiEncontrado.Mvc.Controllers;

[Authorize(Roles = "Administrator")]
[Route("admin/perguntas")]
public class AdminQuestionsController(IQuestionRepository questions, IArticleRepository articles, ILogger<AdminQuestionsController> logger) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken ct) => View(await questions.GetAllForAdminAsync(ct));

    [HttpGet("nova")]
    public async Task<IActionResult> Create(CancellationToken ct) => View("Edit", await BuildModelAsync(new QuestionEditViewModel(), ct));

    [HttpPost("nova")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(QuestionEditViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View("Edit", await BuildModelAsync(model, ct));
        var item = Map(model); item.Status = ContentStatus.Draft;
        try { var id = await questions.SaveAsync(item, ct); return RedirectToAction(nameof(Edit), new { id }); }
        catch (Exception ex) { logger.LogError(ex, "Falha ao criar pergunta {Slug}.", model.Slug); ModelState.AddModelError("", "Não foi possível salvar. Verifique os logs."); return View("Edit", await BuildModelAsync(model, ct)); }
    }

    [HttpGet("{id}/editar")]
    public async Task<IActionResult> Edit(string id, CancellationToken ct)
    {
        var item = await questions.GetByIdAsync(id, ct);
        return item is null ? NotFound() : View(await BuildModelAsync(Map(item), ct));
    }

    [HttpPost("{id}/editar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, QuestionEditViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(await BuildModelAsync(model, ct));
        var old = await questions.GetByIdAsync(id, ct); if (old is null) return NotFound();
        var item = Map(model); item.Id = id; item.Status = old.Status;
        try { await questions.SaveAsync(item, ct); return RedirectToAction(nameof(Edit), new { id }); }
        catch (Exception ex) { logger.LogError(ex, "Falha ao atualizar pergunta {Id}.", id); ModelState.AddModelError("", "Não foi possível salvar. Verifique os logs."); return View(await BuildModelAsync(model, ct)); }
    }

    [HttpPost("{id}/publicar"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Publish(string id, CancellationToken ct) { if (await questions.GetByIdAsync(id, ct) is null) return NotFound(); await questions.UpdateStatusAsync(id, ContentStatus.Published, ct); return RedirectToAction(nameof(Index)); }

    [HttpPost("{id}/arquivar"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Archive(string id, CancellationToken ct) { if (await questions.GetByIdAsync(id, ct) is null) return NotFound(); await questions.UpdateStatusAsync(id, ContentStatus.Archived, ct); return RedirectToAction(nameof(Index)); }

    private async Task<QuestionEditViewModel> BuildModelAsync(QuestionEditViewModel model, CancellationToken ct)
    {
        model.Articles = (await articles.GetAllForAdminAsync(ct)).Where(a => a.Status != ContentStatus.Archived)
            .Select(a => new ArticleChoiceViewModel { Id = a.Id, Title = a.Title, CollectionId = a.CollectionId }).ToList();
        return model;
    }
    private static Question Map(QuestionEditViewModel m) => new() { Id=m.Id ?? "", Text=m.Text.Trim(), Slug=m.Slug.Trim(), ShortDescription=m.ShortDescription, DisplayOrder=m.DisplayOrder, Image=m.Image, IsFeatured=m.IsFeatured, RecommendedArticleIds=m.SelectedArticleIds.Distinct().ToList(), Status=ContentStatus.Draft };
    private static QuestionEditViewModel Map(Question q) => new() { Id=q.Id, Text=q.Text, Slug=q.Slug, ShortDescription=q.ShortDescription, DisplayOrder=q.DisplayOrder, Image=q.Image, IsFeatured=q.IsFeatured, SelectedArticleIds=q.RecommendedArticleIds ?? [] };
}
