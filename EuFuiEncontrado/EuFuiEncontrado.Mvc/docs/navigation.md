# Navegação por categorias e perguntas

## Rotas públicas
- `/temas/{slug}`: lista artigos associados a uma categoria.
- `/perguntas/{slug}`: apresenta uma pergunta e seus artigos recomendados.
- `/artigos/{slug}`: abre um artigo publicado.

## Como relacionar conteúdos

### Categoria
No documento `articles/{articleId}`, preencha `categoryIds` com os IDs das categorias relevantes.
Exemplo:
```json
{
  "categoryIds": ["conhecendo-jesus", "o-evangelho"]
}
```

### Pergunta
No documento `questions/{questionId}`, preencha `recommendedArticleIds` com IDs de artigos que realmente respondem ou ajudam a explorar a pergunta.
Exemplo estrutural:
```json
{
  "slug": "quem-e-jesus",
  "text": "Quem é Jesus de verdade?",
  "recommendedArticleIds": ["quem-e-jesus-de-verdade"],
  "displayOrder": 3,
  "isFeatured": true,
  "status": "published"
}
```

O exemplo é apenas estrutural. As relações editoriais devem ser definidas após revisar os textos completos; não assumir recomendações só pelo título.

## Comportamento da home
- Se houver perguntas publicadas com `isFeatured = true`, a home apresenta as perguntas do Firestore.
- Se não houver dados, mantém os cartões demonstrativos estáticos.
- A lista da coleção Conhecendo Jesus consulta os artigos publicados, ordenados por `collectionOrder`.

## Observação sobre a listagem por categoria
A consulta usa `array-contains` em `categoryIds`, filtra `status` e ordena por `title`. O Firestore pode solicitar um índice composto; crie o índice pelo link gerado no erro da consulta.
