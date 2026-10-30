# SGA — Sistema de Gestão e Auditoria | 1.9.0-rc.1

## Aplicar no projeto local

Este pacote é incremental sobre a versão 1.8.0-rc.2 já trabalhada localmente. Contém os arquivos completos alterados: não substitui a instalação inteira nem contém credenciais.

1. Pare API e frontend locais. Extraia o ZIP em `C:\projetos\SGA_Corporativo`, aceitando substituir os arquivos. Preserve suas configurações locais.
2. Abra PowerShell no backend. Utilize as configurações locais de Development já existentes (banco local e JWT).

```powershell
cd C:\projetos\SGA_Corporativo\backend
dotnet build
dotnet ef database update --project src/SGA.Infrastructure --startup-project src/SGA.Api
```

A migration `20261022125705_AddCompanyApplications` já está incluída, assim como seu Designer e o snapshot atualizado. **Não execute migrations add para esta entrega.** O update aplica as migrations pendentes no banco configurado naquele terminal. Confirme que está apontando para a base local.

Inicie API/frontend com a configuração e portas do seu ambiente já validado. Recarregue a interface com Ctrl+F5 e confira `Versão 1.9.0-rc.1`.

## Central de Aplicações — funcional

- Disponível para usuários autenticados, inclusive aqueles sem módulos administrativos; troca obrigatória de senha continua sendo exigida antes de acessar.
- Administração exclusiva de `SGA.Admin`: criar/editar, categoria, descrição, URL, responsável pelo suporte, ordem, destaque e ativo/inativo. A opção “Gerenciar e ver inativas” permite recuperar cadastros desativados.
- Cadastre os endereços reais do GLPI, Sankhya e demais aplicações. Nenhum endereço fictício é inserido automaticamente no banco.
- Informe URLs HTTPS permanentes, sem usuário, senha, tokens de acesso ou links temporários. O cadastro é um diretório corporativo visível aos funcionários, não um cofre de segredos.
- Busca por nome, categoria, descrição e responsável; filtro por categoria. Destaques vêm primeiro, seguidos pela ordem e nome.
- Funcionários recebem somente aplicações ativas; criação e atualização são protegidas também pela API. Não existe exclusão definitiva, preservando histórico.
- Alterações exigem justificativa e aparecem na auditoria como `CREATE_COMPANY_APPLICATION` e `UPDATE_COMPANY_APPLICATION`. Edições concorrentes retornam conflito e exigem atualizar a lista.
- Links abrem em nova aba, sem vínculo com a aba de origem. Cadastrar um link não cria usuário, não autentica e não libera permissões no sistema externo.
- Até 1.000 aplicações por consulta, com aviso caso o catálogo ultrapasse o limite.

### Teste rápido

1. Como administrador, cadastre GLPI e Sankhya com URLs reais, categorias e justificativa.
2. Busque e filtre. Edite um cadastro e confirme a auditoria.
3. Inative uma aplicação. Ela deve sumir da consulta pessoal e continuar disponível em “Gerenciar e ver inativas”. Reative.
4. Entre com uma conta comum, sem módulos: consulte e abra os links; botões administrativos não devem aparecer.

## Central de Deploys — somente apresentação

Disponível no menu Administração e no dashboard para administradores. Identificação explícita de protótipo, indicadores e histórico ilustrativos. A seleção de um ZIP consulta somente nome e tamanho; o arquivo não é enviado nem publicado. “Visualizar proposta” apresenta o fluxo planejado. O botão de publicação fica indisponível. Nenhuma configuração Azure, organização DevOps ou Docker é necessária para essa prévia. O processo real de publicação continua sendo o script existente.

## Apresentação visual

Login com identidade SGA, menu lateral escuro recolhível, cabeçalho com versão, dashboard com cards e indicadores reais disponíveis ao perfil, Central de Aplicações responsiva. O menu recolhe automaticamente ao selecionar uma opção em telas pequenas. O bootstrap declara português e habilita as expressões de vínculo usadas nas telas. Não foram inseridos indicadores fictícios no dashboard operacional.

## Azure — banco antes do código

A aplicação Azure deve receber todas as migrations pendentes do projeto, incluindo chamados e backups já desenvolvidos. O arquivo `docs/SGA-1.9.0-rc.1-Migrations-Azure.sql` foi gerado pelo EF Core, é idempotente e contém as 20 migrations até esta versão.

No pgAdmin conectado **ao banco usado pelo ambiente de destino**, consulte a tabela `public."__EFMigrationsHistory"`. Execute o SQL completo na base correta e confirme:

```sql
SELECT "MigrationId", "ProductVersion"
FROM public."__EFMigrationsHistory"
ORDER BY "MigrationId";
SELECT to_regclass('sga.company_applications');
```

Não remova linhas do histórico e não recrie migrations existentes. Slots podem compartilhar banco; confirme o destino antes de aplicar o SQL. Os novos cadastros locais não são transferidos pelo ZIP; faça o cadastro das aplicações também no banco Azure.

## Gerar o ZIP de publicação

Na raiz do projeto, utilize o publicador ZIP comum para .NET 10. O parâmetro Slot é opcional: omiti-lo mantém o destino principal `sga-audit`.

```powershell
cd C:\projetos\SGA_Corporativo
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\Publish-Azure.ps1 -AppName sga-audit -ResourceGroup sga -Slot homolog
```

O script compila API/interface, inclui recursos UI5, grava versão, build e data no pacote e só imprime o comando de deploy depois de concluir. Execute o **comando exato impresso**; o nome do ZIP muda em cada execução. O script não publica automaticamente nem altera o banco. Use o slot homolog existente para a primeira validação. Para publicar no site principal, gere com o mesmo comando sem `-Slot homolog`, depois de conferir o banco e as configurações do destino.

Para esta apresentação, mantenha desabilitado o executor de dumps PostgreSQL no destino:

```powershell
az webapp config appsettings set --resource-group sga --name sga-audit --slot homolog --slot-settings DatabaseBackups__Enabled=false -o none
```

Para o site principal, omita `--slot homolog`. A gestão manual de backups continua disponível; a geração/download automatizados de dumps Azure ainda precisam de validação e não devem ser apresentados como concluídos. Não use nesta etapa o roteiro anterior de contêiner/ACR.

Confira host e runtime sem exibir segredos:

```powershell
az webapp show --resource-group sga --name sga-audit --slot homolog --query defaultHostName -o tsv
az webapp config show --resource-group sga --name sga-audit --slot homolog --query linuxFxVersion -o tsv
```

Após publicar: abra o health já utilizado no projeto, acesse a interface, faça Ctrl+F5, confira `1.9.0-rc.1`, entre com administrador e usuário comum, valide Central de Aplicações, chamados, políticas, ciências e notebooks. No caso de falha de inicialização, consulte o log de startup antes de repetir o deploy.

## Validação desta entrega

- Backend compilado em .NET 10, sem erros e sem avisos.
- 29 verificações de URL, modelo e HTTP da Central de Aplicações: autenticação, administração, filtros de inativas, validação, persistência e auditoria. HTTP com autenticação substituída e EF InMemory; não substitui o teste PostgreSQL/Azure.
- Migration gerada a partir do modelo, script PostgreSQL idempotente e verificação sem alterações pendentes no snapshot. SQL não executado em uma base Azure nesta preparação.
- Frontend UI5 compilado; 15 verificações em navegador cobrem navegação, formulário, busca, usuário comum, nova aba sem vínculo de origem, protótipo sem upload e telas desktop/mobile, com respostas de teste. Os exemplos de GLPI/Sankhya dessas verificações não são gravados na aplicação.
- Testes backend reproduzíveis na raiz: `dotnet run --project tests/CompanyApplications/Tests.csproj`.

A publicação real e a validação com os dados do seu ambiente serão feitas pelos comandos acima; este pacote não declara deploy já realizado.
