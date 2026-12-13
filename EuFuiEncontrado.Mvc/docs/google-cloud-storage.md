# Upload de imagens com Google Cloud Storage

O painel envia imagens para um bucket do Google Cloud Storage. O upload é permitido somente a usuários autenticados com a função `Administrator`.

## Configuração

1. Crie um bucket dedicado às imagens públicas do site, preferencialmente na mesma região dos serviços da aplicação.
2. Ative Uniform bucket-level access e Public access prevention deve ser configurado de acordo com a política pública escolhida. Para servir imagens diretamente ao navegador pela URL `https://storage.googleapis.com/...`, o bucket precisa permitir leitura pública dos objetos. Conceda `Storage Object Viewer` (`roles/storage.objectViewer`) a `allUsers` somente nesse bucket de mídia pública. Não use esse bucket para arquivos privados.
3. Conceda à service account usada pelo Cloud Run a permissão `Storage Object Creator` (`roles/storage.objectCreator`) no bucket. Se a aplicação também precisar excluir ou substituir objetos futuramente, avalie permissões adicionais separadamente.
4. Configure a variável de ambiente `MediaStorage__BucketName` com o nome do bucket.
5. Localmente, use Application Default Credentials (ADC) com uma conta de desenvolvimento que tenha permissão de criação de objetos. Não coloque chaves JSON no repositório.
6. Publique a aplicação e teste o envio de JPG, PNG e WebP pelo painel.

Exemplo de configuração local em `appsettings.Development.json` (não versionar valores sensíveis):

```json
{
  "MediaStorage": {
    "BucketName": "nome-do-seu-bucket",
    "MaxFileSizeBytes": 5242880
  }
}
```

No Cloud Run, configure `MediaStorage__BucketName` como variável de ambiente e use a service account anexada ao serviço.

## Comportamento e limites

- Formatos aceitos: JPEG/JPG, PNG e WebP.
- Tamanho máximo padrão: 5 MB.
- O servidor valida extensão, MIME type e assinatura inicial do arquivo.
- O nome do objeto é gerado pelo servidor em `site/AAAA/MM/`, evitando colisões e nomes enviados pelo usuário.
- A URL é gravada no campo de imagem do cadastro quando o usuário salva o artigo, tema ou pergunta.
- O upload não otimiza nem redimensiona imagens. Prefira imagens já preparadas para web.
- Objetos antigos não são removidos automaticamente quando uma imagem é substituída. Uma rotina de limpeza pode ser adicionada posteriormente.

## Segurança

A rota de upload exige autenticação administrativa e token antifalsificação. O bucket é destinado somente a imagens públicas do site; nunca envie documentos pessoais ou arquivos privados. O endpoint limita tamanho e formatos, mas uma revisão de segurança e teste no ambiente real continuam necessários antes da publicação.
