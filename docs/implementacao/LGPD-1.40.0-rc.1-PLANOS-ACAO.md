# SGA 1.40.0-rc.2 — Planos de Ação LGPD (integração consolidada)

> Este guia foi atualizado para a versão 1.40.0-rc.2, baseada na 1.39.1-rc.1.
> Para a aplicação incremental e troca de máquina, consulte `SGA-1.40.0-rc.2-INTEGRACAO-E-TROCA-DE-MAQUINA.md`.

## Finalidade
Transformar pendências encontradas no inventário e no painel LGPD/ROPA em planos rastreáveis, com executor, prazo, evidência e validador distinto do responsável pela execução e do criador.

## Funcionalidades implementadas (primeira entrega)
- Vinculação obrigatória a operação ROPA, sem cadastro de dados pessoais de titulares.
- Cadastro, edição antes da validação, prioridades LOW/MEDIUM/HIGH/CRITICAL, prazo e responsável.
- Estados: OPEN → IN_PROGRESS → PENDING_VALIDATION → COMPLETED; devolução retorna para IN_PROGRESS.
- Referências de evidência por URL HTTPS e descrição, sem armazenar conteúdo binário, sem tokens/query strings nos links.
- Apenas o executor designado inicia a execução e envia para validação.
- Encerramento depende de relato de conclusão, ao menos uma evidência, avaliação por administrador ou validador designado e segregação de funções (avaliador não pode ser criador nem executor).
- Histórico de eventos em tabela separada, com hash SHA-256 de metadados do estado; alterações feitas pela API não removem eventos.
- Visibilidade por participante (criador, executor ou validador) ou SGA.Admin, sempre exigindo política PrivacyModule.
- Indicadores de ações abertas, em andamento, aguardando validação, concluídas, vencidas e críticas.
- Link “Criar plano” no painel LGPD, pré-selecionando a operação ROPA correspondente.

## Limitações explícitas
- O módulo não faz upload de anexos: armazena **somente links HTTPS** para documentos protegidos na plataforma documental da empresa. Não deve ser usado para armazenar credenciais, dados pessoais de titulares ou links com tokens de acesso.
- Ainda não há notificações por e-mail, SLA, cancelamento ou alteração do prazo após encaminhamento para revisão.
- Hash dos metadados permite comparação, mas **não garante imutabilidade contra administradores do banco de dados**. Auditoria completa exige retenção externa ou armazenamento com proteção contra alteração.
- Não equivale a validação jurídica de conformidade à LGPD.
- O painel não estima vencimento de retenção quando a política é apenas texto.

## Arquitetura
**API:** `/api/v1/privacy/actions` (PrivacyModule) — GET list, GET lookups, GET summary, GET detail, POST create, PUT update, POST start, POST evidence, POST submit, POST review, GET history. Todas as mutações dependentes da versão usam `If-Match` (revision GUID/ETag), transação e lock no PostgreSQL.

**Banco:** `sga.lgpd_action_plans`, `sga.lgpd_action_evidence`, `sga.lgpd_action_events`. Migration `20261031220000_AddLgpdActionPlans`, incremental em relação à migration `20261031150000_AddRopaPrivacy`.

**UI:** menu “Governança e Segurança → Planos de Ação LGPD”; rota `#/privacy/actions`; do painel ROPA botão “Criar plano” na lista de prioridades.

## Instalação e validação — apenas HOMOLOGAÇÃO
1. Preservar cópia recuperável da versão anterior e confirmar se o banco do slot homolog é realmente isolado da produção.
2. Aplicar o ZIP incremental na cópia local do código-fonte SGA 1.39.1-rc.1. Não publicar arquivos individualmente no App Service.
3. Compilar e executar testes:

```powershell
cd C:\projetos\SGA_LGPD
dotnet restore .\backend\SGA.slnx
dotnet build .\backend\SGA.slnx -c Release --no-restore
dotnet run --project .\tests\RopaChecks\RopaChecks.csproj -c Release
dotnet run --project .\tests\LgpdActionChecks\LgpdActionChecks.csproj -c Release
node .\tests\RopaChecks\frontend.cjs
node .\tests\LgpdActionChecks\frontend.cjs
cd .\frontend
npm ci
npm run build
```

4. Verificar se o snapshot do EF está sincronizado com as entidades (não deve haver alterações pendentes no modelo):

```powershell
dotnet ef migrations has-pending-model-changes `
  --project .\backend\src\SGA.Infrastructure `
  --startup-project .\backend\src\SGA.Api `
  --context SgaDbContext
```

Se aparecer divergência, interrompa o processo para corrigir o snapshot antes de gerar/aplicar SQL.

5. Gerar SQL de migration para revisão, **sem executá-lo automaticamente**:

```powershell
cd C:\projetos\SGA_LGPD
dotnet ef migrations script 20261031150000_AddRopaPrivacy 20261031220000_AddLgpdActionPlans `
  --project .\backend\src\SGA.Infrastructure `
  --startup-project .\backend\src\SGA.Api `
  --context SgaDbContext --idempotent `
  --output .\SGA_LGPD_1.40_Migration_Homolog.sql
```

6. Revisar o SQL, backup e `public."__EFMigrationsHistory"`; executar somente no banco correto de **homologação**. Checar presença das três tabelas. Migration é **necessária**, ao contrário da versão 1.39.
7. Gerar ZIP de publicação com `scripts/Publish-Azure.ps1` e publicar manualmente no slot `homolog` depois de verificar o conteúdo do ZIP. Nunca trocar o slot automaticamente para produção.
8. Validar conta de autor, conta de executor e conta distinta de validador. Confirmar que o executor não consegue aprovar e que aprovação sem evidência é rejeitada.

## Rollback
- Se a UI/API apresentar defeito, publicar o ZIP anterior no slot homolog.
- Evitar executar automaticamente o `Down()` da migration, pois ele **excluiria as três tabelas com seus registros e evidências**. Preservar as tabelas aditivas durante rollback da aplicação, até decisão formal da GMUD.
- Backup PostgreSQL anterior à atualização deve estar disponível e testado.

## Verificações realizadas pelo preparador
- XML das telas válido e manifest JSON parseado.
- Sintaxe JavaScript validada via `node --check`.
- Testes JavaScript do ROPA e de navegação dos planos passaram.
- **Compilação .NET, testes C# e build completo SAP UI5 não executados neste ambiente:** exigir confirmação no Windows antes de qualquer atualização do PostgreSQL ou Azure.
