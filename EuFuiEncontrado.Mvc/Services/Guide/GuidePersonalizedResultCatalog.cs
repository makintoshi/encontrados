using System.Text.Json;

namespace EuFuiEncontrado.Mvc.Services.Guide;

public sealed record GuidePersonalizedResult(
    string JourneyId,
    string SecondChoiceId,
    string ThirdChoiceId,
    string Question,
    string Title,
    string Message,
    string BibleReference,
    string NextStep);

public static class GuidePersonalizedResultCatalog
{
    private static readonly Lazy<IReadOnlyDictionary<string, GuidePersonalizedResult>> Results = new(Load);

    public static bool TryGet(string journeyId, string secondChoiceId, string thirdChoiceId,
        out GuidePersonalizedResult result) =>
        Results.Value.TryGetValue(Key(journeyId, secondChoiceId, thirdChoiceId), out result!);

    private static IReadOnlyDictionary<string, GuidePersonalizedResult> Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "docs", "guide-results.json");
        var json = File.ReadAllText(path);
        var items = JsonSerializer.Deserialize<List<GuidePersonalizedResult>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? [];
        return items.ToDictionary(x => Key(x.JourneyId, x.SecondChoiceId, x.ThirdChoiceId),
            StringComparer.Ordinal);
    }

    private static string Key(string journeyId, string secondChoiceId, string thirdChoiceId) =>
        $"{journeyId}|{secondChoiceId}|{thirdChoiceId}";
}
