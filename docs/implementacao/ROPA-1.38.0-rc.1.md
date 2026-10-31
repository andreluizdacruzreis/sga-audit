# SGA 1.38.0-rc.1 — Implementação inicial LGPD / ROPA

**Situação:** pacote de código-fonte para revisão e compilação; **não publicado na Azure**.

## Integração realizada

- `SGA.Domain`: `RopaActivity`, `RopaHistory`.
- `SGA.Infrastructure`: configuração EF Core para `ropa_activities` / `ropa_history` e DbSets.
- Migration incremental `20261031150000_AddRopaPrivacy` com sequência de códigos e coluna `Privacy` na concessão de módulos.
- `SGA.Api`: `GET/POST/PUT /api/v1/privacy/ropa`, listagem paginada, detalhes, envio, aprovação/devolução, desativação, histórico, exportação CSV.
- `LoginModuleAccess`: novo módulo `Privacy`, atribuído por administrador geral na tela de permissões.
- SAP UI5: rota `#/privacy/ropa`, item lateral e tela de inventário.
- Versão atualizada para `1.38.0-rc.1` nos metadados da API/frontend.
- Testes de regras legais e da transformação de categorias da interface, integrados aos workflows `backend-ci` e `frontend-ci`.

## Segurança / restrições de acesso

1. A API requer JWT autenticado e permissão de módulo `Privacy` (ou role `SGA.Admin`).
2. Não administradores visualizam somente atividades em que sejam **responsáveis** ou **revisores**, e editam apenas as próprias atividades. O departamento de um novo cadastro não pode ser trocado por não administradores.
3. **Aprovação e desativação** são reservadas a `SGA.Admin` **diferente do criador do cadastro**; isso é segregação técnica preliminar, não aprovação jurídica automática.
4. Para editar ou transicionar estados, `If-Match` deve conter o valor `revision` recebido no último GET, que também é retornado como header `ETag`; divergência retorna `409`.
5. O histórico de decisões guarda JSON e SHA-256. A trilha geral registra apenas a operação e identificador, **sem payload de dados de titulares**.
6. Exporte somente registros com status `APPROVED` e somente com `SGA.Admin`. Não existe armazenamento de arquivo CSV em banco nem storage.
7. O campo de categorias recebe apenas **categorias genéricas**, nunca dados de pessoas específicas. A UI alerta contra CPF, prontuários, senhas e nomes reais de titulares. A prevenção automática integral de PII ainda é trabalho posterior.
8. Dados sensíveis exigem hipótese do artigo 11. Dados comuns exigem hipótese do artigo 7º. Não se substitui análise da base legal pelo jurídico/DPO.
9. Menores e transferências internacionais exigem justificativas específicas antes da revisão.

## Status e decisões

`DRAFT` → `IN_REVIEW` → `APPROVED` ou `DRAFT` (devolução). Atividade pode ser desativada por administrador com justificativa. Editar versão aprovada cria novo rascunho; o snapshot aprovado anterior permanece recuperável. O número de versão aprovada aumenta a cada aprovação.

Histórico detalhado: `GET /api/v1/privacy/ropa/{id}/history/{historyId}`.

## Comandos de verificação — PowerShell, sem deploy

```powershell
cd C:\projetos\SGA_LGPD

dotnet restore .\backend\SGA.slnx
dotnet build .\backend\SGA.slnx -c Release --no-restore
dotnet run --project .\tests\RopaChecks\RopaChecks.csproj -c Release
node .\tests\RopaChecks\frontend.cjs

cd .\frontend
npm ci
npm run build
cd ..

gitleaks dir . --redact --no-banner
git diff --check
```

Depois de validar localmente, adicionar arquivos do código e testes com `git add`, criar commit na `feature/lgpd-ropa`, fazer `git push` e confirmar ambas as pipelines no GitHub Actions.

## Homologação e banco

**NÃO executar `dotnet ef database update`, scripts SQL ou deploy de produção como parte desta entrega.**

A migration cria novos objetos e adiciona `Privacy` em `sga.auth_module_access`. Antes de aplicá-la em ambiente de testes/homologação, realizar backup recuperável, confirmar versão aplicada, revisar o SQL gerado, aprovar GMUD e estabelecer rollback. A reversão da migration apagará as tabelas ROPA, portanto **não executar Down com dados úteis sem exportação/backup previamente testado**.

Após implantação em homologação, conceder `Privacy` via tela **Módulos por Usuário** para contas de teste e efetuar testes com duas contas distintas (autor e administrador revisor).

## Lacunas conhecidas — não tratar como MVP integralmente homologado

- Implementar permissões granuladas por ação (`View/Edit/Review/Approve/Export`) e escopo por unidade; esta fase usa `Privacy` para módulo e papel `SGA.Admin` para aprovação/exportação.
- Parametrizar periodicidade da revisão; 12 meses é sugestão inicial, não exigência legal geral.
- Relatório PDF, LIA, RIPD, DSAR, portal do titular e consentimento permanecem fora desta fase.
- A tela tem seleção de departamento/aplicação e categorias; UX de revisão, histórico navegável, listas de papéis e compartilhamentos estruturados ainda devem evoluir.
- Testes de integração real (HTTP+JWT+PostgreSQL), migrations/rollback e segurança de dados precisam ser executados em banco isolado.
- O snapshot EF foi atualizado manualmente para acompanhar a migration. Após `dotnet build`, conferir eventual drift com ferramentas EF em ambiente local controlado.
- O pacote foi analisado estaticamente neste ambiente; compilação .NET não foi executada aqui por indisponibilidade do SDK.
