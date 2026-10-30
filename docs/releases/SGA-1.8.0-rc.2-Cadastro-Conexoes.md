# SGA — Sistema de Gestão e Auditoria · 1.8.0-rc.2

## Novo formulário de conexão

Gestão de Backups → Bancos sob demanda → Cadastrar banco / Editar.

| Campo | Exemplo |
|---|---|
| Sistema / cliente | SGA |
| Ambiente | Produção ou Homologação, conforme o banco real |
| Servidor | postgres-server-sas01.postgres.database.azure.com |
| Porta | 5432 |
| Nome do banco de dados | SGA-PROD |
| Usuário do banco | Conta PostgreSQL autorizada a exportar o banco |
| Senha do banco | Informada apenas na gravação ou substituição |
| Justificativa | Finalidade do cadastro ou alteração |

**Não cole mais a string de conexão em nenhum campo.** O backend monta a conexão com os valores separados. O campo Nome do banco aceita nomes usuais com hífen, como SGA-PROD; a restrição antiga de identificador da referência não se aplica a esse nome.

Somente SGA.Admin pode cadastrar, consultar os metadados de configuração e alterar conexões. Operadores de Backups recebem apenas a identificação do sistema/ambiente e as ações autorizadas. Ter acesso a Backups não libera automaticamente todos os bancos. As permissões por banco de Solicitar e Baixar continuam independentes.

Ao editar, a senha **nunca é devolvida à tela**. Campo vazio mantém a senha já protegida; campo preenchido substitui. Cadastros antigos por referência continuam funcionando como antes e são preservados pela migration. Para converter um cadastro antigo ao formulário, informe todos os dados e a senha uma vez. A referência antiga fica sem uso após salvar a conversão.

## 1. Aplicar localmente

Pare API/frontend e extraia o ZIP na raiz `C:\projetos\SGA_Corporativo`, substituindo os arquivos completos. Este pacote atualiza a versão 1.8.0-rc.1 que você já instalou.

```powershell
cd C:\projetos\SGA_Corporativo\backend
dotnet build src/SGA.Api/SGA.Api.csproj
dotnet ef database update --project src/SGA.Infrastructure --startup-project src/SGA.Api
```

Use a conexão **local do SGA** nesses comandos. Não altere `ConnectionStrings__SgaDb` para apontar ao banco que será exportado.

A migration `AddDatabaseBackupCredentials` já está incluída, com designer e snapshot. **Não execute migrations add.** Ela adiciona servidor, porta (padrão 5432), banco, usuário e conexão criptografada ao cadastro existente. Não apaga registros, permissões, arquivos ou histórico. O snapshot parte da entrega anterior e preserva suas migrations.

## 2. Configurar a proteção das credenciais — uma vez

Para guardar senhas cadastradas pela tela, a API precisa de uma chave externa ao banco. O script abaixo cria uma chave aleatória de 32 bytes em **.NET User Secrets do perfil local**, fora do repositório. Ele não mostra a chave e preserva uma configuração válida existente ao ser executado novamente.

```powershell
cd C:\projetos\SGA_Corporativo
powershell -ExecutionPolicy Bypass -File .\scripts\Initialize-BackupCredentialKey.ps1
```

O script é destinado ao ambiente **Development** local. O .NET carrega User Secrets em Development; mantenha o ambiente local habitual ao iniciar a API. Chaves locais ficam protegidas pelo acesso ao perfil do usuário, não por criptografia própria do User Secrets. Não apague esse perfil/arquivo de segredos sem preservar a chave em local seguro. Não inclua as chaves em ZIP, Git, prints ou mensagens.

Configure também a lista de servidores permitidos, mantendo todos os nomes já necessários, separados por vírgula. Exemplo com o servidor mostrado na tela:

```powershell
cd C:\projetos\SGA_Corporativo\backend
dotnet user-secrets set 'DatabaseBackups:AllowedHosts' 'postgres-server-sas01.postgres.database.azure.com' --project src/SGA.Api
```

Se existir `DatabaseBackups__AllowedHosts` nas variáveis de ambiente, ela tem precedência; mantenha as duas configurações coerentes ou utilize apenas a configuração desejada.

Reinicie a API e o frontend, pressione Ctrl+F5 e confira **1.8.0-rc.2**. Edite o cadastro SGA já criado e preencha os campos. A senha não aparecerá novamente ao reabrir.

O cadastro pode ser testado com o executor ainda desabilitado. Para gerar um arquivo real, continuam necessários `pg_dump`, certificados CA, pasta privada / Blob, rede/firewall e conta PostgreSQL com leitura adequada. Os parâmetros de executor/limites descritos no guia da rc.1 permanecem válidos; a configuração **por conexão de ambiente** desse guia é substituída pelo novo formulário para os cadastros convertidos. A mudança de tela não instala o pg_dump nem habilita o executor automaticamente.

## 3. Proteção e operação

- A conexão completa é armazenada como ciphertext autenticado **AES-256-GCM**, nonce aleatório de 12 bytes e tag de 16 bytes. A chave fica fora do banco. Cada envelope está vinculado ao identificador do cadastro para recusar cópia do ciphertext para outro registro.
- Nem a senha, nem a string completa, nem o ciphertext são devolvidos pelos endpoints de configuração. A senha digitada é enviada somente na requisição autenticada de gravação. Em homologação/produção use HTTPS.
- Logs e auditoria registram a mudança e o operador sem copiar os dados da conexão. O executor usa a conexão em memória, sem colocá-la na linha de comando do pg_dump.
- Servidor deve ser um hostname Azure `*.postgres.database.azure.com` autorizado em AllowedHosts, com porta 5432 e TLS VerifyFull. Não informe `Host=`, `https://`, caminho ou porta junto do hostname. Campos separados são validados antes da gravação.
- Uma edição em banco com pedido na fila/em execução continua bloqueada para preservar a configuração da operação em andamento.
- O download de um banco continua contendo seus dados e metadados. A proteção da credencial de exportação não faz anonimização do conteúdo do banco.

## 4. Azure — chave no Key Vault

A partir desta versão, a proposta para conexões cadastradas pela tela é **chave de criptografia no Key Vault + conexão criptografada no banco SGA**. Não é necessário criar uma variável de conexão para cada novo banco cadastrado pela tela.

Configure no ambiente da API:

| Configuração | Conteúdo |
|---|---|
| DatabaseBackups__ActiveEncryptionKeyId | KEY_01 |
| DatabaseBackups__EncryptionKeys__KEY_01 | Referência do App Service a um segredo do Key Vault contendo a chave Base64 de 32 bytes |
| DatabaseBackups__AllowedHosts | Hostnames completos autorizados, separados por vírgulas |

A identidade gerenciada do App Service precisa ler o segredo. As demais configurações de executor/Blob/certificados continuam sendo as da rc.1. O SQL completo idempotente atualizado está em `docs/releases/SGA-1.8.0-rc.2-Azure.sql`; não execute agora no banco errado nem faça deploy antes dos testes locais combinados.

A chave deve persistir entre reinícios/deploys e ser a mesma em todas as instâncias que usam aqueles registros criptografados. Se copiar a base contendo as conexões para outro ambiente, elas exigirão a chave correspondente ou recadastro explícito das senhas. Preserve a chave separadamente dos backups do banco e controle o acesso a ela.

**Rotação:** o formato guarda o identificador da chave usada. Para mudar para KEY_02, adicione a nova chave, altere ActiveEncryptionKeyId e mantenha KEY_01 enquanto houver registros antigos. Novas gravações usam KEY_02. Editar/salvar um cadastro com senha vazia decifra com a chave antiga e regrava com a ativa. A migração em lote de chaves não está automatizada nesta entrega. Não remova uma chave antiga sem regravar/verificar todos os registros e planejar a recuperação dos backups anteriores. Perder uma chave exige restaurá-la ou informar novamente as senhas dos bancos.

## 5. Roteiro de teste

1. Administrador abre o cadastro antigo SGA, informa servidor, porta, banco, usuário e senha. Salva com justificativa.
2. Reabre: dados de conexão visíveis somente ao administrador e campo de senha vazio, com indicação de senha configurada.
3. Altera apenas nome/justificativa e deixa a senha vazia: a senha permanece.
4. Informa nova senha: a anterior é substituída sem ser exibida.
5. Ana com permissão no banco pode solicitar/baixar conforme a liberação, mas não acessar a configuração nem alterá-la por chamada direta à API.
6. Configure o executor e valide geração/download contra homologação, seguido de restauração em destino isolado.
7. Confira a auditoria: identificação da mudança, sem senha/string/ciphertext.

## Verificação realizada

Build .NET sem avisos/erros, build UI5, testes do formulário e testes automatizados de criptografia, integridade, troca de chave, preservação/substituição de senha e autorização HTTP. As políticas HTTP foram exercitadas em servidor de teste com autenticação simulada e armazenamento EF em memória; os testes do gerador usam um pg_dump simulado. Não foram usados seus bancos ou credenciais. Aplicação da migration em PostgreSQL real, teste visual no navegador e teste completo com Flexible Server/Key Vault/Blob continuam pendentes no seu ambiente. O script PowerShell foi revisado, mas não executado em Windows aqui.

Referências oficiais:
- AES-GCM .NET: https://learn.microsoft.com/dotnet/api/system.security.cryptography.aesgcm.encrypt
- Key Vault no App Service: https://learn.microsoft.com/azure/app-service/app-service-key-vault-references
