# Páginas públicas de temas

- `/temas`: lista todos os temas publicados, ordenados por `displayOrder`.
- `/temas/{slug}`: página individual de um tema, com artigos publicados associados.
- A página inicial exibe os temas publicados com `isFeatured = true`.
- Os cards usam `coverImage` quando preenchido; caso contrário, exibem uma capa visual neutra com o número de ordem.
- A seção de temas aparece após as perguntas e antes da coleção Conhecendo Jesus.

A seleção dos temas públicos filtra `status = published` no Firestore. A ordenação é feita em memória para evitar exigir índice composto para a consulta da listagem.
