# Preparação da publicação dos backups — SGA 1.8.0-rc.2

Este pacote complementa a versão 1.8.0-rc.2 já instalada. Extraia na raiz `C:\projetos\SGA_Corporativo`.

O App Service permanece no Azure. A imagem contém a mesma API/UI5, o cliente PostgreSQL 18 e os certificados CA necessários ao pg_dump. O banco continua sendo o Flexible Server existente. Nenhum servidor PostgreSQL adicional é criado.

O script cria (ou reutiliza no mesmo grupo/assinatura) um Azure Container Registry **Basic**, prepara uma pasta isolada com código selecionado e solicita o build remoto. Registry e build utilizam recursos faturáveis da Azure. O script não publica no App Service, não executa SQL e não cria Blob/Key Vault nesta etapa.

Não execute `az acr build .` na raiz do projeto: ela pode conter configurações e arquivos que não devem entrar no contexto. O script usa somente a pasta preparada, omite appsettings, arquivos .env, segredos nomeados, bancos, logs, arquivos compilados, node_modules e links de sistema de arquivos. O Dockerfile do contexto também recebe um `.dockerignore` padrão. Não inclua credenciais no código-fonte.

## Executar

```powershell
cd C:\projetos\SGA_Corporativo
powershell -ExecutionPolicy Bypass -File .\scripts\Build-AzureBackupImage.ps1
```

Não é necessário Docker local para esse build remoto. É necessário Azure CLI autenticado na assinatura E.U.A e permissões para criar/reutilizar Registry e executar ACR Tasks. Se a assinatura não permitir ACR Tasks, o build pode ser realizado posteriormente em um agente/host com Docker; o script não troca automaticamente o modelo de publicação.

Para apenas preparar/conferir os arquivos, sem executar comandos Azure:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\Build-AzureBackupImage.ps1 -PrepareOnly
```

O build utiliza versão e buildId no metadata da API/UI e em uma tag única. Isso não altera o release.json original. Ao concluir, copie a linha `IMAGEM PRONTA` e o resultado do build, sem credenciais, para continuarmos a configuração do slot `homolog`.

## Etapas seguintes para concluir a homologação

1. Conferir configurações de conexão do banco SGA e JWT no slot homolog, sem compartilhar seus valores. O slot possui configuração e identidade próprias. Confirmar o banco alvo antes de executar o SQL idempotente da rc.2.
2. Configurar identidade gerenciada do slot, permissão de pull da imagem, container Blob privado e acesso ao segredo da chave de criptografia no Key Vault.
3. Configurar os parâmetros DatabaseBackups do slot: AllowedHosts, chave ativa/key ring, BlobContainerUri, PgDumpPath Linux, CA, limites e ativação do executor. A chave do ambiente deve corresponder aos registros criptografados que ele utilizará; copiar o cadastro local requer a chave correspondente ou recadastro da senha.
4. Apontar somente o slot homolog para a imagem aprovada e conferir inicialização, versão e health.
5. Cadastrar um banco de homologação, gerar e baixar um `.backup`, verificar hash e restaurar em destino isolado. Validar permissões com outro usuário e auditoria. Geração de arquivo sem restauração não encerra a validação dos backups.
6. Promover a versão somente após o aceite dos testes. O módulo de Gestão de Deploys será iniciado depois dessa conclusão.

O cadastro de executores e a seleção explícita de referência de ambiente/Key Vault na interface foram combinados, mas ainda não integram a rc.2: esta versão tem executor configurado por ambiente e mantém suporte às referências antigas. Não é um agente de execução remota em VM.

## Verificação deste complemento

Dockerfile baseado na entrega anterior; verificado o conteúdo selecionado para o contexto e a consistência dos caminhos de build. Não foi possível executar PowerShell/ACR/Docker neste ambiente. O primeiro build real será o comando acima, na assinatura autorizada. Nenhum recurso Azure foi criado ou alterado durante a preparação deste pacote.
