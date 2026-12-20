namespace EuFuiEncontrado.Mvc.Services.Guide;

/// <summary>Seleciona uma imagem editorial compartilhada para resultados com a mesma mensagem central.</summary>
public static class GuideResultVisualCatalog
{
    public static string GetImagePath(GuidePersonalizedResult? result)
    {
        if (result is null)
            return "/images/guide/jesus.webp";

        var text = $"{result.Question} {result.Title} {result.Message} {result.NextStep}".ToLowerInvariant();

        if (ContainsAny(text, "orar", "oração", "conversar com deus", "falar com deus", "vida de oração"))
            return "/images/guide/prayer.webp";

        if (ContainsAny(text, "medo", "preocup", "ansiedade", "paz", "sofrimento", "difícil", "dificuldade", "cansad", "descanso", "forças", "esperança", "recomeç", "acolhimento", "sozinho", "dor"))
            return "/images/guide/hope.webp";

        return "/images/guide/jesus.webp";
    }

    private static bool ContainsAny(string text, params string[] terms) =>
        terms.Any(text.Contains);
}
