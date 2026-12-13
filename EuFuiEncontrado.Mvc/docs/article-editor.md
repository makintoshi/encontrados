# Editor de artigos

O painel de artigos utiliza Markdown para estruturar o conteúdo sem permitir HTML livre.

## Recursos
- Subtítulos (H2), negrito, itálico, listas e citações.
- Inserção de links e indicação de referências bíblicas.
- Pré-visualização rápida no navegador.
- Upload de imagens para o Google Cloud Storage e inserção no ponto do cursor.
- Conversão Markdown para HTML no servidor com Markdig.
- Sanitização do HTML gerado antes de exibi-lo ao visitante.

## Sintaxe útil
- `## Subtítulo`
- `**texto em negrito**`
- `*texto em itálico*`
- `- item de lista`
- `> trecho em destaque`
- `[texto do link](https://exemplo.com)`
- `![descrição da imagem](https://...)`

## Compatibilidade
O campo `body` no Firestore continua sendo texto. O conteúdo já existente em texto simples continua legível como parágrafos; novos recursos podem ser usados gradualmente. Não cole HTML diretamente no editor. A pré-visualização local é simplificada; a renderização definitiva ocorre no servidor com sanitização.

## Dependências
- Markdig para conversão Markdown/HTML.
- HtmlSanitizer para remover elementos e atributos não permitidos.
- O upload de imagens depende da configuração do Google Cloud Storage descrita em `docs/google-cloud-storage.md`.
