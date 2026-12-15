namespace EuFuiEncontrado.Mvc.Services.Guide;

public sealed record GuideChoice(string Id, string Text, string? Description = null);

public sealed record GuideQuestionDefinition(
    string Id,
    string Prompt,
    IReadOnlyList<GuideChoice> Choices);

public sealed record GuideJourneyDefinition(
    string Id,
    string Title,
    string Description,
    GuideQuestionDefinition SecondQuestion,
    IReadOnlyDictionary<string, GuideQuestionDefinition> ThirdQuestions,
    string ResultTitle,
    string ResultMessage,
    string BibleReferences);

/// <summary>
/// Catálogo versionado do fluxo do guia. As respostas são identificadas por IDs estáveis;
/// os textos podem ser revisados sem quebrar o mapeamento das jornadas.
/// </summary>
public static class GuideFlowCatalog
{
    public const string Version = "1.0";

    public static IReadOnlyList<GuideChoice> EntryChoices { get; } =
    [
        new("conhecer-jesus", "Quero conhecer Jesus."),
        new("duvidas-deus-biblia", "Tenho dúvidas sobre Deus e a Bíblia."),
        new("momento-dificil", "Estou passando por um momento difícil."),
        new("crescer-com-jesus", "Já conheço Jesus e quero me aproximar mais dele."),
        new("preciso-de-algo", "Não sei explicar. Só sinto que preciso de algo.")
    ];

    public static IReadOnlyList<GuideJourneyDefinition> Journeys { get; } =
    [
        new(
            "conhecer-jesus", "Quero conhecer Jesus", "Um convite para descobrir quem Jesus é.",
            Q("assunto-jesus", "O que você gostaria de conhecer sobre Jesus?",
                C("identidade", "Quem Ele realmente é."), C("historia-ensinos", "Sua história e o que Ele ensinou."),
                C("morte-ressurreicao", "Por que Ele morreu e ressuscitou."), C("transformacao", "O que Jesus pode transformar na minha vida."),
                C("comecar-inicio", "Ainda não sei. Quero começar do início.")),
            Branches(
                ("identidade", Q("detalhe-identidade", "O que você gostaria de descobrir?", C("filho-de-deus", "Se Ele é realmente o Filho de Deus."), C("apenas-homem", "Se Ele era apenas um homem."), C("vidas-transformadas", "Por que tantas pessoas tiveram suas vidas transformadas por Ele."))),
                ("historia-ensinos", Q("detalhe-historia", "O que mais desperta sua curiosidade?", C("vida-terra", "Como foi sua vida aqui na Terra."), C("ensinamentos", "O que Ele ensinava sobre Deus e sobre nós."), C("milagres", "Os milagres que realizou."))),
                ("morte-ressurreicao", Q("detalhe-morte", "Qual dessas questões você gostaria de compreender?", C("por-que-morreu", "Por que Jesus precisou morrer."), C("morreu-pecados", "O que significa dizer que Ele morreu pelos nossos pecados."), C("ressuscitou", "Se Jesus realmente ressuscitou."))),
                ("transformacao", Q("detalhe-transformacao", "O que você mais gostaria de encontrar?", C("paz", "Paz para enfrentar o que estou vivendo."), C("perdao", "Perdão e uma nova oportunidade."), C("direcao", "Uma nova direção e propósito para minha vida."))),
                ("comecar-inicio", Q("detalhe-inicio", "Por onde gostaria de começar?", C("descobrir-jesus", "Descobrindo quem é Jesus."), C("por-que-veio", "Entendendo por que Ele veio ao mundo."), C("seguir-jesus", "Conhecendo o que significa seguir Jesus.")))
            ),
            "Há alguém que vale a pena conhecer: Jesus!",
            "Talvez você tenha chegado até aqui porque ouviu falar de Jesus, recebeu algum convite para conhecer a Bíblia ou simplesmente sente curiosidade sobre quem Ele realmente é. Talvez tenha algumas perguntas. Quem foi Jesus? Por que tantas pessoas acreditam nele? O que significa dizer que Ele morreu e ressuscitou? E o que tudo isso tem a ver com a minha vida? Você não precisa ter todas as respostas agora. Conhecer Jesus é uma descoberta que começa com a disposição de olhar para sua história, ouvir seus ensinamentos e entender por que sua vida continua transformando tantas pessoas. Jesus não veio ao mundo apenas para ensinar boas lições ou realizar milagres. Ele veio para nos revelar o amor de Deus e abrir o caminho para que pudéssemos ter um relacionamento com Ele. Esse convite revela o coração de Jesus. Ele chama pessoas reais, com suas dúvidas, dificuldades e histórias, para se aproximarem dele. Talvez seu primeiro passo seja simplesmente conhecer sua história. Leia, descubra, faça perguntas e permita-se compreender o que Jesus ensinou e fez. Você pode começar essa descoberta hoje. Jesus vale a pena ser conhecido.",
            "Mateus 11:28"),

        new(
            "duvidas-deus-biblia", "Tenho dúvidas sobre Deus e a Bíblia", "Você pode fazer perguntas e buscar a verdade.",
            Q("questoes-deus-biblia", "Qual dessas questões mais desperta sua curiosidade?",
                C("quem-e-deus", "Quem é Deus e como Ele é?"), C("deus-se-importa", "Deus realmente se importa comigo?"),
                C("sofrimento", "Por que existe tanto sofrimento no mundo?"), C("biblia-verdadeira", "Como saber se a Bíblia é verdadeira?"),
                C("relacionamento-deus", "Como Deus pode fazer parte da minha vida?")),
            Branches(
                ("quem-e-deus", Q("detalhe-deus", "O que você gostaria de entender?", C("como-deus-e", "Como Deus é de verdade?"), C("deus-bom-amoroso", "Como saber se Deus é bom e amoroso?"), C("deus-relacionamento", "Como Deus se relaciona com as pessoas?"))),
                ("deus-se-importa", Q("detalhe-cuidado", "Qual pergunta está mais próxima do que você sente?", C("conhece-historia", "Será que Deus conhece minha história?"), C("ama-erros", "Será que Deus me ama apesar dos meus erros?"), C("perceber-cuidado", "Como perceber o cuidado de Deus na minha vida?"))),
                ("sofrimento", Q("detalhe-sofrimento", "O que você gostaria de compreender?", C("pessoas-boas-sofrem", "Por que Deus permite que pessoas boas sofram?"), C("injusticas", "Por que existem tantas injustiças no mundo?"), C("esperanca-sofrimento", "Como encontrar esperança em meio ao sofrimento?"))),
                ("biblia-verdadeira", Q("detalhe-biblia", "Qual dessas dúvidas você gostaria de esclarecer?", C("como-chegou", "Como a Bíblia chegou até nós?"), C("confiar-biblia", "Por que podemos confiar no que ela ensina?"), C("mensagem-central", "Como entender a mensagem central da Bíblia?"))),
                ("relacionamento-deus", Q("detalhe-relacionamento", "Qual seria um primeiro passo para você?", C("comecar-relacionamento", "Como começar um relacionamento com Deus?"), C("conversar-deus", "Como conversar com Deus?"), C("vontade-deus", "Como descobrir o que Deus deseja para minha vida?")))
            ),
            "Suas perguntas podem ser o começo de uma grande descoberta!",
            "Talvez você tenha dúvidas sobre Deus, sobre a Bíblia ou sobre a própria fé. Talvez já tenha ouvido muitas opiniões diferentes e ainda não saiba no que acreditar. Quem é Deus? Será que Ele realmente se importa comigo? Por que existe tanto sofrimento? Como podemos saber se a Bíblia é verdadeira? São perguntas profundas, e você não precisa ter vergonha de fazê-las. A busca por respostas pode ser o começo de uma caminhada muito especial. Deus não nos convida a uma fé baseada em fingimento, mas a conhecê-lo de verdade. Esse versículo foi originalmente dirigido ao povo de Israel em um contexto específico, mas nos lembra de uma verdade importante sobre o relacionamento com Deus: Ele deseja ser conhecido. E a melhor maneira de começar essa descoberta é conhecendo Jesus. Por meio de sua vida, de seus ensinamentos e de suas atitudes, podemos compreender melhor o caráter de Deus e seu amor pela humanidade. Não tenha medo de perguntar, investigar e aprender. Você não precisa resolver todas as suas dúvidas hoje. Sua busca pode levar você a descobrir algo muito maior do que imaginava: quem Deus é e o quanto Ele deseja se relacionar com você.",
            "Jeremias 29:11-14"),

        new(
            "momento-dificil", "Estou passando por um momento difícil", "Você não precisa enfrentar tudo sozinho.",
            Q("situacao-atual", "O que mais se aproxima do que você está vivendo?",
                C("ansiedade-medo", "Tenho sentido ansiedade ou medo."), C("situacao-dificil", "Estou enfrentando uma situação muito difícil."),
                C("solidao", "Tenho me sentido sozinho."), C("sem-esperanca", "Estou sem esperança."),
                C("nao-estou-bem", "Não sei explicar. Só não estou bem.")),
            Branches(
                ("ansiedade-medo", Q("necessidade-ansiedade", "O que você mais gostaria de encontrar?", C("tranquilidade", "Mais tranquilidade para lidar com minhas preocupações."), C("forcas-medo", "Forças para enfrentar o medo."), C("confiar-incerteza", "Aprender a confiar em Deus mesmo sem saber o que vai acontecer."))),
                ("situacao-dificil", Q("necessidade-dificuldade", "O que mais pesa neste momento?", C("entender-sofrimento", "Não entender por que estou passando por isso."), C("forcas-continuar", "Sentir que não tenho forças para continuar enfrentando tudo."), C("esperanca-situacao", "Precisar encontrar esperança em meio a essa situação."))),
                ("solidao", Q("necessidade-solidao", "O que você mais gostaria de encontrar?", C("amado-importante", "Sentir que sou amado e importante."), C("deus-comigo", "Descobrir que Deus está comigo."), C("pertencer-acolhido", "Encontrar um lugar onde possa pertencer e ser acolhido."))),
                ("sem-esperanca", Q("necessidade-esperanca", "O que você gostaria de encontrar?", C("dias-melhores", "Um motivo para continuar acreditando em dias melhores."), C("historia-nao-acabou", "A certeza de que minha história não acabou."), C("esperanca-jesus", "Conhecer a esperança que existe em Jesus."))),
                ("nao-estou-bem", Q("necessidade-sem-explicar", "O que parece mais próximo do que você precisa?", C("encontrar-paz", "Gostaria de encontrar paz."), C("acolhimento", "Preciso de acolhimento e compreensão."), C("conhecer-esperanca", "Quero conhecer algo que possa trazer esperança."), C("comecar-algum-lugar", "Não sei. Só gostaria de começar por algum lugar.")))
            ),
            "Você não precisa enfrentar tudo sozinho!",
            "Talvez você esteja vivendo dias difíceis. Pode ser que sua mente esteja cansada, seu coração esteja angustiado ou que esteja enfrentando situações que parecem não ter solução. Talvez você nem consiga explicar exatamente o que está sentindo. Só sabe que não está bem. Antes de qualquer coisa, queremos que você saiba: sua dor importa. Você não precisa fingir que está tudo bem, nem encontrar todas as respostas agora. Deus conhece sua história e se importa com você. Mesmo nos momentos em que parece difícil enxergar uma saída, você não está esquecido por Ele. Deus não despreza um coração ferido. Ele nos acolhe em nossas fragilidades e nos oferece sua presença e seu cuidado. Isso não significa que todas as dificuldades desaparecerão imediatamente, mas significa que você pode encontrar nele companhia, consolo e esperança para continuar. E você também não precisa passar por tudo sozinho. Conversar com alguém de confiança, receber apoio da família, da igreja ou buscar ajuda profissional são atitudes importantes. Cuidar da sua saúde emocional também é importante. Talvez hoje você não consiga enxergar como as coisas vão melhorar. Tudo bem. Não precisa resolver sua vida inteira de uma vez. Dê um pequeno passo. Permita-se receber ajuda e descubra que existe esperança, mesmo quando tudo parece difícil. Deus se importa com você!",
            "Salmos 34:18"),

        new(
            "crescer-com-jesus", "Já conheço Jesus e quero me aproximar mais dele", "Sua caminhada com Jesus pode continuar crescendo.",
            Q("area-crescimento", "Em qual área você gostaria de crescer?",
                C("oracao", "Quero desenvolver minha vida de oração.", "Desejo aprender a conversar mais com Deus."),
                C("biblia", "Quero conhecer melhor a Bíblia.", "Desejo compreender e viver a Palavra."),
                C("ouvir-deus", "Quero aprender a ouvir a voz de Deus.", "Desejo reconhecer sua direção para minha vida."),
                C("fortalecer-fe", "Quero fortalecer minha fé.", "Desejo confiar mais em Deus e amadurecer espiritualmente."),
                C("perto-jesus", "Quero viver mais perto de Jesus.", "Desejo que minha vida reflita cada vez mais quem Ele é.")),
            Branches(
                ("oracao", Q("detalhe-oracao", "O que você deseja desenvolver?", C("comecar-orar", "Como começar a orar e conversar com Deus?"), C("oracao-constante", "Como manter uma vida de oração constante?"), C("sem-palavras", "Como orar quando não sei o que dizer?"))),
                ("biblia", Q("detalhe-leitura", "Qual desafio você encontra na leitura?", C("onde-comecar-biblia", "Não sei por onde começar a ler."), C("compreender-biblia", "Tenho dificuldade para compreender o que leio."), C("aplicar-palavra", "Quero aprender a aplicar a Palavra no meu dia a dia."))),
                ("ouvir-deus", Q("detalhe-direcao", "O que você gostaria de compreender?", C("reconhecer-direcao", "Como reconhecer a direção de Deus?"), C("deus-ou-pensamentos", "Como saber se estou ouvindo Deus ou apenas meus pensamentos?"), C("vontade-deus", "Como conhecer a vontade de Deus para minha vida?"))),
                ("fortalecer-fe", Q("detalhe-fe", "Em qual aspecto você deseja crescer?", C("confiar-dificuldades", "Como confiar em Deus mesmo nas dificuldades?"), C("fe-firme", "Como ter uma fé mais firme e constante?"), C("crescimento-espiritual", "Como perceber se estou crescendo espiritualmente?"))),
                ("perto-jesus", Q("detalhe-proximidade", "O que significa viver mais perto de Jesus para você?", C("seguir-ensinamentos", "Quero aprender a seguir os ensinamentos de Jesus."), C("carater-cristo", "Quero que minhas atitudes reflitam mais o caráter de Cristo."), C("relacionamento-jesus", "Quero compreender melhor como ter um relacionamento com Jesus.")))
            ),
            "Sua caminhada com Jesus pode continuar crescendo!",
            "Conhecer Jesus é o começo de uma caminhada maravilhosa. Mas, à medida que nos aproximamos dele, descobrimos que sempre existe algo novo para aprender, compreender e viver. Talvez você já ore, leia a Bíblia e participe de uma igreja, mas sente que deseja ir além. Talvez queira desenvolver uma vida de oração mais profunda, compreender melhor a Palavra, reconhecer a direção de Deus ou simplesmente viver de maneira cada vez mais parecida com Jesus. Esse desejo de crescer já pode ser um passo importante na sua caminhada. Crescer espiritualmente não acontece de um dia para o outro. É uma caminhada construída diariamente, por meio do relacionamento com Deus, da leitura da Palavra, da oração, da comunhão com outros cristãos e da disposição para colocar em prática aquilo que aprendemos. Não se trata de alcançar a perfeição ou comparar sua caminhada com a de outras pessoas. Trata-se de permitir que Jesus transforme, pouco a pouco, a maneira como pensamos, sentimos, escolhemos e nos relacionamos. Continue buscando a Deus. Converse com Ele, conheça sua Palavra e permita que o Espírito Santo conduza seus passos. Você não precisa ter chegado ao seu destino. Continue caminhando com Jesus. Sempre há mais para descobrir sobre Ele!",
            "2 Pedro 3:18"),

        new(
            "preciso-de-algo", "Não sei explicar. Só sinto que preciso de algo", "Você não precisa saber explicar. Pode começar por aqui.",
            Q("o-que-procura", "Se você pudesse encontrar algo neste momento, o que gostaria que fosse?",
                C("sentido-vida", "Conhecer algo que dê sentido à minha vida.", "Quero entender melhor a vida, Deus e meu propósito."),
                C("paz-coracao", "Encontrar paz para o meu coração.", "Quero descansar de tudo o que tenho vivido."),
                C("esperanca-mudanca", "Ter esperança de que as coisas podem mudar.", "Quero acreditar que existe algo melhor pela frente."),
                C("amor-nao-sozinho", "Sentir que sou amado e que não estou sozinho.", "Quero saber que alguém se importa comigo."),
                C("conhecer-jesus", "Conhecer Jesus, mesmo sem saber muito sobre Ele.", "Quero descobrir quem Ele é e o que pode significar para minha vida."),
                C("comecar", "Não sei. Só quero começar por algum lugar.", "Não consigo explicar o que procuro, mas gostaria de descobrir.")),
            Branches(
                ("sentido-vida", Q("detalhe-sentido", "O que você gostaria de descobrir?", C("por-que-criou", "Por que Deus me criou?"), C("deus-deseja", "Quem é Deus e o que Ele deseja para mim?"), C("jesus-sentido", "Como Jesus pode dar um novo sentido à minha vida?"))),
                ("paz-coracao", Q("detalhe-paz", "O que mais se aproxima do que você procura?", C("descanso-mente", "Um descanso para minha mente e meu coração."), C("alguem-compreenda", "Alguém que compreenda o que estou vivendo."), C("paz-circunstancias", "Uma paz que não dependa das circunstâncias."))),
                ("esperanca-mudanca", Q("detalhe-esperanca", "Que esperança você gostaria de encontrar?", C("historia-diferente", "A esperança de que minha história pode ser diferente."), C("nao-sozinho-dificuldades", "A certeza de que não estou sozinho nas dificuldades."), C("esperanca-em-jesus", "Conhecer a esperança que existe em Jesus."))),
                ("amor-nao-sozinho", Q("detalhe-amor", "O que você gostaria de descobrir?", C("deus-me-ama", "Se Deus realmente me ama."), C("deus-conhece", "Se Deus conhece minha história e se importa comigo."), C("pessoas-acolhem", "Como encontrar pessoas que me acolham e caminhem comigo."))),
                ("conhecer-jesus", Q("detalhe-conhecer-jesus", "Por onde gostaria de começar?", C("quem-jesus", "Descobrindo quem Jesus realmente é."), C("jesus-veio", "Entendendo por que Jesus veio ao mundo."), C("significado-seguir", "Conhecendo o que significa seguir Jesus."))),
                ("comecar", Q("detalhe-comecar", "O que você gostaria de conhecer primeiro?", C("quem-deus", "Quem é Deus?"), C("quem-jesus", "Quem é Jesus?"), C("evangelho", "O que é o Evangelho?"), C("aproximar-deus", "Como posso me aproximar de Deus?")))
            ),
            "Você não precisa saber explicar. Pode começar por aqui!",
            "Talvez você tenha chegado até aqui sem saber exatamente o que está procurando. Pode ser uma sensação de vazio, uma vontade de encontrar paz, o desejo de que sua vida tenha um sentido maior ou simplesmente a curiosidade de descobrir se existe algo além daquilo que você já conhece. Talvez você nem consiga colocar em palavras o que está sentindo. E tudo bem. Você não precisa ter todas as respostas, saber fazer uma oração ou conhecer a Bíblia para começar a se aproximar de Deus. Existe alguém que conhece você por inteiro, inclusive aquilo que você ainda não consegue explicar: Deus. Deus deseja ser conhecido. E uma das maneiras mais bonitas de descobrir quem Ele é está em conhecer Jesus. Jesus veio ao mundo para revelar o amor de Deus, nos oferecer perdão e abrir o caminho para um relacionamento com Ele. Talvez você ainda não saiba exatamente o que procura, mas pode começar conhecendo quem é Jesus, ouvindo seus ensinamentos e descobrindo o que Ele fez por nós. Não tenha pressa. Não precisa entender tudo hoje. Dê um pequeno passo, leia, descubra e permita-se conhecer essa história. Quem sabe aquilo que seu coração procura seja o começo de uma descoberta sobre o amor de Deus por você. E essa descoberta pode começar agora!",
            "Jeremias 29:13")
    ];

    public static GuideJourneyDefinition? FindJourney(string? journeyId) =>
        Journeys.FirstOrDefault(x => x.Id == journeyId);

    private static GuideQuestionDefinition Q(string id, string prompt, params GuideChoice[] choices) =>
        new(id, prompt, choices);

    private static GuideChoice C(string id, string text, string? description = null) =>
        new(id, text, description);

    private static IReadOnlyDictionary<string, GuideQuestionDefinition> Branches(
        params (string ChoiceId, GuideQuestionDefinition Question)[] branches) =>
        branches.ToDictionary(x => x.ChoiceId, x => x.Question, StringComparer.Ordinal);
}
