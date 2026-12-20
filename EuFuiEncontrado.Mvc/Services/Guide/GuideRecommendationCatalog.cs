namespace EuFuiEncontrado.Mvc.Services.Guide;

public sealed record GuideArticleRecommendation(string PrimaryArticleId, IReadOnlyList<string> ComplementaryArticleIds);

/// <summary>Mapeamento editorial aprovado: jornada + resposta da terceira pergunta -> artigos.</summary>
public static class GuideRecommendationCatalog
{
    private static readonly IReadOnlyDictionary<string, GuideArticleRecommendation> Recommendations =
        new Dictionary<string, GuideArticleRecommendation>(StringComparer.Ordinal)
        {
            // Jornada 1 — Quero conhecer Jesus
            [Key("conhecer-jesus", "filho-de-deus")] = R("quem-e-jesus-de-verdade", "jesus-era-apenas-um-homem", "o-que-e-o-evangelho"),
            [Key("conhecer-jesus", "apenas-homem")] = R("jesus-era-apenas-um-homem", "quem-e-jesus-de-verdade", "como-foi-a-vida-de-jesus"),
            [Key("conhecer-jesus", "vidas-transformadas")] = R("quem-e-jesus-de-verdade", "por-que-jesus-realizava-milagres", "o-que-significa-seguir-jesus"),
            [Key("conhecer-jesus", "vida-terra")] = R("como-foi-a-vida-de-jesus", "o-que-jesus-ensinava", "por-que-jesus-veio-ao-mundo"),
            [Key("conhecer-jesus", "ensinamentos")] = R("o-que-jesus-ensinava", "o-que-significa-seguir-jesus", "quem-e-jesus-de-verdade"),
            [Key("conhecer-jesus", "milagres")] = R("por-que-jesus-realizava-milagres", "como-foi-a-vida-de-jesus", "quem-e-jesus-de-verdade"),
            [Key("conhecer-jesus", "por-que-morreu")] = R("por-que-jesus-morreu", "o-que-significa-que-jesus-morreu-pelos-nossos-pecados", "o-que-e-o-evangelho"),
            [Key("conhecer-jesus", "morreu-pecados")] = R("o-que-significa-que-jesus-morreu-pelos-nossos-pecados", "por-que-jesus-morreu", "o-que-e-o-evangelho"),
            [Key("conhecer-jesus", "ressuscitou")] = R("jesus-realmente-ressuscitou", "por-que-jesus-morreu", "quem-e-jesus-de-verdade"),
            [Key("conhecer-jesus", "paz")] = R("como-encontrar-paz-em-meio-a-ansiedade-e-ao-medo", "deus-realmente-se-importa-comigo", "como-conversar-com-deus"),
            [Key("conhecer-jesus", "perdao")] = R("o-que-significa-aceitar-jesus", "o-que-e-o-evangelho", "o-que-significa-que-jesus-morreu-pelos-nossos-pecados"),
            [Key("conhecer-jesus", "direcao")] = R("o-que-significa-seguir-jesus", "quem-e-jesus-de-verdade", "como-posso-conhecer-a-vontade-de-deus"),
            [Key("conhecer-jesus", "descobrir-jesus")] = R("quem-e-jesus-de-verdade", "como-foi-a-vida-de-jesus", "o-que-e-o-evangelho"),
            [Key("conhecer-jesus", "por-que-veio")] = R("por-que-jesus-veio-ao-mundo", "quem-e-jesus-de-verdade", "o-que-e-o-evangelho"),
            [Key("conhecer-jesus", "seguir-jesus")] = R("o-que-significa-seguir-jesus", "por-que-precisamos-fazer-parte-de-uma-igreja", "por-que-devo-me-batizar"),

            // Jornada 2 — Dúvidas sobre Deus e a Bíblia
            [Key("duvidas-deus-biblia", "como-deus-e")] = R("quem-e-deus", "como-e-o-carater-de-deus", "quem-e-jesus-de-verdade"),
            [Key("duvidas-deus-biblia", "deus-bom-amoroso")] = R("como-e-o-carater-de-deus", "quem-e-deus", "deus-realmente-se-importa-comigo"),
            [Key("duvidas-deus-biblia", "deus-relacionamento")] = R("quem-e-deus", "por-que-jesus-veio-ao-mundo", "como-conversar-com-deus"),
            [Key("duvidas-deus-biblia", "conhece-historia")] = R("deus-realmente-se-importa-comigo", "quem-e-deus", "como-conversar-com-deus"),
            [Key("duvidas-deus-biblia", "ama-erros")] = R("o-que-significa-aceitar-jesus", "deus-realmente-se-importa-comigo", "o-que-e-o-evangelho"),
            [Key("duvidas-deus-biblia", "perceber-cuidado")] = R("deus-realmente-se-importa-comigo", "como-encontrar-paz-em-meio-a-ansiedade-e-ao-medo", "como-conversar-com-deus"),
            [Key("duvidas-deus-biblia", "pessoas-boas-sofrem")] = R("por-que-deus-permite-momentos-dificeis", "onde-encontrar-esperanca-quando-tudo-parece-perdido", "deus-realmente-se-importa-comigo"),
            [Key("duvidas-deus-biblia", "injusticas")] = R("por-que-deus-permite-momentos-dificeis", "como-e-o-carater-de-deus", "onde-encontrar-esperanca-quando-tudo-parece-perdido"),
            [Key("duvidas-deus-biblia", "esperanca-sofrimento")] = R("onde-encontrar-esperanca-quando-tudo-parece-perdido", "por-que-deus-permite-momentos-dificeis", "como-encontrar-paz-em-meio-a-ansiedade-e-ao-medo"),
            [Key("duvidas-deus-biblia", "como-chegou")] = R("como-a-biblia-foi-escrita-e-chegou-ate-nos", "podemos-confiar-na-biblia", "como-comecar-a-ler-a-biblia"),
            [Key("duvidas-deus-biblia", "confiar-biblia")] = R("podemos-confiar-na-biblia", "como-a-biblia-foi-escrita-e-chegou-ate-nos", "como-interpretar-a-biblia-corretamente"),
            [Key("duvidas-deus-biblia", "mensagem-central")] = R("o-que-e-o-evangelho", "como-comecar-a-ler-a-biblia", "como-interpretar-a-biblia-corretamente"),
            [Key("duvidas-deus-biblia", "comecar-relacionamento")] = R("quem-e-deus", "como-conversar-com-deus", "o-que-significa-aceitar-jesus"),
            [Key("duvidas-deus-biblia", "conversar-deus")] = R("como-conversar-com-deus", "como-desenvolver-uma-vida-de-oracao", "quem-e-deus"),
            [Key("duvidas-deus-biblia", "vontade-deus")] = R("como-posso-conhecer-a-vontade-de-deus", "como-ouvir-a-voz-de-deus", "o-que-significa-seguir-jesus"),

            // Jornada 3 — Momento difícil
            [Key("momento-dificil", "tranquilidade")] = R("como-encontrar-paz-em-meio-a-ansiedade-e-ao-medo", "deus-realmente-se-importa-comigo", "como-conversar-com-deus"),
            [Key("momento-dificil", "forcas-medo")] = R("como-encontrar-paz-em-meio-a-ansiedade-e-ao-medo", "onde-encontrar-esperanca-quando-tudo-parece-perdido", "deus-realmente-se-importa-comigo"),
            [Key("momento-dificil", "confiar-incerteza")] = R("como-encontrar-paz-em-meio-a-ansiedade-e-ao-medo", "como-conversar-com-deus", "como-e-o-carater-de-deus"),
            [Key("momento-dificil", "entender-sofrimento")] = R("por-que-deus-permite-momentos-dificeis", "como-e-o-carater-de-deus", "onde-encontrar-esperanca-quando-tudo-parece-perdido"),
            [Key("momento-dificil", "forcas-continuar")] = R("onde-encontrar-esperanca-quando-tudo-parece-perdido", "como-encontrar-paz-em-meio-a-ansiedade-e-ao-medo", "deus-realmente-se-importa-comigo"),
            [Key("momento-dificil", "esperanca-situacao")] = R("onde-encontrar-esperanca-quando-tudo-parece-perdido", "por-que-deus-permite-momentos-dificeis", "jesus-realmente-ressuscitou"),
            [Key("momento-dificil", "amado-importante")] = R("deus-realmente-se-importa-comigo", "quem-e-deus", "como-lidar-com-a-solidao"),
            [Key("momento-dificil", "deus-comigo")] = R("deus-realmente-se-importa-comigo", "como-conversar-com-deus", "como-encontrar-paz-em-meio-a-ansiedade-e-ao-medo"),
            [Key("momento-dificil", "pertencer-acolhido")] = R("por-que-precisamos-fazer-parte-de-uma-igreja", "como-lidar-com-a-solidao", "deus-realmente-se-importa-comigo"),
            [Key("momento-dificil", "dias-melhores")] = R("onde-encontrar-esperanca-quando-tudo-parece-perdido", "jesus-realmente-ressuscitou", "o-que-e-o-evangelho"),
            [Key("momento-dificil", "historia-nao-acabou")] = R("onde-encontrar-esperanca-quando-tudo-parece-perdido", "jesus-realmente-ressuscitou", "o-que-significa-aceitar-jesus"),
            [Key("momento-dificil", "esperanca-jesus")] = R("o-que-e-o-evangelho", "jesus-realmente-ressuscitou", "quem-e-jesus-de-verdade"),
            [Key("momento-dificil", "encontrar-paz")] = R("como-encontrar-paz-em-meio-a-ansiedade-e-ao-medo", "como-conversar-com-deus", "deus-realmente-se-importa-comigo"),
            [Key("momento-dificil", "acolhimento")] = R("como-lidar-com-a-solidao", "por-que-precisamos-fazer-parte-de-uma-igreja", "deus-realmente-se-importa-comigo"),
            [Key("momento-dificil", "conhecer-esperanca")] = R("onde-encontrar-esperanca-quando-tudo-parece-perdido", "o-que-e-o-evangelho", "jesus-realmente-ressuscitou"),
            [Key("momento-dificil", "comecar-algum-lugar")] = R("quem-e-jesus-de-verdade", "deus-realmente-se-importa-comigo", "o-que-e-o-evangelho"),

            // Jornada 4 — Crescer com Jesus
            [Key("crescer-com-jesus", "comecar-orar")] = R("como-conversar-com-deus", "como-desenvolver-uma-vida-de-oracao", "quem-e-deus"),
            [Key("crescer-com-jesus", "oracao-constante")] = R("como-desenvolver-uma-vida-de-oracao", "como-conversar-com-deus", "como-ouvir-a-voz-de-deus"),
            [Key("crescer-com-jesus", "sem-palavras")] = R("como-conversar-com-deus", "como-desenvolver-uma-vida-de-oracao", "deus-realmente-se-importa-comigo"),
            [Key("crescer-com-jesus", "onde-comecar-biblia")] = R("como-comecar-a-ler-a-biblia", "como-interpretar-a-biblia-corretamente", "o-que-e-o-evangelho"),
            [Key("crescer-com-jesus", "compreender-biblia")] = R("como-interpretar-a-biblia-corretamente", "como-comecar-a-ler-a-biblia", "o-que-jesus-ensinava"),
            [Key("crescer-com-jesus", "aplicar-palavra")] = R("o-que-significa-seguir-jesus", "como-interpretar-a-biblia-corretamente", "o-que-jesus-ensinava"),
            [Key("crescer-com-jesus", "reconhecer-direcao")] = R("como-ouvir-a-voz-de-deus", "como-posso-conhecer-a-vontade-de-deus", "como-conversar-com-deus"),
            [Key("crescer-com-jesus", "deus-ou-pensamentos")] = R("como-ouvir-a-voz-de-deus", "como-posso-conhecer-a-vontade-de-deus", "como-interpretar-a-biblia-corretamente"),
            [Key("crescer-com-jesus", "vontade-deus")] = R("como-posso-conhecer-a-vontade-de-deus", "como-ouvir-a-voz-de-deus", "o-que-significa-seguir-jesus"),
            [Key("crescer-com-jesus", "confiar-dificuldades")] = R("como-encontrar-paz-em-meio-a-ansiedade-e-ao-medo", "como-saber-se-estou-crescendo-na-fe", "como-e-o-carater-de-deus"),
            [Key("crescer-com-jesus", "fe-firme")] = R("como-saber-se-estou-crescendo-na-fe", "como-e-o-carater-de-deus", "o-que-significa-seguir-jesus"),
            [Key("crescer-com-jesus", "crescimento-espiritual")] = R("como-saber-se-estou-crescendo-na-fe", "o-que-significa-seguir-jesus", "por-que-precisamos-fazer-parte-de-uma-igreja"),
            [Key("crescer-com-jesus", "seguir-ensinamentos")] = R("o-que-significa-seguir-jesus", "o-que-jesus-ensinava", "como-saber-se-estou-crescendo-na-fe"),
            [Key("crescer-com-jesus", "carater-cristo")] = R("o-que-significa-seguir-jesus", "como-e-o-carater-de-deus", "como-saber-se-estou-crescendo-na-fe"),
            [Key("crescer-com-jesus", "relacionamento-jesus")] = R("quem-e-jesus-de-verdade", "o-que-significa-seguir-jesus", "como-conversar-com-deus"),

            // Jornada 5 — Preciso de algo
            [Key("preciso-de-algo", "por-que-criou")] = R("quem-e-deus", "por-que-jesus-veio-ao-mundo", "o-que-e-o-evangelho"),
            [Key("preciso-de-algo", "deus-deseja")] = R("quem-e-deus", "como-posso-conhecer-a-vontade-de-deus", "quem-e-jesus-de-verdade"),
            [Key("preciso-de-algo", "jesus-sentido")] = R("o-que-significa-seguir-jesus", "quem-e-jesus-de-verdade", "o-que-e-o-evangelho"),
            [Key("preciso-de-algo", "descanso-mente")] = R("como-encontrar-paz-em-meio-a-ansiedade-e-ao-medo", "como-conversar-com-deus", "deus-realmente-se-importa-comigo"),
            [Key("preciso-de-algo", "alguem-compreenda")] = R("deus-realmente-se-importa-comigo", "como-lidar-com-a-solidao", "por-que-precisamos-fazer-parte-de-uma-igreja"),
            [Key("preciso-de-algo", "paz-circunstancias")] = R("como-encontrar-paz-em-meio-a-ansiedade-e-ao-medo", "como-e-o-carater-de-deus", "onde-encontrar-esperanca-quando-tudo-parece-perdido"),
            [Key("preciso-de-algo", "historia-diferente")] = R("onde-encontrar-esperanca-quando-tudo-parece-perdido", "o-que-e-o-evangelho", "o-que-significa-aceitar-jesus"),
            [Key("preciso-de-algo", "nao-sozinho-dificuldades")] = R("deus-realmente-se-importa-comigo", "como-lidar-com-a-solidao", "como-conversar-com-deus"),
            [Key("preciso-de-algo", "esperanca-em-jesus")] = R("o-que-e-o-evangelho", "jesus-realmente-ressuscitou", "quem-e-jesus-de-verdade"),
            [Key("preciso-de-algo", "deus-me-ama")] = R("deus-realmente-se-importa-comigo", "quem-e-deus", "como-e-o-carater-de-deus"),
            [Key("preciso-de-algo", "deus-conhece")] = R("deus-realmente-se-importa-comigo", "quem-e-deus", "como-conversar-com-deus"),
            [Key("preciso-de-algo", "pessoas-acolhem")] = R("por-que-precisamos-fazer-parte-de-uma-igreja", "como-lidar-com-a-solidao", "o-que-significa-seguir-jesus"),
            [Key("preciso-de-algo", "quem-jesus")] = R("quem-e-jesus-de-verdade", "como-foi-a-vida-de-jesus", "o-que-e-o-evangelho"),
            [Key("preciso-de-algo", "jesus-veio")] = R("por-que-jesus-veio-ao-mundo", "quem-e-jesus-de-verdade", "o-que-e-o-evangelho"),
            [Key("preciso-de-algo", "significado-seguir")] = R("o-que-significa-seguir-jesus", "por-que-precisamos-fazer-parte-de-uma-igreja", "como-saber-se-estou-crescendo-na-fe"),
            [Key("preciso-de-algo", "quem-deus")] = R("quem-e-deus", "quem-e-jesus-de-verdade", "o-que-e-o-evangelho"),
            [Key("preciso-de-algo", "evangelho")] = R("o-que-e-o-evangelho", "quem-e-jesus-de-verdade", "o-que-significa-aceitar-jesus"),
            [Key("preciso-de-algo", "aproximar-deus")] = R("como-conversar-com-deus", "quem-e-deus", "o-que-significa-aceitar-jesus")
        };

    public static bool TryGet(string journeyId, string secondChoiceId, string thirdChoiceId, out GuideArticleRecommendation recommendation)
    {
        // "Quem é Jesus?" aparece em dois caminhos distintos da quinta jornada.
        if (journeyId == "preciso-de-algo" && secondChoiceId == "comecar" && thirdChoiceId == "quem-jesus")
        {
            recommendation = R("quem-e-jesus-de-verdade", "por-que-jesus-veio-ao-mundo", "o-que-e-o-evangelho");
            return true;
        }

        return Recommendations.TryGetValue(Key(journeyId, thirdChoiceId), out recommendation!);
    }

    private static string Key(string journeyId, string thirdChoiceId) => $"{journeyId}|{thirdChoiceId}";
    private static GuideArticleRecommendation R(string primary, string related1, string related2) =>
        new(primary, [related1, related2]);
}
