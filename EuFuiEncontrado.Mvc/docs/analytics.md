# Analytics first-party no Firestore

## Coleção
`analytics_events` — um documento por evento.

Campos:
- `eventType`: page_view, article_view, question_view, collection_view, guide_view, whatsapp_click ou content_navigation.
- `occurredAtUtc`: data/hora UTC definida pelo servidor.
- `visitorId`: UUID aleatório persistido no navegador somente após consentimento.
- `path`: caminho sem query string ou fragmento.
- `previousPath`: caminho interno anterior, sem query string.
- `contentId`, `contentTitle`: quando aplicável.
- `referrerHost`: somente hostname externo, sem URL completa.
- `deviceType`: mobile, tablet, desktop ou unknown.

## Privacidade
- Coleta desligada até opt-in.
- Recusa também é persistida localmente para não exibir o aviso repetidamente.
- Não enviar IP, nome, e-mail, localização precisa, user-agent completo, parâmetros de URL ou conteúdo de formulários.
- Não rastrear rotas administrativas.
- O visitante pode retirar consentimento limpando os dados locais do site no navegador.
- O identificador é aleatório e não é uma identificação civil.
- Revisar política de privacidade institucional e prazo de retenção antes da publicação.

## Painel
`/admin/analytics`, protegido pela autenticação administrativa existente.
Períodos: 7, 30 e 90 dias.
A primeira versão consulta os eventos do período e agrega no servidor. Para volumes muito grandes, evoluir para agregações diárias pré-calculadas e retenção automática.
