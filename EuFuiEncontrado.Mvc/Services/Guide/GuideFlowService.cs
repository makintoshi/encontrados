namespace EuFuiEncontrado.Mvc.Services.Guide;

public sealed record GuideFlowState(
    string JourneyId,
    string? SecondChoiceId = null,
    string? ThirdChoiceId = null);

public sealed record GuideFlowStep(
    string Step,
    int Progress,
    int TotalSteps,
    string? JourneyTitle,
    GuideQuestionDefinition? Question,
    GuideJourneyDefinition? Result,
    bool IsComplete);

public interface IGuideFlowService
{
    GuideFlowStep GetEntryStep();
    GuideFlowStep GetSecondStep(string journeyId);
    GuideFlowStep GetThirdStep(string journeyId, string secondChoiceId);
    GuideFlowStep GetResult(string journeyId, string secondChoiceId, string thirdChoiceId);
    bool IsValidSecondChoice(string journeyId, string secondChoiceId);
    bool IsValidThirdChoice(string journeyId, string secondChoiceId, string thirdChoiceId);
}

/// <summary>Resolve e valida o fluxo sem persistir respostas do visitante.</summary>
public sealed class GuideFlowService : IGuideFlowService
{
    public GuideFlowStep GetEntryStep() => new(
        "entry", 1, 3, null,
        new GuideQuestionDefinition("motivo-chegada", "O que fez você chegar até aqui?", GuideFlowCatalog.EntryChoices),
        null, false);

    public GuideFlowStep GetSecondStep(string journeyId)
    {
        var journey = GuideFlowCatalog.FindJourney(journeyId);
        return journey is null
            ? GetEntryStep()
            : new GuideFlowStep("second", 2, 3, journey.Title, journey.SecondQuestion, null, false);
    }

    public GuideFlowStep GetThirdStep(string journeyId, string secondChoiceId)
    {
        var journey = GuideFlowCatalog.FindJourney(journeyId);
        if (journey is null || !journey.ThirdQuestions.TryGetValue(secondChoiceId, out var question))
            return GetSecondStep(journeyId);

        return new GuideFlowStep("third", 3, 3, journey.Title, question, null, false);
    }

    public GuideFlowStep GetResult(string journeyId, string secondChoiceId, string thirdChoiceId)
    {
        var journey = GuideFlowCatalog.FindJourney(journeyId);
        if (journey is null || !IsValidThirdChoice(journeyId, secondChoiceId, thirdChoiceId))
            return GetEntryStep();

        return new GuideFlowStep("result", 3, 3, journey.Title, null, journey, true);
    }

    public bool IsValidSecondChoice(string journeyId, string secondChoiceId)
    {
        var journey = GuideFlowCatalog.FindJourney(journeyId);
        return journey?.SecondQuestion.Choices.Any(x => x.Id == secondChoiceId) == true;
    }

    public bool IsValidThirdChoice(string journeyId, string secondChoiceId, string thirdChoiceId)
    {
        var journey = GuideFlowCatalog.FindJourney(journeyId);
        if (journey is null || !journey.ThirdQuestions.TryGetValue(secondChoiceId, out var question))
            return false;

        return question.Choices.Any(x => x.Id == thirdChoiceId);
    }
}
