# Modelo de dados — Firestore

## Objetivo

Manter cada conteúdo em um único documento e permitir diferentes formas de descoberta:
- coleção editorial;
- categorias/temas;
- perguntas dos visitantes;
- páginas institucionais.

Os modelos C# correspondentes estão em `Models/`.

## Coleções

### `articles/{articleId}`

Documento editorial principal.

Campos:
- `id`, `slug`, `title`, `summary`, `intro`, `body`
- `collectionId`, `collectionOrder`
- `categoryIds`: IDs de categorias associadas
- `relatedArticleIds`: IDs de artigos relacionados
- `referenceTexts`: referências bíblicas apresentadas no artigo
- `tags`
- `coverImage`
- `status`: `draft`, `published` ou `archived`
- `createdAtUtc`, `updatedAtUtc`, `publishedAtUtc`
- `seoTitle`, `seoDescription`

A coleção Conhecendo Jesus usa `collectionId = "conhecendo-jesus"` e `collectionOrder` de 1 a 12.

### `categories/{categoryId}`

Campos:
- `id`, `slug`, `name`, `description`
- `displayOrder`, `coverImage`, `isFeatured`, `status`

Categorias iniciais previstas para a navegação:
- `conhecendo-deus`
- `conhecendo-jesus`
- `a-biblia`
- `vida-e-fe`
- `o-evangelho`
- `uma-nova-vida`

Essas categorias são uma proposta de navegação do site; a associação de cada artigo deve ser definida editorialmente.

### `questions/{questionId}`

Campos:
- `id`, `slug`, `text`, `shortDescription`
- `recommendedArticleIds`
- `displayOrder`, `image`, `isFeatured`, `status`

Exemplos de perguntas para a home:
- Deus realmente se importa comigo?
- Por que existem sofrimento e injustiça?
- Quem foi Jesus de verdade?
- Como posso ser perdoado?
- Como começar a ler a Bíblia?

As recomendações devem ser selecionadas depois de relacionar cada pergunta ao conteúdo efetivo dos artigos. Não preencher relações por suposição.

### `contentPages/{pageId}`

Para páginas que não fazem parte da coleção de artigos, como:
- `o-evangelho`
- `sobre-o-projeto`

Campos:
- `id`, `slug`, `title`, `summary`, `body`
- `status`, `createdAtUtc`, `updatedAtUtc`, `publishedAtUtc`
- `seoTitle`, `seoDescription`

## Relações

- Um artigo pode pertencer a várias categorias (`Article.CategoryIds`).
- Uma pergunta pode recomendar vários artigos (`Question.RecommendedArticleIds`).
- Um artigo pode apontar para outros artigos relacionados (`Article.RelatedArticleIds`).
- Não duplicar o texto integral de artigos dentro de categorias ou perguntas.

## Decisões técnicas

1. IDs de documentos devem ser estáveis e legíveis (por exemplo, `quem-e-jesus-de-verdade`), sem depender do título exibido.
2. `slug` deve ser único dentro do tipo de conteúdo.
3. Datas são armazenadas em UTC.
4. O site público deve consultar apenas documentos com `status = "published"`.
5. O painel administrativo poderá criar e editar rascunhos; publicação deve atualizar `publishedAtUtc` e `updatedAtUtc`.
6. `body` deve ter um formato editorial definido antes de implementar o editor. Sugestão: Markdown com renderização controlada e sanitização; não aceitar HTML arbitrário sem sanitização.
7. A imagem de capa deve ser armazenada em serviço de arquivos (por exemplo, Cloud Storage) e o Firestore deve guardar apenas o caminho/URL.

## Índices e consultas prováveis

Planejar índices compostos quando as consultas reais forem implementadas:
- artigos publicados por `collectionId`, ordenados por `collectionOrder`;
- artigos publicados por `categoryIds` (consulta array-contains);
- perguntas publicadas ordenadas por `displayOrder`;
- páginas publicadas por `slug`.

O Firestore informa quando uma consulta exige índice composto e fornece o link para criá-lo.

## Conteúdo editorial

Os 12 títulos e sua ordem devem seguir o PDF revisado pelo mentor. O modelo define onde o conteúdo será armazenado, mas não cria nem reescreve o texto dos artigos.
