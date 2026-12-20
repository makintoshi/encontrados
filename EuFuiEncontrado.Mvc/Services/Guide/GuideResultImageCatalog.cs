namespace EuFuiEncontrado.Mvc.Services.Guide;

public static class GuideResultImageCatalog
{
    public static string GetPath(string? journeyId, string? secondChoiceId, string? thirdChoiceId)
    {
        var image = secondChoiceId switch
        {
            "morte-ressurreicao" => thirdChoiceId == "ressuscitou" ? "ressurreicao" : "cruz",
            "biblia" or "biblia-verdadeira" => "biblia",
            "oracao" or "ouvir-deus" or "relacionamento-deus" => "oracao",
            "sofrimento" or "ansiedade-medo" or "situacao-dificil" or "solidao" or "sem-esperanca" or "nao-estou-bem"
                or "paz-coracao" or "esperanca-mudanca" => "esperanca",
            "amor-nao-sozinho" => thirdChoiceId == "pessoas-acolhem" ? "comunhao" : "esperanca",
            _ => journeyId switch
            {
                "momento-dificil" => "esperanca",
                "crescer-com-jesus" when thirdChoiceId is "comecar-orar" or "oracao-constante" or "sem-palavras" => "oracao",
                "crescer-com-jesus" when secondChoiceId == "fortalecer-fe" => "esperanca",
                "duvidas-deus-biblia" when secondChoiceId == "biblia-verdadeira" => "biblia",
                "preciso-de-algo" when secondChoiceId == "sentido-vida" => "jesus-convite",
                "preciso-de-algo" when secondChoiceId == "comecar" => "jesus-convite",
                "preciso-de-algo" when secondChoiceId == "conhecer-jesus" => "jesus-convite",
                "preciso-de-algo" when secondChoiceId == "amor-nao-sozinho" => "comunhao",
                "conhecer-jesus" => "jesus-convite",
                _ => "esperanca"
            }
        };

        return $"/images/guide/{image}.webp";
    }
}
