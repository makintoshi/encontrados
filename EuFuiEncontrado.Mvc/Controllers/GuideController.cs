using EuFuiEncontrado.Mvc.Repositories;
using EuFuiEncontrado.Mvc.ViewModels.Guide;
using Microsoft.AspNetCore.Mvc;

namespace EuFuiEncontrado.Mvc.Controllers;

public class GuideController(
    IQuestionRepository questionRepository,
    IArticleRepository articleRepository,
    ILogger<GuideController> logger) : Controller
{
    // O guia não grava respostas, não exige cadastro e não cria perfil do visitante.
    [HttpGet("/por-onde-comecar")]
    public IActionResult Index()
    {
        ViewData["AnalyticsEventType"] = "guide_view";
        return View(new GuideViewModel());
    }

    [HttpPost("/por-onde-comecar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Recommend(GuideViewModel model, CancellationToken cancellationToken)
    {
        ViewData["AnalyticsEventType"] = "guide_view";
        var option = GuideOptions.All.FirstOrDefault(x => x.Key == model.SelectedOption);
        if (option is null)
        {
            ModelState.AddModelError(nameof(model.SelectedOption), "Escolha uma opção para continuar.");
            return View("Index", model);
        }

        try
        {
            if (!string.IsNullOrWhiteSpace(option.QuestionSlug))
            {
                var question = await questionRepository.GetPublishedBySlugAsync(
                    option.QuestionSlug, cancellationToken);

                if (question is not null)
                {
                    model.ResultTitle = question.Text;
                    model.ResultMessage = question.ShortDescription;
                    model.ResultQuestionSlug = question.Slug;
                    model.RecommendedArticles = await articleRepository.GetPublishedByIdsAsync(
                        question.RecommendedArticleIds, cancellationToken);
                }
                else
                {
                    model.ResultTitle = option.Title;
                    model.ResultMessage = "Esta sugestão ainda está sendo preparada. Enquanto isso, você pode explorar os artigos disponíveis abaixo.";
                    model.RecommendedArticles = [];
                }
            }
            else if (option.ArticleIds is { Count: > 0 })
            {
                model.ResultTitle = option.Title;
                model.ResultMessage = option.Description;
                model.RecommendedArticles = await articleRepository.GetPublishedByIdsAsync(
                    option.ArticleIds, cancellationToken);

                if (model.RecommendedArticles.Count == 0)
                {
                    model.ResultMessage = "O conteúdo específico desta opção ainda não está publicado. Enquanto isso, você pode explorar a coleção Conhecendo Jesus e continuar descobrindo a mensagem do Evangelho.";
                }
            }

            model.HasResult = true;
            model.ExploreQuestionsUrl = Url.Action("Index", "Home") + "#perguntas";
            return View("Index", model);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Falha ao gerar recomendações do guia para a opção {Option}.", model.SelectedOption);
            model.ResultTitle = "Não foi possível carregar as sugestões agora.";
            model.ResultMessage = "Tente novamente mais tarde ou explore os conteúdos disponíveis na página inicial.";
            model.ExploreQuestionsUrl = Url.Action("Index", "Home") + "#perguntas";
            model.HasResult = true;
            return View("Index", model);
        }
    }
}
