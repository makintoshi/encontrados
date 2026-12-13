using EuFuiEncontrado.Mvc.Repositories;
using EuFuiEncontrado.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EuFuiEncontrado.Mvc.Controllers;

public class HomeController(
    IArticleRepository articleRepository,
    IQuestionRepository questionRepository,
    ICategoryRepository categoryRepository,
    ILogger<HomeController> logger) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        try
        {
            var articlesTask = articleRepository.GetPublishedCollectionAsync(
                "conhecendo-jesus", cancellationToken);
            var questionsTask = questionRepository.GetPublishedFeaturedAsync(cancellationToken);
            var categoriesTask = categoryRepository.GetPublishedFeaturedAsync(cancellationToken);

            await Task.WhenAll(articlesTask, questionsTask, categoriesTask);

            var model = new HomeIndexViewModel
            {
                KnowingJesusArticles = await articlesTask,
                FeaturedQuestions = await questionsTask,
                FeaturedCategories = await categoriesTask
            };

            return View(model);
        }
        catch (Exception exception)
        {
            // Não expor detalhes de infraestrutura na página pública.
            logger.LogError(exception, "Falha ao carregar conteúdos da página inicial.");
            return View(new HomeIndexViewModel { IsUsingFallbackContent = true });
        }
    }

    public IActionResult Error() => View();
}
