# SGA 1.41.0-rc.1 — Gestão de Riscos de Privacidade e minuta RIPD

## Escopo

- Avaliações associadas ao inventário ROPA, com possibilidade de vincular plano de ação do mesmo tratamento.
- Matriz 5×5 para risco inerente e residual, com escalas de 1 a 5 e critérios provisórios: baixo 1–4, moderado 5–9, alto 10–14, crítico 15–25. **Submeter as faixas e seus conceitos à aprovação de governança antes de utilizar em decisões corporativas.**
- Campos para ameaça, danos potenciais aos titulares, controles, mitigação e fundamentação da avaliação sobre RIPD.
- Workflow rascunho → revisão independente → aprovado ou devolvido; `If-Match`/revisão para concorrência, trilha de eventos com hash do estado.
- Acesso controlado pela política `PrivacyModule`, escopo de ROPA e perfil; lista limitada e paginada.
- Exportação de **minuta** de RIPD em PDF sob demanda, sem salvar os bytes no banco ou Blob. Registra em auditoria a emissão e hash SHA-256 do PDF.
- Não é RIPD legalmente finalizado, não automatiza obrigação legal e não representa assinatura/aprovação do documento.
- Não registrar informações identificáveis de titulares nos campos livres.

## Atualização do banco

Migration: `20261101153000_AddPrivacyRiskAssessments.cs`.

**Antes de executar:** confirmar banco exclusivo de homologação, backup recuperável e aplicação prévia de `20261031220000_AddLgpdActionPlans`. Conferir o histórico em `public."__EFMigrationsHistory"`.

Gerar o SQL idempotente e **revisar**:

```powershell
cd C:\projetos\SGA_LGPD
dotnet ef migrations script --idempotent `
  --project .\backend\src\SGA.Infrastructure `
  --startup-project .\backend\src\SGA.Api `
  --context SgaDbContext `
  --output .\SGA_1.41_Migrations_Homolog.sql
```

Não executar no PostgreSQL de produção. Não rodar o script caso haja tabelas parcialmente criadas ou histórico inconsistente.

## Testes

```powershell
dotnet build .\backend\SGA.slnx -c Release
dotnet run --project .\tests\PrivacyRiskChecks\PrivacyRiskChecks.csproj -c Release
node .\tests\PrivacyRiskChecks\frontend.cjs
cd .\frontend; npm ci; npm run build
```

Testes manuais: ROPA fora do escopo, usuário sem Privacy, criação, revisão concorrente, aprovação pelo próprio autor bloqueada, plano de ação de outro ROPA bloqueado, critérios de classificação, emissão RIPD com e sem riscos, inexistência de armazenamento do PDF, auditoria e relatório restrito por ROPA.

## Publicação

Manual pelo `scripts/Publish-Azure.ps1`, no slot `homolog`, após migração e backups validados. Não fazer push ao Git antes do fechamento do expediente, conforme rotina definida. Na migração para nova máquina, enviar fontes/migrations/testes/scripts/release, **não** segredos, ZIPs, dumps, `node_modules`, `bin` ou `obj`.

## Limitações da primeira fase

A versão 1.41 entrega a base de avaliação e minuta RIPD por operação ROPA; não implementa assinatura digital, parecer jurídico estruturado, aprovação formal de RIPD, avaliação detalhada de terceiros nem retenção programática. Estes itens devem integrar uma evolução posterior, com critérios aprovados.
