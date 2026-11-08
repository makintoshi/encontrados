# Eu Fui Encontrado — ASP.NET Core MVC

Estrutura inicial migrada do protótipo aprovado para ASP.NET Core MVC com .NET 8.

## Estrutura
- `Controllers/HomeController.cs`: controlador da página inicial.
- `Views/Home/Index.cshtml`: conteúdo da home.
- `Views/Shared/_Layout.cshtml`: layout compartilhado, metadados, fontes e referências aos assets.
- `wwwroot/css/site.css`: estilos responsivos.
- `wwwroot/js/site.js`: menu mobile e ano dinâmico.

## Executar localmente
Requer o SDK do .NET 8 instalado.

```bash
dotnet restore
dotnet run
```

Abra a URL indicada pelo terminal.

## Estado atual
- A home foi migrada para Razor e usa o layout MVC.
- Ainda não há integração com Firestore, autenticação ou painel administrativo.
- Os links das seções são âncoras demonstrativas; as páginas de artigos e busca ainda serão implementadas.
- As imagens e fontes de demonstração são carregadas de serviços externos. Para produção, recomenda-se baixar/otimizar e hospedar as imagens em `wwwroot/images`.
- O menu de busca é apenas visual nesta etapa.

## Próximas etapas sugeridas
1. Criar modelos para artigos, categorias e perguntas.
2. Definir a estrutura das coleções no Firestore.
3. Integrar a coleção de 12 artigos usando o PDF revisado como fonte de conteúdo.
4. Implementar busca e guia interativo.
5. Criar painel administrativo e controles de publicação.

## Modelo de conteúdo
Os modelos iniciais estão em `Models/` e a documentação do Firestore em `docs/firestore-data-model.md`.
O arquivo `docs/conhecendo-jesus-metadata.json` contém somente os 12 títulos e a ordem aprovados; os textos integrais ainda devem ser transcritos do PDF revisado.

## Integração inicial com Firestore
- Pacote `Google.Cloud.Firestore` adicionado ao projeto.
- Registro de `FirestoreDb` em `Program.cs`.
- Repositórios de artigos, categorias e perguntas.
- Home consulta artigos publicados da coleção `conhecendo-jesus` e perguntas em destaque.
- Rota de artigo: `/artigos/{slug}`.
- Instruções de configuração em `docs/firestore-setup.md`.

A aplicação precisa de `Firestore:ProjectId` (ou `FIRESTORE_PROJECT_ID`) e credenciais ADC válidas. Sem esses dados, a home exibe a versão estática de demonstração e registra o erro no servidor.

## Navegação por temas e perguntas
- `CategoriesController` e view para `/temas/{slug}`.
- `QuestionsController` e view para `/perguntas/{slug}`.
- A home passa a usar perguntas em destaque do Firestore quando disponíveis.
- Documentação de relações editoriais em `docs/navigation.md`.

## Guia interativo
- Rota `GET/POST /por-onde-comecar`.
- Cinco opções de exploração configuradas em `GuideOptions`.
- Recomenda artigos com base em documentos da coleção `questions`.
- Não salva respostas, não exige cadastro e usa antiforgery token.
- Instruções editoriais em `docs/guide.md`.

## Painel administrativo inicial
- Login em `/admin/login` com cookie seguro e role Administrator.
- CRUD inicial de artigos: criar, editar, pré-visualizar, publicar e arquivar.
- Credenciais por configuração/variáveis de ambiente; nunca versionar senha.
- Documentação em `docs/admin-panel.md`.
- Categorias e perguntas ainda não possuem telas de administração nesta etapa.
\n\n## Painel administrativo\n\nAlém dos artigos, o painel agora inclui gestão de temas (`/admin/temas`) e perguntas (`/admin/perguntas`), com associação visual de artigos. Consulte `docs/admin-taxonomy.md`.\n\n\n## Upload de imagens\n\nO painel agora inclui upload de JPG, PNG e WebP para Google Cloud Storage. Configure `MediaStorage__BucketName` e siga `docs/google-cloud-storage.md` antes de testar.\n\n\n## Editor de artigos\n\nEditor Markdown com barra de ferramentas, pré-visualização, upload de imagens inline e sanitização de HTML no servidor. Consulte `docs/article-editor.md`.\n\n\n## Biblioteca de mídias\n\nAcesse `/admin/midias` para consultar as imagens no bucket, copiar URLs e reutilizá-las. Consulte `docs/media-library.md`.\n