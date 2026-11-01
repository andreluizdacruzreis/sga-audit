# SGA 1.40.1-rc.1 — Prazos e prioridades dos Planos LGPD

**Base obrigatória:** SGA 1.40.0-rc.2 (integrado à correção ROPA 1.39.1).
Este pacote contém somente arquivos novos ou modificados e não deve ser aplicado diretamente sobre a 1.39.x.

## Escopo
- Filtros no servidor: `status`, `priority`, `due=OVERDUE|NEXT_7|NEXT_30`, busca por título.
- O backend mantém autorização `PrivacyModule` e o escopo por usuário; filtros são aplicados após o escopo.
- Planos concluídos não entram nos alertas de vencimento. Faixas 7 e 30 dias partem do instante atual (UTC) e excluem vencidos.
- Painel de planos: cards Vencem em 7 dias/Vencem em 30 dias, atalhos de vencidos, prioridade e status em português, sinalização do prazo e ordenação do vencimento mais próximo.
- Nenhuma alteração no banco, migration, identidade, aprovações, upload de arquivos ou permissões.

## Segurança e privacidade
- Não enviamos dados de titulares, credenciais ou evidências no dashboard.
- O filtro de vencimento usa UTC, com prazo original `DueAt`, e pode divergir da data civil local em algumas horas; revisar regra de fuso se virar requisito.
- Não configuramos notificações por e-mail nem tarefas de background nesta versão.

## Validações locais antes da homologação
```powershell
cd C:\projetos\SGA_LGPD
dotnet build .\backend\SGA.slnx -c Release
dotnet run --project .\tests\LgpdActionChecks\LgpdActionChecks.csproj -c Release
dotnet run --project .\tests\LgpdDeadlineChecks\LgpdDeadlineChecks.csproj -c Release
node .\tests\LgpdActionChecks\frontend.cjs
node .\tests\LgpdDeadlineChecks\frontend.cjs
cd .\frontend
npm ci
npm run build
```

## Implantação
Usar o processo de ZIP local e script `scripts/Publish-Azure.ps1`, **somente no slot homolog**. Gerar um pacote completo com backend + UI5, verificar banco separado, preservar ponto de rollback e validar login/ROPA/Planos LGPD. Não requer query SQL.

## Testes de aceite
1. Listar planos com dados variados e confirmar ordem por vencimento.
2. Clicar em Ver vencidos e confirmar que nenhum plano COMPLETED aparece.
3. Aplicar prioridade CRITICAL e filtrar por NEXT_7 e validar contadores.
4. Usar Limpar filtros, navegar entre páginas e abrir um plano.
5. Confirmar isolamento do escopo com usuário não administrador.
6. Validar responsividade, tela vazia e menu do ROPA.

## Troca de máquina e fechamento do dia
Na confirmação de encerramento, checar `git status`, `git check-ignore`, gitleaks e commit/push do código, migrations, testes, lockfile, scripts e documentação. NÃO subir `.env`, segredos, backups de banco, artefatos, `node_modules`, `bin`, `obj` ou ZIPs. Fazer clone limpo numa segunda pasta e compilar antes de considerar o GitHub como cópia suficiente. Não confundir GitHub com backup dos dados do PostgreSQL.
