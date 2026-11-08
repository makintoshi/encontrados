# Painel administrativo

## Funcionalidades nesta etapa
- Login administrativo por cookie.
- Autorização por role `Administrator`.
- Listagem de artigos.
- Criação e edição de artigos como rascunho.
- Pré-visualização de artigos, inclusive rascunhos.
- Publicação e arquivamento.
- Formulários protegidos com antiforgery token.

## Configurar credenciais

Não mantenha senha em texto puro no repositório.

A aplicação lê:
- `Admin:Username`
- `Admin:PasswordHash`

Também aceita variáveis de ambiente:
- `Admin__Username`
- `Admin__PasswordHash`

Gere um hash compatível com `PasswordHasher<AdminAccount>` usando uma pequena aplicação temporária .NET 8 que referencie o framework ASP.NET Core e execute:

```csharp
using EuFuiEncontrado.Mvc.Security;

Console.WriteLine(AdminPasswordHashGenerator.Hash("SENHA_FORTE_E_UNICA"));
```

Copie o resultado para `Admin__PasswordHash` e configure `Admin__Username`. Não inclua a senha nem o hash em commits públicos. Para Cloud Run, use Secret Manager para injetar as variáveis.

## Segurança antes de produção
Esta primeira implementação usa uma conta administrativa configurada por ambiente. Antes de publicar:
1. Configure HTTPS obrigatório (cookie usa SecurePolicy.Always).
2. Defina senha forte e exclusiva; armazene hash/segredo no Secret Manager.
3. Limite acesso ao painel por IAM/IAP ou outra camada de proteção, se possível.
4. Adicione rate limiting persistente ou proteção no proxy para tentativas de login. O log registra falhas, mas não implementa bloqueio persistente nesta versão.
5. Crie usuários individuais e auditoria se houver mais de um administrador.
6. Conceda à service account do Cloud Run somente permissões necessárias no Firestore.
7. Teste login, expiração, logout, CSRF, autorização e recuperação de erros.

## Limitações atuais
- Upload de imagem ainda não implementado; o campo aceita caminho/URL já existente.
- Formulários de categorias e perguntas ainda não implementados.
- Editor do artigo é textarea e armazena texto simples. Não interpreta HTML nem Markdown rico.
- Publicação altera status e timestamp. Revise o artigo na pré-visualização antes de publicar.
- A pré-visualização reaproveita a página pública e, por isso, a renderização do corpo permanece texto simples.
