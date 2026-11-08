using EuFuiEncontrado.Mvc.Repositories;
using EuFuiEncontrado.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EuFuiEncontrado.Mvc.Controllers;

public class QuestionsController(
    IQuestionRepository questionRepository,
    IArticleRepository articleRepository,
    ILogger<QuestionsController> logger) : Controller
{
    [HttpGet("/perguntas/{slug}")]
    public async Task<IActionResult> Details(string slug, CancellationToken cancellationToken)
    {
        try
        {
            var question = await questionRepository.GetPublishedBySlugAsync(slug, cancellationToken);
            if (question is null) return NotFound();

            var articles = await articleRepository.GetPublishedByIdsAsync(
                question.RecommendedArticleIds, cancellationToken);

            ViewData["AnalyticsEventType"] = "question_view";
            ViewData["AnalyticsContentId"] = question.Slug;
            ViewData["AnalyticsContentTitle"] = question.Text;

            return View(new QuestionDetailsViewModel
            {
                Question = question,
                RecommendedArticles = articles
            });
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Falha ao carregar a pergunta {Slug}.", slug);
            return StatusCode(503);
        }
    }
}
