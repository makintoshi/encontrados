# Guia interativo — Por onde começar?

## Princípios
- Participação opcional; o visitante pode ignorar o guia e navegar livremente.
- Não exige cadastro.
- Não salva respostas nem cria perfil.
- Não faz diagnóstico emocional ou espiritual.
- A escolha serve apenas para localizar uma pergunta publicada e recomendar artigos publicados.

## Fluxo
1. Visitante abre `/por-onde-comecar`.
2. Escolhe um dos cinco assuntos.
3. Para quatro opções, o servidor encontra a pergunta correspondente na coleção `questions` e usa seus `recommendedArticleIds`.
4. Para “Quero entender o Evangelho”, o guia recomenda diretamente o artigo `o-que-e-o-evangelho`.
5. O guia exibe somente artigos publicados. A pergunta também pode ser aberta em sua página completa.

## Mapeamento das opções
As opções e slugs estão em `ViewModels/Guide/GuideOptions.cs`:
- `jesus` → pergunta `quem-e-jesus-de-verdade`
- `deus` → pergunta `deus-se-importa-comigo`
- `dificil` → pergunta `por-que-existe-o-sofrimento`
- `evangelho` → artigo `o-que-e-o-evangelho`
- `seguir` → pergunta `como-posso-me-aproximar-de-jesus`

Os slugs acima correspondem aos conteúdos cadastrados no Firestore no momento desta implementação. Se forem alterados no painel, atualizar também o mapeamento.

## Segurança e privacidade
- O formulário usa antiforgery token.
- As respostas não são persistidas.
- Não adicionar analytics de respostas individuais sem uma decisão explícita de privacidade e consentimento.


## Resultados personalizados e Analytics

- Os 80 resultados aprovados ficam em `docs/guide-results.json`.
- Cada resultado é identificado pela combinação `journeyId + secondChoiceId + thirdChoiceId`, evitando colisões de respostas repetidas.
- O conteúdo de cada resultado inclui título, mensagem, referência bíblica e próximo passo.
- O visitante recebe um artigo principal e até dois complementares, somente publicados.
- Analytics do guia é coletado apenas após consentimento: `guide_journey_selected`, `guide_second_choice` e `guide_result`.
- O painel `/admin/analytics` agrega jornadas, necessidades, resultados e etapas do funil. As respostas não são vinculadas a nome, telefone ou cadastro.
