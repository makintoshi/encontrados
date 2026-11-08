# Administração de temas e perguntas

Acesse o painel autenticado:
- `/admin/artigos`
- `/admin/temas`
- `/admin/perguntas`

## Temas
Cada tema possui nome, slug, descrição, ordem, imagem, destaque e status.
Na edição do tema, marque os artigos que pertencem a ele. Ao salvar, o sistema sincroniza `Category.CategoryIds` nos documentos da coleção `articles`.

## Perguntas
Cada pergunta possui texto, slug, descrição curta, ordem, imagem, destaque e status.
Na edição, marque os artigos recomendados. Os IDs selecionados são salvos em `Question.RecommendedArticleIds`.

## Status
Novos temas e perguntas começam como `draft`. O administrador pode publicar ou arquivar pela listagem.
A página pública só deve exibir conteúdos publicados.

## Observações
- Imagens ainda são informadas por URL; upload de arquivos não faz parte desta etapa.
- O seletor lista artigos que não estão arquivados.
- A ordem de recomendação é atualmente a ordem alfabética dos artigos carregados. Uma ordenação manual por pergunta pode ser implementada depois.
- A associação de tema percorre os artigos e atualiza seus `categoryIds`; para bases grandes, prefira uma operação em lote com limite controlado.
- Compilação e integração com o projeto Firestore real ainda precisam ser validadas no ambiente de desenvolvimento.
