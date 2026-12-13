using EuFuiEncontrado.Mvc.Repositories;
using EuFuiEncontrado.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EuFuiEncontrado.Mvc.Controllers;

public class CategoriesController(
    ICategoryRepository categoryRepository,
    ILogger<CategoriesController> logger) : Controller
{
    [HttpGet("/temas")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        try
        {
            var categories = await categoryRepository.GetPublishedAllAsync(cancellationToken);
            return View("Index", categories);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Falha ao carregar a lista de temas publicados.");
            return StatusCode(503);
        }
    }

    [HttpGet("/temas/{slug}")]
    public async Task<IActionResult> Details(string slug, CancellationToken cancellationToken)
    {
        try
        {
            var category = await categoryRepository.GetPublishedBySlugAsync(slug, cancellationToken);
            if (category is null) return NotFound();

            var articles = await categoryRepository.GetPublishedArticlesAsync(category.Id, cancellationToken);
            return View(new CategoryDetailsViewModel { Category = category, Articles = articles });
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Falha ao carregar a categoria {Slug}.", slug);
            return StatusCode(503);
        }
    }
}
