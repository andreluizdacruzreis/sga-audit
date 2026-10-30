# SGA — Sistema de Gestão e Auditoria · 1.8.0-rc.1

## O que foi entregue

Gestão de Backups → **Bancos sob demanda**. Cadastro de sistemas/ambientes PostgreSQL Flexible Server, solicitação com justificativa, fila persistente, execução em segundo plano, arquivos `.backup` privados, SHA-256, download pela API autenticada e auditoria. A solicitação não fica presa à aba do navegador.

Apenas **SGA.Admin** cadastra/edita bancos e libera usuários. Ter o módulo Backups não libera automaticamente os bancos. Cada banco possui permissões independentes de **Solicitar** e **Baixar**; quem pode baixar acessa as cópias disponíveis daquele banco, inclusive as solicitadas por outro operador. Administradores gerais possuem acesso integral. Usuários precisam de conta ativa e do módulo Backups. Inativação do cadastro ou remoção da permissão bloqueia novas solicitações/downloads nas próximas requisições. Arquivos já baixados não são recuperados pelo sistema.

O cadastro armazena **somente o nome de uma referência**. A string e a senha ficam na configuração do processo, nunca na resposta dos endpoints. Nem o administrador consegue consultar a string pelo SGA. Na Azure, utilize uma referência do App Service ao Key Vault com identidade gerenciada. A referência, como `SIPEF_HOMOLOG`, não é a string e não deve conter a senha.

## 1. Aplicar na base local

1. Pare a API e o frontend. Extraia o ZIP na **raiz** `C:\projetos\SGA_Corporativo`, substituindo os arquivos completos.
2. Use a configuração **local** do SGA para os comandos abaixo. `ConnectionStrings__SgaDb` continua apontando para o banco do próprio SGA; não coloque nela a conexão de um banco a exportar.

```powershell
cd C:\projetos\SGA_Corporativo\backend
dotnet build src/SGA.Api/SGA.Api.csproj
dotnet ef database update --project src/SGA.Infrastructure --startup-project src/SGA.Api
```

A migration **20261021191656_AddDatabaseBackupDownloads já está incluída**, com designer e snapshot baseados exatamente no ZIP enviado. **Não execute `migrations add` para esta entrega.** Ela cria três tabelas, seus índices e relacionamentos; não apaga nem altera as tabelas anteriores. O snapshot inclui todas as 17 migrations anteriores da cópia enviada. Não use este snapshot sobre uma cópia com outras migrations posteriores não enviadas.

3. Reinicie API e frontend com os comandos habituais. Abra o SGA e pressione Ctrl+F5. Confira a versão **1.8.0-rc.1**.
4. Como administrador, abra Gestão de Backups → Bancos sob demanda. O cadastro pode ser testado com o executor desabilitado, sem conectar a bancos externos.

## 2. Preparar uma exportação local de homologação

O executor está **desabilitado por padrão**. Configure no mesmo PowerShell que iniciará a API. As variáveis desta sessão se perdem ao fechar a janela. As demais configurações existentes de JWT/SGA continuam necessárias.

Pré-requisitos:

- `pg_dump.exe` de versão principal igual ou superior à do PostgreSQL alvo. Exemplo abaixo usa cliente 18; ajuste para o caminho real instalado. Não é necessário instalar um servidor PostgreSQL local adicional se as ferramentas já existem.
- DNS/rede e firewall do Flexible Server permitindo a origem do computador. Se o servidor usa endpoint privado, é necessário acesso à rede privada/VPN.
- Conta PostgreSQL própria para exportação com CONNECT e leitura de todos os schemas, tabelas e sequências pretendidos. Verifique políticas de RLS e permissões de objetos; não use a conta de administração como padrão.
- Bundle PEM de certificados de autoridades confiáveis, aprovado pela infraestrutura, para validar o certificado do servidor. Configure o caminho real; não desligue a validação TLS.
- Pasta privada fora de `wwwroot`, em volume protegido, com acesso somente ao operador/processo da API. No Windows configure a ACL da pasta. O SGA não adiciona criptografia própria ao arquivo; utilize criptografia do volume, como BitLocker. No Linux os arquivos temporários são criados com modo 600 e diretório 700.

```powershell
# Ajuste caminhos e nome do servidor. Estes valores não contêm senha.
$env:DatabaseBackups__Enabled = 'true'
$env:DatabaseBackups__PgDumpPath = 'C:\Program Files\PostgreSQL\18\bin\pg_dump.exe'
$env:DatabaseBackups__StoragePath = 'C:\SGA-Privado\Backups'
$env:DatabaseBackups__AllowedHosts = 'SEU-SERVIDOR.postgres.database.azure.com'
$env:DatabaseBackups__SslRootCertificate = 'C:\SGA-Privado\Certificados\ca-bundle.pem'
$env:DatabaseBackups__RetentionHours = '24'
$env:DatabaseBackups__TimeoutMinutes = '60'
$env:DatabaseBackups__MaxBytes = '5368709120'
$env:DatabaseBackups__MaxStoredBytes = '21474836480'

# A entrada não é exibida nem gravada como literal no histórico do PowerShell.
# Informe no prompt a string Npgsql completa, por exemplo:
# Host=SEU-SERVIDOR.postgres.database.azure.com;Port=5432;Database=SEU_BANCO;Username=CONTA_EXPORTACAO;Password=SENHA;SSL Mode=VerifyFull
$backupSecret = Read-Host 'String de conexão do banco de HOMOLOGAÇÃO' -AsSecureString
$env:DatabaseBackups__Connections__SIPEF_HOMOLOG = [System.Net.NetworkCredential]::new('', $backupSecret).Password
Remove-Variable backupSecret

cd C:\projetos\SGA_Corporativo\backend
dotnet run --project src/SGA.Api --urls 'http://localhost:5080'
```

Não compartilhe o conteúdo da variável nem envie a string por aqui. O texto com `SEU-SERVIDOR` é apenas exemplo, não é uma conexão válida. Para múltiplos servidores, `AllowedHosts` recebe os nomes completos separados por vírgulas. São aceitos hosts Azure `*.postgres.database.azure.com`, porta 5432 e TLS `VerifyFull`. O nome de banco deve ter até 63 caracteres e não conter `=`, `:`, `/`, `\` ou `*`; nomes usuais de bancos com letras, números, hífen e underscore são aceitos. Não são suportadas conexões PostgreSQL locais/on-premises nesta entrega.

Cadastre na tela:

- Sistema/cliente: nome para identificação.
- Ambiente: Homologação neste primeiro teste.
- Referência da conexão: **SIPEF_HOMOLOG** (exatamente o sufixo da variável).
- Cadastro ativo e justificativa.

Clique **Gerar backup**, informe a finalidade e aguarde. A tela atualiza a cada 15 segundos. Depois de disponível, clique **Baixar**. Edge/Chrome com gravação direta em disco permitem transferência sem carregar o arquivo inteiro na memória; quando esse recurso não existe, o fallback é limitado a 256 MB.

## 3. Validar as permissões com a Ana

1. Administrador: libere o módulo Backups para a Ana.
2. Sem permissão por banco: Ana não vê o banco nesta nova tela.
3. No banco → Permissões: selecione somente **Solicitar** para Ana, com justificativa. Ela vê o banco e pode solicitar; não pode baixar nem editar/configurar conexões.
4. Troque para somente **Baixar**: ela pode baixar uma cópia disponível, mas não gerar outra.
5. Libere ambas: valide o fluxo completo.
6. Remova as permissões: banco e downloads deixam de estar acessíveis, inclusive por chamada direta à API.
7. Cadastre outro banco sem liberar para Ana e confirme o isolamento.
8. Confira os eventos de configuração, liberação, solicitação, início, conclusão/falha e download na auditoria.

A permissão do módulo Backups existente continua permitindo as rotinas anteriores do módulo. A segregação desta entrega se refere aos novos bancos sob demanda. A autorização de download é registrada antes de enviar o stream; o evento não comprova que o navegador terminou a transferência.

## 4. Execução, retenção e falhas

- Fila no banco do SGA, uma execução global por vez, coordenada por lock de sessão PostgreSQL. Após interrupção, uma execução pendente em `Running` é marcada como falha, sem afirmar sucesso nem reiniciar silenciosamente o dump.
- Uma solicitação pendente por banco; intervalo mínimo de cinco minutos entre pedidos; fila máxima de 20. A gravação da fila é serializada para aplicar esse limite.
- Arquivo custom PostgreSQL, cabeçalho `PGDMP`, tamanho e SHA-256 conferidos. O SHA-256 identifica os bytes gerados; **não comprova restaurabilidade**.
- Padrões: 60 minutos por execução, 5 GiB por arquivo, reserva de capacidade para até 20 GiB de arquivos prontos e validade de 24 horas. São limites configuráveis. Reserve espaço de disco temporário suficiente também no executor.
- Ao atingir o limite de armazenamento, o pedido falha com `STORAGE_LIMIT`; aguarde expiração ou ajuste capacidade/retenção. A reserva usa o limite máximo por novo arquivo, mesmo que o dump final seja menor.
- Downloads são bloqueados pelo horário de validade, mesmo antes da limpeza física. A exclusão física ocorre nos ciclos do executor ativo, entre execuções. Configure também lifecycle no Blob para limpeza complementar de objetos órfãos quando houver parada prolongada.
- Histórico e auditoria permanecem. Não existe restauração automática, agendamento desta exportação ou envio de e-mail nesta entrega.
- Credencial é passada ao cliente por arquivo `pgpass` temporário privado, removido ao terminar/falhar. Não vai na linha de comando nem em `PGPASSWORD`. Saída bruta do `pg_dump` é descartada para não revelar nomes, dados ou credenciais; a interface apresenta códigos e orientações genéricas.
- `GENERATION_FAILED`: confira referência/secret resolvido, allowlist, DNS/firewall, certificados, versão do cliente, leitura de objetos/RLS, armazenamento e limites. `ACCESS_REVOKED`: acesso retirado antes de executar. `WORKER_INTERRUPTED`: solicite nova cópia após normalizar o serviço.

Verifique a restauração em um banco **isolado e descartável**, com `pg_restore` de versão compatível. Por exemplo, depois de criar e autorizar esse destino:

```powershell
& 'C:\Program Files\PostgreSQL\18\bin\pg_restore.exe' --list 'C:\caminho\SGA-ARQUIVO.backup'
```

A listagem é apenas inspeção. O aceite operacional exige restaurar em destino isolado e conferir objetos, dados e aplicação. O dump não inclui papéis globais do cluster, configuração completa da infraestrutura nem substitui o PITR/backup automático gerenciado da Azure.

## 5. Preparação para Azure — não executar o deploy ainda

O ZIP contém SQL **idempotente completo** em `docs/releases/SGA-1.8.0-rc.1-Azure.sql`, incluindo as migrations anteriores de chamados. Só execute no banco correto de homologação durante a publicação planejada, após revisão e proteção do ambiente. Esta entrega não aplicou SQL nem mudou recursos na Azure.

O publish ZIP habitual não instala `pg_dump` e suas bibliotecas no App Service. Para um runtime reproduzível, a entrega inclui **Dockerfile opcional** em `deploy/database-backups`, com .NET 10, UI5 e cliente PostgreSQL 18, certificado CA e execução sem root. Ainda é necessário construir/testar essa imagem, disponibilizá-la no registro e configurar o App Service para executá-la. Nenhuma troca de modo de publicação é feita automaticamente. O Dockerfile não foi construído neste ambiente.

```powershell
# Preparação opcional; não faz push nem altera Azure.
cd C:\projetos\SGA_Corporativo
docker build -f deploy/database-backups/Dockerfile -t sga-audit:1.8.0-rc.1 .
```

No App Service:

1. Identidade gerenciada habilitada. Key Vault com acesso mínimo ao segredo necessário. `DatabaseBackups__Connections__SIPEF_HOMOLOG` recebe uma **referência do App Service** ao segredo; o segredo contém a string completa. Referências não resolvidas falham de modo seguro.
2. Storage Blob com **container privado** já criado. Identidade com `Storage Blob Data Contributor` no escopo necessário. O runtime autentica via `DefaultAzureCredential`, sem chave de conta/SAS no SGA. `DatabaseBackups__BlobContainerUri` recebe `https://CONTA.blob.core.windows.net/CONTAINER` (sem SAS). O código recusa leitura/upload quando o container permite acesso público.
3. Firewall/VNet/DNS permitindo API → PostgreSQL, Key Vault e Blob. TLS permanece `VerifyFull`. `AllowedHosts` contém apenas os Flexible Servers autorizados.
4. `DatabaseBackups__Enabled=true`, caminhos do cliente/CA e limites. O Dockerfile já define os caminhos Linux. Em ambiente que não seja Development, é **obrigatório usar Blob**; o armazenamento local não serve como destino final.
5. Executor precisa de processo continuamente ativo (Always On ou execução equivalente), disco temporário e capacidade dimensionados. A fila é persistente, mas não roda com o processo parado. Todas as instâncias devem usar o mesmo banco SGA, container, referências e limites. Para cargas grandes, separar o executor da API é uma evolução de arquitetura; não escale este fluxo sem teste de capacidade.
6. Faça teste de geração, download, negação de acesso e restauração isolada antes do aceite.

Referências oficiais:
- PostgreSQL pg_dump: https://www.postgresql.org/docs/18/app-pgdump.html
- Arquivo de senha: https://www.postgresql.org/docs/18/libpq-pgpass.html
- TLS: https://www.postgresql.org/docs/18/libpq-ssl.html
- Azure dump/restore: https://learn.microsoft.com/azure/postgresql/migrate/how-to-migrate-using-dump-and-restore
- Referências Key Vault: https://learn.microsoft.com/azure/app-service/app-service-key-vault-references
- Blob .NET/identidade: https://learn.microsoft.com/azure/storage/blobs/storage-quickstart-blobs-dotnet

## Verificação desta entrega

Build .NET e build UI5 concluídos. Testes automatizados de isolamento, permissões independentes, revogação, políticas das rotas, tradução Npgsql, limites, subprocesso, SHA-256 e remoção dos arquivos temporários utilizaram dados em memória e um executável de teste que simula pg_dump. A migration foi gerada a partir do snapshot enviado e o SQL foi revisado. **Não houve conexão com seus bancos, aplicação da migration em PostgreSQL real, teste visual em navegador, build da imagem ou teste de ponta a ponta na Azure.** A validação real será realizada no ambiente local/autorizado, começando por homologação.
