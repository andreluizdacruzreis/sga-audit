# Liberação de módulos por usuário — testes locais

## Instalar

Extraia na raiz C:\projetos\SGA_Corporativo, substituindo os arquivos completos. Pare a API local antes de compilar. Use os User Secrets locais, sem trocar a conexão para Azure.

Na pasta backend:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet build
dotnet ef migrations add AddLoginModuleAccess --project src/SGA.Infrastructure --startup-project src/SGA.Api --output-dir Persistence/Migrations
```

Envie a migration para revisão antes de aplicar. Deve criar apenas sga.auth_module_access (LoginId, Access, Notebooks, Audit, Revision, UpdatedAt, UpdatedBy), com PK em LoginId e FK restritiva para sga.auth_users. Não deve remover tabelas ou dados existentes.

Após revisão:

```powershell
dotnet ef database update --project src/SGA.Infrastructure --startup-project src/SGA.Api
dotnet run --project src/SGA.Api --urls "http://localhost:5080"
```

Frontend em outro terminal: pasta frontend, npm start. Ctrl+F5 no navegador.

## Regra nova

- Administrador geral (SGA.Admin) conserva todos os módulos e administra contas/senhas/liberações.
- Os demais usuários precisam de liberações explícitas. Usuários existentes SEM liberação terão apenas a tela inicial e troca da própria senha. Não há migração automática dos perfis antigos.
- SGA.User, SGA.AccessManager e SGA.Auditor antigos não concedem módulos por si mesmos. A edição antiga de perfis sai da interface e é substituída pela tela Módulos por usuário.
- Administração > Módulos por usuário: selecionar uma conta já criada, escolher zero ou mais módulos, informar justificativa e salvar. Há também atalho no detalhe do usuário para o administrador.
- Gestão de Acessos: cadastros de negócio, solicitações, aprovação/rejeição/provisionamento/revogação, revisões, exportação, acessos temporários e desligamentos. Operadores podem decidir todas as campanhas do módulo. Alterações de cadastros de administradores gerais ficam protegidas.
- Notebooks e Custódia: cadastro/edição de equipamentos, entrega, devolução, transferência e consulta de todos os históricos. Esta liberação é OPERACIONAL COMPLETA, não a consulta apenas própria da versão anterior.
- Auditoria: consulta completa da trilha e evidências. Os eventos são registros imutáveis de auditoria, sem função de edição.
- Login, senha e concessão de módulos continuam exclusivos do administrador geral. Quem opera Gestão de Acessos não ganha essa administração.
- Um usuário pode receber mais de um módulo. Zero módulos não desativa o login.
- Contas inativas continuam impedidas de entrar/operar pela validação existente.

## Segurança e atualização

A API valida o módulo em cada requisição autenticada, usando o banco. Reconstitui as roles efetivas da requisição; não confia nos perfis antigos do JWT para liberar operações. Remoções valem para as próximas requisições; operações que já começaram não são canceladas retroativamente.

A interface consulta as permissões ao obter o token para as operações, ao recuperar foco e a cada 30 segundos enquanto conectada. O menu se atualiza e uma rota que perdeu a liberação volta ao início. A API bloqueia antes mesmo dessa atualização visual. Links por URL não concedem autorização.

Notebooks usa /api/v1/notebooks/recipients para selecionar responsáveis. Retorna apenas ID, nome, e-mail e situação necessários ao fluxo e ao filtro de histórico. Não permite acesso a /users, detalhes, credenciais, departamentos ou acessos por ter somente Notebooks.

O dashboard foi ajustado para mostrar apenas módulos autorizados; indicadores de acessos exigem o módulo Gestão de Acessos. Estatísticas de autenticação da trilha não são expostas por esse dashboard.

Alterações geram UPDATE_LOGIN_MODULES na auditoria, com antes/depois, justificativa e operador. Controle de revisão bloqueia sobrescritas entre administradores em telas desatualizadas. Nenhuma exclusão de cadastros ou históricos.

## Testes locais antes da homologação

1. Entrar como administrador: deve ver todos os módulos e Administração > Módulos por usuário.
2. Selecionar Ana e liberar SOMENTE Notebooks e Custódia, justificando. Usar outra janela de navegador para a Ana.
3. Ana vê apenas Início, Gestão de Ativos > Notebooks e Custódia, troca de senha e sair. Não vê Gestão de Acessos, Pendências ou Auditoria.
4. Ana consegue cadastrar, editar, entregar, devolver, transferir e consultar históricos de notebooks. A lista de responsáveis funciona sem acesso ao cadastro de usuários.
5. Com Ana, tentar #users, #audit-trail, #access-requests e #module-permissions: volta ao início. Requisições diretas autenticadas a /api/v1/users, /api/v1/access-requests, /api/v1/audit-trail e /api/v1/module-permissions/users devem retornar 403.
6. No administrador, remover Notebooks mantendo Ana conectada: a próxima consulta/movimentação deve receber 403; menu se ajusta na próxima operação, ao voltar foco ou em até 30 segundos. Zero módulos mostra orientação para solicitar liberação.
7. Liberar SOMENTE Gestão de Acessos: cadastros e fluxo completo funcionam, inclusive decisão de campanha por operador do módulo; notebooks e auditoria retornam 403. Sem criação/reset de login ou concessão de módulos.
8. Liberar SOMENTE Auditoria: trilha funciona, sem consultar/alterar cadastros ou notebooks.
9. Liberar Notebooks + Auditoria: ambos funcionam e Gestão de Acessos permanece bloqueada.
10. Consultar UPDATE_LOGIN_MODULES na auditoria pelo admin ou conta com Auditoria.
11. Em duas janelas administrativas, carregar a mesma conta; salvar na primeira e depois na segunda: a segunda deve receber conflito até atualizar.
12. Senha obrigatória continua bloqueando módulos até a troca; administrador não pode ter os próprios módulos removidos por esta tela.

O build da API precisa ser validado localmente. Aqui foram verificados JS, XML, manifesto/rotas e 107 verificações da matriz de permissões/rotas, incluindo roles antigas, senha obrigatória e administrador. Não houve execução .NET/PostgreSQL neste ambiente.

Após aprovação local, gerar o SQL apenas dessa migration, aplicar em SGA-HOMOLOG e publicar o pacote completo. Não publicar na Azure antes da migration correspondente.
