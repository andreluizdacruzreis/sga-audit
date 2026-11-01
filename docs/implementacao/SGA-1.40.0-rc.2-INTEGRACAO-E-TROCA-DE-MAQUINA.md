# SGA 1.40.0-rc.2 — Integração do ROPA e planos de ação

## Escopo do patch
- Base: **SGA 1.39.1-rc.1 validada em homologação**.
- Preserva `Cadastrar tratamento`, `Cadastrar primeiro tratamento`, a correção de namespaces do XML ROPA e a tela vazia orientativa.
- Adiciona menu `Planos de Ação LGPD`, rota `#/privacy/actions`, ligação contextual `Criar plano` nas pendências do painel.
- API de planos, vínculos, trilha de auditoria, regras de segregação de funções e migration incremental `20261031220000_AddLgpdActionPlans`.
- Versão de API, frontend e metadados: **1.40.0-rc.2**.
- Evidências são apenas **links HTTPS sem parâmetros de acesso**; não armazenar dados pessoais individuais no plano.

## Implantação manual, com validação
1. Trabalhar numa cópia local da versão **1.39.1-rc.1** e fazer backup dos arquivos substituídos. Se os arquivos já forem 1.40, **não sobrescrever automaticamente**.
2. Extrair o pacote na raiz `C:\projetos\SGA_LGPD`. O patch contém somente arquivos alterados ou novos.
3. Rodar, a partir da raiz:

```powershell
dotnet restore .\backend\SGA.slnx
dotnet build .\backend\SGA.slnx -c Release --no-restore
dotnet run --project .\tests\RopaChecks\RopaChecks.csproj -c Release
dotnet run --project .\tests\LgpdActionChecks\LgpdActionChecks.csproj -c Release
node .\tests\RopaChecks\rota_e_xml_1391.cjs
node .\tests\LgpdActionChecks\frontend.cjs
node .\tests\LgpdActionChecks\regressao_1391_1402.cjs
cd .\frontend
npm ci
npm run build
```

4. **Antes de deploy**: identificar conexão de banco do **slot homolog** e garantir que não aponta para produção. Verificar histórico em `public."__EFMigrationsHistory"` e backup recuperável. Revisar SQL gerado com EF Core para a migration 1.40 (a 1.39.1 não tem migration). Nunca executar no banco de produção sem GMUD.
5. Aplicar migration apenas em banco de homologação, com revisão/backup, testar permissões e trilha de auditoria. Publicar a API/UI pelo script existente `scripts/Publish-Azure.ps1` apenas no slot `homolog`.
6. Em caso de regressão, fazer rollback do **ZIP da aplicação**. Não executar `Down()` da migration automaticamente, pois isso exclui dados do módulo.

## Git ao final do dia / mudança de computador
- **Não enviar ao Git neste momento.** Ao terminar as tarefas, consolidar as alterações locais e fazer uma verificação de arquivos necessários antes do commit.
- Incluir código-fonte `backend/`, `frontend/`, testes, migrations, arquivos `.slnx`, `.csproj`, `package.json`, `package-lock.json`, scripts de publicação, documentos e `release.json`.
- Excluir do Git: `.env`, strings de conexão, senhas, `appsettings.Production.json` com credenciais, `bin/`, `obj/`, `node_modules/`, backups SQL/dump, artefatos ZIP, arquivos de publish e logs.
- Verificar `git status --short`, `git status --ignored --short`, `git diff --check`, `git diff --cached --check`, e executar `gitleaks` sobre **arquivos versionados** antes do push. `git status` limpo **não prova** que arquivos essenciais ignorados estejam no Git.
- Após o push ao final do dia, validar a branch e o commit remoto, e testar um clone independente (restore + build + npm ci + npm run build), para certificar-se de que a nova máquina terá todos os fontes.
- O Git NÃO substitui exportação segura do banco PostgreSQL, variáveis da Azure, credenciais, certificados e configurações locais. Guardar isso separadamente em cofre/backup seguro.
- Na máquina nova, clonar o repositório privado, fazer checkout da branch de trabalho, instalar .NET 10, Node.js 22, Git, Azure CLI e ferramentas necessárias; restaurar configurações secretas **por cofre**, jamais com commit.

## Limitações da validação de preparação
- Sintaxe e integração estática de UI5 podem ser testadas aqui; **compilação .NET, execução de migrations e testes reais contra banco/Azure devem ocorrer no Windows do desenvolvedor**.
