# SGA — 1.10.0-rc.1 | Backup para o computador

## Funcionamento

A API gera um dump lógico PostgreSQL em formato custom, em uma pasta temporária privada da instância Azure, e libera o download pelo SGA. O usuário escolhe o arquivo de destino no computador. Não é necessário configurar conta, container, identidade ou chave de Azure Blob Storage para esse modo.

O fluxo é **Gerar backup → Na fila → Gerando → Disponível → Baixar**. O dump não é enviado como parte da solicitação inicial de geração. A geração acontece em background, sem manter o navegador aguardando uma conexão longa. Senha e string de conexão permanecem no servidor. O usuário autorizado a baixar recebe todo o conteúdo lógico do banco; as permissões de solicitar e baixar continuam separadas por banco e também exigem o módulo Backups.

O arquivo fica disponível até a expiração (padrão de 2 horas) e pode ser baixado novamente nesse intervalo. O servidor não o exclui imediatamente após uma resposta HTTP, pois isso não comprova que o navegador terminou de gravar no disco. A auditoria de download registra a autorização de entrega, não uma confirmação de conclusão no computador.

O histórico, o tamanho e o SHA-256 ficam no banco mesmo quando o arquivo expira ou desaparece. Se a instância for recriada e perder o arquivo, a tela indica indisponibilidade e o executor registra a falha; solicite nova geração. Arquivos prontos e arquivos órfãos são limpos pelo worker. Arquivos de senha de processos encerrados são removidos também na limpeza de órfãos.

## Restrição operacional importante

Este modo usa **disco temporário local de uma única instância**, fora da pasta pública. Não oferece a durabilidade nem o compartilhamento entre instâncias do Blob Storage. Não habilite com múltiplas instâncias ou múltiplos executores/slots usando o mesmo banco de metadados de backup. Mantenha somente homolog com o executor habilitado durante a validação. Não faça mudanças de escala/autoscale enquanto ele estiver habilitado. A opção `TemporarySingleInstance=true` é uma declaração do administrador, não um serviço de controle de escala.

Os limites iniciais são 512 MiB por dump, 1 GiB para arquivos prontos e 2 horas de retenção. O worker reserva o limite de um dump antes de iniciar outro e verifica espaço livre com margem adicional de 128 MiB. Limites maiores dependem da capacidade temporária efetiva do plano e do tamanho dos bancos. Comece por um banco pequeno de testes; não apresente o limite inicial como adequado a todos os bancos da empresa.

A limpeza normalmente roda a cada 10 segundos, mas a execução de um dump serializa o worker; uma exclusão física pode ocorrer depois do vencimento. O endpoint recusa imediatamente arquivos vencidos, mesmo antes da exclusão. Falhas da aplicação/instância também podem interromper a limpeza até a próxima inicialização. Uma cópia já baixada no computador fica sob a política de guarda e descarte da empresa.

## Aplicar localmente

Pacote incremental sobre 1.9.0-rc.1, com arquivos completos alterados. Pare a API/frontend e extraia na raiz `C:\projetos\SGA_Corporativo`.

```powershell
cd C:\projetos\SGA_Corporativo\backend
dotnet build
```

**Não há migration nova.** Não execute `migrations add` para esta versão. Credenciais e registros existentes são mantidos. Não é necessário aplicar novamente o SQL da versão 1.9.0-rc.1 já validado na homologação.

Para o modo Temporary também no Windows local, use seu caminho de pg_dump.exe como uma string, sem executá-lo na atribuição:

```powershell
$env:DatabaseBackups__StorageMode = 'Temporary'
$env:DatabaseBackups__TemporarySingleInstance = 'true'
$env:DatabaseBackups__PgDumpPath = 'C:\Program Files\PostgreSQL\18\bin\pg_dump.exe'
$env:DatabaseBackups__StoragePath = "$env:LOCALAPPDATA\SGA\BackupsTemporarios"
$env:DatabaseBackups__RetentionHours = '2'
```

Esse exemplo local usa o pg_dump 18 que você já localizou; o cliente 16 será utilizado na Azure para o servidor 16.15. Preserve as configurações locais de JWT, banco SGA, chave de criptografia e AllowedHosts. `ProvisionReadyFile` e o certificado Linux descritos abaixo devem ser configurados apenas na Azure, não no terminal Windows. O exemplo não habilita automaticamente a geração local.

## Homologação Azure — sequência de publicação

### 1. Conferir instância e capacidade

No PowerShell Windows, confirme quantas instâncias estão ativas no slot:

```powershell
az webapp list-instances --resource-group sga --name sga-audit --slot homolog --query 'length(@)' -o tsv
```

Prossiga somente se houver uma instância e a escala não estiver configurada para aumentar durante esse uso. Se retornar outro valor ou houver dúvida sobre autoscale, confira antes de habilitar. Não reduza automaticamente a escala de um plano compartilhado com outras aplicações.

No **SSH da aplicação homolog**, verifique o espaço temporário:

```bash
df -h /tmp
```

A instalação dos clientes consome espaço adicional. O espaço precisa comportar os dumps e a margem, além do uso normal da aplicação/plano.

### 2. Configurar o modo, ainda desabilitado

No PowerShell, use a coleção abaixo para enviar todas as configurações de uma vez. Ela não contém senhas. O comando modifica somente o slot homolog e pode reiniciá-lo.

```powershell
$backupSettings = @(
    'DatabaseBackups__Enabled=false'
    'DatabaseBackups__StorageMode=Temporary'
    'DatabaseBackups__TemporarySingleInstance=true'
    'DatabaseBackups__PgDumpPath=/usr/lib/postgresql/16/bin/pg_dump'
    'DatabaseBackups__StoragePath=/tmp/sga-private-dumps'
    'DatabaseBackups__ProvisionReadyFile=/tmp/sga-backup-tools.ready'
    'DatabaseBackups__SslRootCertificate=/etc/ssl/certs/ca-certificates.crt'
    'DatabaseBackups__RetentionHours=2'
    'DatabaseBackups__MaxBytes=536870912'
    'DatabaseBackups__MaxStoredBytes=1073741824'
    'DatabaseBackups__TimeoutMinutes=30'
)
az webapp config appsettings set --resource-group sga --name sga-audit --slot homolog --slot-settings $backupSettings -o none
```

Não configure `BlobContainerUri`. Se já houver um valor antigo, Temporary o ignora; não modifica recursos nem arquivos no Storage existente. O diretório informado é dedicado ao SGA e não pode ser a raiz de `/tmp`, uma pasta pública, um caminho relativo ou um link simbólico direto. Em Linux, ele é criado com permissão 0700, e dumps/arquivos de senha com 0600.

### 3. Gerar e publicar a versão

```powershell
cd C:\projetos\SGA_Corporativo
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\Publish-Azure.ps1 -AppName sga-audit -ResourceGroup sga -Slot homolog
```

Execute o comando de deploy exato impresso ao final do script, verificando `--slot homolog`. O ZIP inclui API, interface e os dois scripts de inicialização na raiz da API, fora de wwwroot. O publicador normaliza os scripts para LF e UTF-8 sem BOM. A versão da tela deve ser `1.10.0-rc.1` após Ctrl+F5.

### 4. Configurar a inicialização depois que o novo ZIP estiver publicado

Somente após o deploy que incluiu os scripts, configure:

```powershell
az webapp config set --resource-group sga --name sga-audit --slot homolog --startup-file 'bash /home/site/wwwroot/startup-sga.sh' -o none
```

Se houver um comando de inicialização personalizado anterior, registre-o e revise sua finalidade antes de substituí-lo. O comando pode ser consultado no portal sem divulgar segredos em prints.

O script inicia a API e prepara as ferramentas PostgreSQL em background. Se pg_dump/pg_restore 16 e os certificados já estiverem presentes, apenas verifica e sinaliza prontidão. Em uma nova instância Ubuntu 24.04, instala `postgresql-client-16` e `ca-certificates` a partir dos repositórios configurados do sistema. A instalação requer root, acesso aos repositórios e o utilitário flock; a imagem Ubuntu observada no seu SSH executa como root. Uma falha na instalação mantém a geração indisponível, enquanto a API pode continuar atendendo.

A instalação em uma nova instância depende de rede e pode levar alguns minutos. O marcador só é criado após a validação dos clientes. Não são utilizados Docker, ACR nem conexão PostgreSQL nessa instalação.

No SSH do **slot homolog**, confira:

```bash
/usr/lib/postgresql/16/bin/pg_dump --version
/usr/lib/postgresql/16/bin/pg_restore --version
test -f /tmp/sga-backup-tools.ready && echo 'Ferramentas prontas'
test -s /etc/ssl/certs/ca-certificates.crt && echo 'Certificados disponíveis'
```

### 5. Chave de criptografia e servidores permitidos

Preserve a chave existente se houver conexões criptografadas cadastradas nessa base. Uma chave aleatória nova não decifra os registros anteriores. O ID ativo e as chaves antigas necessárias devem permanecer disponíveis fora do banco. Azure Key Vault pode fornecer referências a esses valores; não é obrigatório criar um cofre para esse teste.

Para conferir apenas os nomes das configurações de backup, sem mostrar seus valores:

```powershell
az webapp config appsettings list --resource-group sga --name sga-audit --slot homolog --query "[?starts_with(name, 'DatabaseBackups__')].name" -o tsv
```

A configuração pela tela requer:

| Nome da variável | Valor esperado |
|---|---|
| `DatabaseBackups__ActiveEncryptionKeyId` | ID da chave ativa, por exemplo `KEY_01` |
| `DatabaseBackups__EncryptionKeys__KEY_01` | Chave AES de 32 bytes em Base64, ou referência Key Vault para ela |
| `DatabaseBackups__AllowedHosts` | Hostname(s) Azure PostgreSQL autorizados, separados por vírgula |

Se **ainda não existir uma chave e não houver cadastros cifrados que dependam de outra**, gere uma no seu Windows e copie para a área de transferência:

```powershell
$backupKeyBytes = New-Object byte[] 32
$backupKeyGenerator = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$backupKeyGenerator.GetBytes($backupKeyBytes)
[Convert]::ToBase64String($backupKeyBytes) | Set-Clipboard
$backupKeyGenerator.Dispose()
[Array]::Clear($backupKeyBytes, 0, $backupKeyBytes.Length)
```

No portal Azure, cole o conteúdo como valor de `DatabaseBackups__EncryptionKeys__KEY_01`, configure o ID ativo `KEY_01` e marque as configurações como específicas do slot. Guarde a chave conforme o processo de segredos da empresa, fora do banco. Não a envie pelo chat nem gere outra a cada deploy.

AllowedHosts precisa corresponder ao servidor cadastrado. Informe apenas o hostname, por exemplo `postgres-server-sas01.postgres.database.azure.com` se esse for o servidor confirmado para o teste; não use protocolo, porta ou string de conexão no campo Servidor. A conexão usa porta 5432, TLS com validação completa de certificado/hostname e conta PostgreSQL autorizada a exportar os objetos necessários. A rede/firewall do PostgreSQL também precisa permitir a origem da aplicação. Não abra o servidor indiscriminadamente para resolver uma falha de conexão.

### 6. Habilitar e validar com um banco pequeno

Depois de conferir instância única, ferramentas, certificados, chave, rede e cadastro de teste:

```powershell
az webapp config appsettings set --resource-group sga --name sga-audit --slot homolog --slot-settings DatabaseBackups__Enabled=true -o none
```

A alteração pode reiniciar a aplicação. O startup prepara novamente as ferramentas se necessário. A tela atualiza a cada 15 segundos e libera Gerar backup quando o executor está pronto.

Como administrador, entre em **Gestão de Backups → Bancos sob demanda**, cadastre um banco pequeno com senha pela tela e justificativa, solicite e aguarde Disponível. Clique em Baixar e escolha o destino no computador. Em Chrome/Edge com a API de seleção de arquivo, a transferência é gravada por streaming. Navegadores sem esse recurso usam fallback em memória limitado a 256 MiB; arquivos maiores exigem um navegador compatível. Uma única transferência pela mesma tela é permitida de cada vez.

No PowerShell local, confira o SHA-256 do arquivo baixado e compare com o exibido na solicitação:

```powershell
Get-FileHash -Path 'C:\caminho\SGA-identificador.backup' -Algorithm SHA256
```

Também valide uma restauração em **outro banco vazio de testes**, usando ferramentas PostgreSQL 16 compatíveis e credenciais com permissão de restaurar. Nunca selecione a base de origem como destino desse teste. A checagem do cabeçalho PGDMP e do hash não substitui uma restauração real. O dump é lógico, usa `--no-owner --no-acl` e não inclui papéis globais, configurações do servidor ou chaves de criptografia guardadas no ambiente.

Com uma conta comum, teste: sem liberação por banco, somente solicitar, somente baixar e ambas as permissões. A conta comum não deve obter senha, string de conexão ou configuração administrativa. A liberação do módulo Backups, sozinha, não libera bancos individuais.

Confira os eventos REQUEST/START/COMPLETE/DOWNLOAD/EXPIRE_DATABASE_BACKUP e eventuais FAIL_DATABASE_BACKUP. Para o teste de expiração, o mínimo configurável é 1 hora. Para simular perda de arquivo em homologação, use uma cópia de teste dispensável: o sistema deve indicar indisponibilidade e permitir nova solicitação após o intervalo de proteção de cinco minutos por banco.

## Desabilitar / retorno ao processo anterior

Para parar novas gerações:

```powershell
az webapp config appsettings set --resource-group sga --name sga-audit --slot homolog --slot-settings DatabaseBackups__Enabled=false -o none
```

No modo Temporary, o worker continua cuidando da expiração/limpeza mesmo com geração desabilitada. Downloads já autorizados e ainda válidos continuam possíveis. Se houver erro na inicialização personalizada ou for necessário republicar um ZIP antigo sem esses scripts, configure antes o comando direto da API:

```powershell
az webapp config set --resource-group sga --name sga-audit --slot homolog --startup-file 'dotnet /home/site/wwwroot/SGA.Api.dll' -o none
```

Isso restaura a partida direta da API; o executor permanece desabilitado até a preparação das ferramentas ser retomada.

## Evidências da preparação

- Build .NET 10 e frontend UI5 executados.
- 89 verificações de processo controlado, limpeza, privacidade, limites, cancelamento, criptografia e download HTTP com autorização simulada/EF InMemory. Não houve conexão a um PostgreSQL Azure nem geração de um dump real nesses testes.
- 13 verificações do controller com streams, seletor de arquivo, cancelamento, erro de gravação, fallback e bloqueio de transferências simultâneas.
- Scripts shell validados por sintaxe. A instalação automática de pacotes e a configuração de startup ainda devem ser verificadas na sua instância Azure.
- Sem alterações nas entidades ou mapeamentos EF, portanto sem nova migration.

Referências técnicas: [armazenamento do App Service](https://github.com/projectkudu/kudu/wiki/Understanding-the-Azure-App-Service-file-system), [startup do App Service via CLI](https://learn.microsoft.com/cli/azure/webapp/config), [cliente PostgreSQL 16 para Ubuntu 24.04](https://packages.ubuntu.com/noble/postgresql-client-16), [TLS e certificados libpq](https://www.postgresql.org/docs/16/libpq-connect.html).
