using EuFuiEncontrado.Mvc.Services.Guide;
using EuFuiEncontrado.Mvc.ViewModels.Guide;
using Microsoft.AspNetCore.Mvc;

namespace EuFuiEncontrado.Mvc.Controllers;

public class GuideController(
    IGuideFlowService guideFlowService,
    IGuideRecommendationService recommendationService,
    IConfiguration configuration,
    ILogger<GuideController> logger) : Controller
{
    private const string WhatsAppPhoneFallback = "5511997081315";
    private const string WhatsAppMessage = "Olá! Conheci o site Eu Fui Encontrado e gostaria de conversar com a equipe de acolhimento.";

    [HttpGet("/por-onde-comecar")]
    public IActionResult Index(
        string? step,
        string? journeyId,
        string? secondChoiceId,
        string? thirdChoiceId)
    {
        ViewData["AnalyticsEventType"] = "guide_view";

        var flow = step switch
        {
            "second" when !string.IsNullOrWhiteSpace(journeyId) => guideFlowService.GetSecondStep(journeyId),
            "third" when !string.IsNullOrWhiteSpace(journeyId) && !string.IsNullOrWhiteSpace(secondChoiceId)
                => guideFlowService.GetThirdStep(journeyId, secondChoiceId),
            _ => guideFlowService.GetEntryStep()
        };

        var model = new GuideViewModel
        {
            Flow = flow,
            JourneyId = flow.Step == "entry" ? null : journeyId,
            SecondChoiceId = secondChoiceId
        };

        return View(model);
    }

    [HttpPost("/por-onde-comecar/responder")]
    [ValidateAntiForgeryToken]
    public IActionResult Answer(GuideViewModel model)
    {
        ViewData["AnalyticsEventType"] = "guide_view";
        if (string.IsNullOrWhiteSpace(model.SelectedChoiceId))
            return ReturnToStep(model, "Escolha uma opção para continuar.");

        switch (model.CurrentStep)
        {
            case "entry":
                var journey = GuideFlowCatalog.Journeys.FirstOrDefault(x => x.Id == model.SelectedChoiceId);
                if (journey is null)
                    return ReturnToStep(model, "Não foi possível identificar essa opção. Escolha novamente.");
                return RedirectToAction(nameof(Index), new { step = "second", journeyId = journey.Id });

            case "second":
                if (string.IsNullOrWhiteSpace(model.JourneyId) ||
                    !guideFlowService.IsValidSecondChoice(model.JourneyId, model.SelectedChoiceId))
                    return ReturnToStep(model, "Essa opção não pertence a esta jornada. Escolha novamente.");
                return RedirectToAction(nameof(Index), new
                {
                    step = "third",
                    journeyId = model.JourneyId,
                    secondChoiceId = model.SelectedChoiceId
                });

            case "third":
                if (string.IsNullOrWhiteSpace(model.JourneyId) ||
                    string.IsNullOrWhiteSpace(model.SecondChoiceId) ||
                    !guideFlowService.IsValidThirdChoice(model.JourneyId, model.SecondChoiceId, model.SelectedChoiceId))
                    return ReturnToStep(model, "Essa resposta não é válida para a pergunta selecionada.");
                return RedirectToAction(nameof(Result), new
                {
                    journeyId = model.JourneyId,
                    secondChoiceId = model.SecondChoiceId,
                    thirdChoiceId = model.SelectedChoiceId
                });

            default:
                return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet("/por-onde-comecar/resultado")]
    public async Task<IActionResult> Result(
        string journeyId,
        string secondChoiceId,
        string thirdChoiceId,
        CancellationToken cancellationToken)
    {
        ViewData["AnalyticsEventType"] = "guide_view";
        var flow = guideFlowService.GetResult(journeyId, secondChoiceId, thirdChoiceId);
        if (!flow.IsComplete || flow.Result is null)
            return RedirectToAction(nameof(Index));

        try
        {
            var content = await recommendationService.GetAsync(journeyId, secondChoiceId, thirdChoiceId, cancellationToken);
            var phone = configuration["Guide:WhatsAppPhone"] ?? WhatsAppPhoneFallback;
            var message = Uri.EscapeDataString(WhatsAppMessage);

            return View("Index", new GuideViewModel
            {
                Flow = flow,
                JourneyId = journeyId,
                SecondChoiceId = secondChoiceId,
                ThirdChoiceId = thirdChoiceId,
                PersonalizedResult = GuidePersonalizedResultCatalog.TryGet(journeyId, secondChoiceId, thirdChoiceId, out var personalized) ? personalized : null,
                PrimaryArticle = content.PrimaryArticle,
                ComplementaryArticles = content.ComplementaryArticles,
                WhatsAppUrl = $"https://wa.me/{phone}?text={message}"
            });
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Falha ao carregar artigos recomendados para a jornada {JourneyId} e resposta {ThirdChoiceId}.", journeyId, thirdChoiceId);
            var phone = configuration["Guide:WhatsAppPhone"] ?? WhatsAppPhoneFallback;
            return View("Index", new GuideViewModel
            {
                Flow = flow,
                JourneyId = journeyId,
                SecondChoiceId = secondChoiceId,
                ThirdChoiceId = thirdChoiceId,
                PersonalizedResult = GuidePersonalizedResultCatalog.TryGet(journeyId, secondChoiceId, thirdChoiceId, out var personalized) ? personalized : null,
                WhatsAppUrl = $"https://wa.me/{phone}?text={Uri.EscapeDataString(WhatsAppMessage)}"
            });
        }
    }

    private IActionResult ReturnToStep(GuideViewModel model, string message)
    {
        model.ValidationMessage = message;
        model.Flow = model.CurrentStep switch
        {
            "second" when !string.IsNullOrWhiteSpace(model.JourneyId) => guideFlowService.GetSecondStep(model.JourneyId),
            "third" when !string.IsNullOrWhiteSpace(model.JourneyId) && !string.IsNullOrWhiteSpace(model.SecondChoiceId)
                => guideFlowService.GetThirdStep(model.JourneyId, model.SecondChoiceId),
            _ => guideFlowService.GetEntryStep()
        };
        return View("Index", model);
    }
}
