namespace EuFuiEncontrado.Mvc.ViewModels.Guide;

public sealed record GuideOption(
    string Key,
    string Title,
    string Description,
    string? QuestionSlug,
    string Icon,
    IReadOnlyList<string>? ArticleIds = null);

public static class GuideOptions
{
    // Cada opção aponta para uma pergunta já cadastrada ou, quando apropriado,
    // diretamente para um artigo publicado. Os slugs de artigos são também seus IDs
    // no Firestore neste projeto.
    public static IReadOnlyList<GuideOption> All { get; } =
    [
        new(
            "jesus",
            "Quero conhecer Jesus",
            "Quero entender quem Ele é e por que sua história importa.",
            "quem-e-jesus-de-verdade",
            "✦"),

        new(
            "deus",
            "Tenho dúvidas sobre Deus",
            "Quero conhecer Deus e entender melhor a fé.",
            "deus-se-importa-comigo",
            "◇"),

        new(
            "dificil",
            "Estou passando por um momento difícil",
            "Quero encontrar conteúdos sobre sofrimento, esperança e cuidado.",
            "por-que-existe-o-sofrimento",
            "♡"),

        new(
            "evangelho",
            "Quero entender o Evangelho",
            "Quero saber qual é a boa notícia anunciada por Jesus.",
            null,
            "☼",
            ["o-que-e-o-evangelho"]),

        new(
            "seguir",
            "Quero aprender a seguir Jesus",
            "Quero descobrir como é caminhar com Jesus no dia a dia.",
            "como-posso-me-aproximar-de-jesus",
            "→")
    ];
}
