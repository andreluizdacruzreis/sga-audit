# SGA — Sistema de Gestão e Auditoria
## 1.2.0-rc.2 — Evidências de backups (local)

Este complemento requer a versão 1.2.0-rc.1 já instalada e a migration AddBackupManagement aplicada. Extraia o ZIP na raiz C:\projetos\SGA_Corporativo, substituindo os arquivos. Migrations e snapshot existentes não são sobrescritos.

1. Pare a API e o frontend locais.
2. Extraia o pacote na raiz do projeto.
3. No PowerShell, execute:

```powershell
cd C:\projetos\SGA_Corporativo\backend
dotnet build
dotnet ef migrations add AddBackupEvidence --project src/SGA.Infrastructure --startup-project src/SGA.Api --output-dir Persistence/Migrations
```

Confira a migration antes de aplicar. Ela deve criar somente a tabela sga.backup_evidence, com dois vínculos opcionais (execução ou teste, exclusivamente um), índices de hash por registro e restrições de formato/tamanho. Não deve remover nem alterar tabelas anteriores. Se AddBackupManagement ainda aparecer como alteração nova, pare: a versão anterior precisa estar aplicada e o snapshot correto preservado.

Após a revisão, com a conexão apontando para o PostgreSQL LOCAL:

```powershell
dotnet ef database update --project src/SGA.Infrastructure --startup-project src/SGA.Api
$env:ASPNETCORE_ENVIRONMENT="Development"
dotnet run --project src/SGA.Api --urls "http://localhost:5080"
```

Em outro terminal, na pasta frontend, execute npm start. Atualize o navegador e confirme 1.2.0-rc.2 na tela. A publicação na Azure permanece para a etapa combinada.

## Fluxo de teste

- Backups → Rotinas → Histórico → Arquivos de evidência de uma execução.
- Escolha um PDF, PNG/JPG, TXT/LOG ou CSV, descreva o que comprova e anexe.
- Confira nome original, descrição, autor, data e SHA-256. Baixe e abra o arquivo.
- Tente anexar novamente o mesmo conteúdo: deve ser recusado enquanto houver anexo válido igual naquele registro.
- Invalide o anexo com justificativa. Ele deve continuar visível e disponível para download, marcado como invalidado, com autor e data da invalidação.
- Faça o mesmo em um teste de restauração. Os anexos de execução e teste são independentes.
- Registros de execução/teste invalidados permitem consultar arquivos anteriores, mas não receber novos arquivos.
- Com Ana, liberada somente para Backups, teste anexar e baixar. Com usuário sem Backups, confirme o bloqueio do módulo e das URLs da API.
- Na Auditoria, confira ATTACH_BACKUP_EVIDENCE, DOWNLOAD_BACKUP_EVIDENCE e VOID_BACKUP_EVIDENCE.

## Funcionamento

Arquivos ficam no PostgreSQL (bytea), com download autenticado pelo módulo Backups e sem URL pública. Cada registro comporta até 20 arquivos, 100 MiB no total e 10 MiB por arquivo. Invalidados também contam, pois permanecem preservados. PDFs têm limite de 100 páginas; imagens, 25 milhões de pixels. A aplicação valida o conteúdo conforme o formato e confere SHA-256 no download; isso não substitui antivírus, assinatura digital nem a verificação operacional da evidência. TXT/LOG/CSV aceitam UTF-8 ou UTF-16 com BOM.

Anexe evidências, não os próprios backups. Anexar ou invalidar um arquivo não muda o resultado declarado da execução/teste nem seus indicadores. Não há exclusão automática por retenção neste módulo. A proteção do banco, permissões administrativas, restauração e retenção da infraestrutura continuam necessárias.

## Validação do pacote

API compilada sem erros/avisos. Verificados validação de arquivos, preservação após invalidação, restrições do modelo, projeção de listagem sem conteúdo binário, políticas das oito rotas e fluxos do helper da interface com simulação. A integração real com PostgreSQL e navegador será confirmada pelos testes locais acima.
