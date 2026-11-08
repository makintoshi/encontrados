using EuFuiEncontrado.Mvc.Repositories;
using EuFuiEncontrado.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EuFuiEncontrado.Mvc.Controllers;

public class HomeController(
    IArticleRepository articleRepository,
    IQuestionRepository questionRepository,
    ILogger<HomeController> logger) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        try
        {
            var articlesTask = articleRepository.GetPublishedCollectionAsync(
                "conhecendo-jesus", cancellationToken);
            var questionsTask = questionRepository.GetPublishedFeaturedAsync(cancellationToken);

            await Task.WhenAll(articlesTask, questionsTask);

            var model = new HomeIndexViewModel
            {
                KnowingJesusArticles = await articlesTask,
                FeaturedQuestions = await questionsTask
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
