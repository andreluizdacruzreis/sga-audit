# SGA 1.39.0-rc.1 — Painel de Conformidade LGPD/ROPA

## Escopo

Entrega funcional sobre a base ROPA 1.38.0-rc.1, incorporando também o layout responsivo da 1.38.1-rc.1.

- Novo painel em **Governança e Segurança → Painel de Conformidade LGPD**, rota `#/privacy/dashboard`.
- API somente leitura `GET /api/v1/privacy/ropa/dashboard`, exige autorização `PrivacyModule` (admin ou claim de módulo).
- Agregação restrita ao mesmo escopo de leitura da listagem: administradores veem todas as operações; demais usuários veem somente operações que possuam como responsável ou revisor.
- Indicadores: operações ativas, aprovadas, rascunhos, aguardando revisão, dados sensíveis, revisões vencidas, revisões próximas (30 dias), revisões sem data, retenção/descarte sem documentação, base legal não informada, transferências internacionais, envolvimento de menores, total geral e desativadas.
- Tabela de 15 pendências priorizadas; tabela com até dez operações declaradas como sensíveis. Ambas levam ao inventário por código, dentro do escopo do usuário.
- Proporção de aprovados calculada sobre operações ativas. **Não é índice de conformidade jurídica.**
- Não persiste novos dados e não cria nem executa migration.

## Limitações deliberadas

1. `RetentionRule` e `DisposalMethod` são textos livres; **não existe data calculável de vencimento de descarte**. O indicador `retentionMissing` aponta campos não documentados, não prazo vencido.
2. `NextReviewDueAt` é prazo da **revisão do registro**, diferente do prazo de retenção de dados. Vencido = data anterior ao instante UTC de consulta. Próximos 30 dias = data entre agora e agora + 30 dias.
3. O painel considera apenas operações não desativadas nos indicadores operacionais. Desativadas são contadas separadamente.
4. Os números são atualizados sob demanda e não possuem tendências históricas. Evita extrapolações e não é parecer do DPO/jurídico.
5. Categorias sensíveis são detectadas a partir de `DataCategoriesJson` (campos `sensitive: true`), sem expor categorias ou dados reais na resposta.
6. O botão Abrir direciona à pesquisa por código no inventário, onde é aplicado novamente o controle de acesso. Não concede privilégios novos.
7. Resultados das tabelas são limitados; **contadores somam todo o escopo autorizado**.

## Arquivos e compatibilidade

O pacote incremental contém os arquivos de ajuste visual ROPA 1.38.1 e os arquivos novos/modificados do painel 1.39.0. Aplicar na raiz `C:\projetos\SGA_LGPD`, preservando o projeto existente. Não usar sobre a pasta `SGA_Corporativo_Limpo`, pois aquela branch não inclui a base LGPD/ROPA.

### Testes locais obrigatórios antes de homologação

```powershell
cd C:\projetos\SGA_LGPD
dotnet build .\backend\SGA.slnx -c Release
dotnet run --project .\tests\RopaChecks\RopaChecks.csproj -c Release
node .\tests\RopaChecks\frontend.cjs
cd .\frontend
npm ci
npm run build
```

### Publicação manual (sem GitHub Actions)

Depois de validar os testes e confirmar que o slot `homolog` usa conexão de homologação isolada, executar:

```powershell
cd C:\projetos\SGA_LGPD
.\scripts\Publish-Azure.ps1 -AppName sga-audit -ResourceGroup sga -Slot homolog
```

O script **somente gera o ZIP** e exibe o comando `az webapp deploy` contendo o caminho real. Revisar e executar esse comando manualmente somente após confirmar o backup/rollback do ambiente.

**Nenhuma alteração de banco nesta versão.** Não repetir a migration LGPD se já foi aplicada em 1.38.0.

## Validação de aceite

- Admin com `Privacy` vê indicadores do escopo organizacional e consegue abrir operações.
- Usuário com módulo `Privacy` vê apenas operações das quais é responsável/revisor; sem módulo recebe 403 da API e não vê o menu.
- Cadastro de dado sensível aparece no contador, sem mostrar dados de titulares.
- Registro aprovado com revisão anterior a hoje aparece em `Revisões vencidas`; próximo a vencer entra na faixa de 30 dias.
- Registro sem retenção/descarte documentado aparece na contagem de documentação pendente.
- Registro desativado não aumenta os indicadores de operações ativas.
- Ao falhar a consulta, o painel informa erro e limpa os indicadores previamente carregados.
- Navegação para inventário filtra pelo código, mas não ignora permissões.
- Tela responsiva em desktop/tablet/celular; sem regressão no cadastro 1.38.0.
