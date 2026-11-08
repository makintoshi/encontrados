# Configuração do Firestore

## Pacote
O projeto usa `Google.Cloud.Firestore` e Application Default Credentials (ADC).

## Configuração local
1. Crie/seleciona um projeto no Google Cloud e habilite a API Cloud Firestore.
2. Crie o banco Firestore no projeto.
3. Configure `Firestore:ProjectId` em `appsettings.Development.json` ou defina `FIRESTORE_PROJECT_ID`.
4. Autentique localmente com ADC usando a ferramenta Google Cloud CLI (`gcloud auth application-default login`) ou defina `GOOGLE_APPLICATION_CREDENTIALS` apontando para um arquivo de credenciais de conta de serviço local.
5. Não versione arquivos JSON de credenciais. Nunca coloque chaves privadas em `appsettings.json`.

## Cloud Run
- Associe uma service account dedicada ao serviço Cloud Run.
- Conceda a ela somente as permissões necessárias para ler o Firestore (por exemplo, papel de leitor de dados do Cloud Datastore/Firestore conforme a política do projeto).
- Defina `FIRESTORE_PROJECT_ID` nas variáveis de ambiente do serviço.
- Prefira identidade da service account do Cloud Run; não envie chave JSON para o container.

## Atenção a índices
Consultas combinando filtros e ordenação podem exigir índices compostos. O Firestore retorna uma mensagem com link para criar o índice necessário. Crie apenas os índices solicitados pelas consultas efetivamente usadas.

## Segurança
- O site público consulta somente `status = published`.
- Não implemente gravação pública de conteúdo.
- Painel administrativo futuro deve exigir autenticação e autorização antes de qualquer escrita.
- Os erros de conexão são registrados no log do servidor; não exponha detalhes do projeto, credenciais ou exceções ao visitante.
