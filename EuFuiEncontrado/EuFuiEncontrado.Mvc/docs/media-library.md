# Biblioteca de mídias

Acesse `/admin/midias` pelo painel administrativo.

## Recursos
- Lista as imagens no prefixo `site/` do bucket configurado.
- Mostra miniatura, nome, tipo, tamanho e data de atualização.
- Permite abrir a imagem em outra aba e copiar a URL pública.
- Exibe até 200 imagens mais recentes para manter a página leve.

## Reutilização
Copie a URL e cole no campo de imagem de artigo, tema ou pergunta. No editor de artigos, também é possível enviar uma nova imagem diretamente e inseri-la no cursor.

## Permissões
A listagem usa as credenciais da aplicação para consultar os objetos no bucket. A service account do Cloud Run precisa de permissão `Storage Object Viewer` para listar objetos, além da permissão de criação já descrita em `docs/google-cloud-storage.md`. A leitura pública dos objetos é necessária para que o site mostre as imagens, mas não substitui a permissão administrativa para listar a biblioteca.

A biblioteca não exclui nem altera arquivos. A exclusão exige uma rotina específica e confirmação adicional para evitar remover imagens que ainda estejam em uso.
