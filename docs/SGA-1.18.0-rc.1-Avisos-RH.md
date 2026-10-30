# SGA 1.18.0-rc.1 — Avisos de RH e controle de acessos

## Configuração

A administração configura duas categorias do departamento RH existente, em Categorias e automações. O campo **Automação de RH** aceita Desligamento ou Férias/afastamento. O departamento é obrigatório e a categoria não pode simultaneamente gerar incidente.

Não são criadas categorias pelo nome nem alterados usuários/acessos antigos pela migration. Todas as categorias existentes começam sem automação de RH. O campo é uma configuração privilegiada: delega à equipe de Chamados daquele departamento a execução das alterações de acesso por esse fluxo.

Para operar, o usuário precisa estar ativo, pertencer ao departamento configurado e ter o módulo Chamados. Administradores gerais podem operar. Não é necessário conceder ao RH acesso geral ao módulo Gestão de Acessos para executar os avisos próprios. Quem apenas possui login, é solicitante/observador ou pertence a outro departamento não ganha essa autorização.

## Abertura e data efetiva

- Selecionar pessoa do cadastro, identificada por nome, e-mail e matrícula. Há pesquisa e até 200 resultados; refine para localizar outros. O texto da descrição não dispara o bloqueio.
- Data efetiva obrigatória, interpretada como data de Brasília. A abertura não altera status ou acessos, mesmo se a data já chegou.
- Em férias, o último dia é opcional e não pode anteceder a data efetiva. Se informado, limita a aplicação ao período e impede retomada antes de ele terminar.
- Datas e pessoa são preservadas no aviso; não podem ser trocadas por reclassificação. Se um aviso pendente estiver incorreto, um administrador cancela-o com justificativa e abre-se outro, preservando o histórico.
- A própria conta de quem executa e contas administradoras são protegidas, como no desligamento já existente. Outro operador autorizado deve tratar o aviso de férias do próprio profissional de RH.

## Tratativa e execução

A equipe inicia o atendimento, define responsável ativo e abre **Conferir / executar aviso de RH**. A prévia mostra pessoa atual, e-mail, data e quantidade de vínculos/solicitações. Exige confirmação do e-mail e justificativa. Alterações após a prévia invalidam sua versão; é preciso conferir novamente.

Não há execução automática por relógio ou por abertura do chamado. A ação explícita só é aceita a partir da data efetiva. Avisos de férias cujo período informado já terminou precisam ser cancelados/reavaliados; não suspendem retrospectivamente quem já retornou.

| Aviso | Cadastro | Vínculos de acesso | Solicitações abertas | Login SGA |
|---|---|---|---|---|
| Desligamento | Inativo | Revoga ativos e suspensos | Cancela rascunhos, pendentes e aprovadas ainda não provisionadas | Invalida sessões e impede novo acesso |
| Férias/afastamento | Suspenso | Suspende ativos, preservando sistema, perfil, escopo, datas e exceções; não altera os já revogados | Cancela para evitar concessões latentes após o retorno | Invalida sessões e impede novo acesso |

Tudo ocorre no SGA. Não há integração nem alteração em contas de outros sistemas.

As alterações do cadastro, vínculos, solicitações, sessões, movimento e auditoria são transacionais. A linha do colaborador serializa a execução com criação/aprovação/provisionamento de acessos; a revogação manual também usa essa trava. Em conflito, nenhuma parte da transação é confirmada isoladamente. Sessões antigas deixam de ser aceitas na próxima requisição, pelo security stamp e pela verificação de cadastro ativo já existentes.

## Resolução e fila

A resolução exige aviso aplicado, cadastro no status esperado, nenhum vínculo ativo e nenhuma solicitação de acesso em aberto. Em desligamento também não podem restar vínculos suspensos. Uma inativação posterior é um bloqueio mais forte e não invalida a evidência de suspensão anterior.

Essa verificação ocorre no servidor, mesmo se tentarem enviar a mudança de estado diretamente à API. A conferência usa a trava do colaborador. O responsável e os estados normais do chamado continuam sendo exigidos.

Depois de uma resolução válida, o fechamento administrativo preserva o fato histórico; não obriga novo bloqueio por ter ocorrido uma retomada autorizada posterior. Reabrir para resolver de novo exige novamente consistência.

A opção **Avisos de RH em aberto · ordem por data efetiva** filtra avisos não cancelados ainda não resolvidos/fechados. Mantém na fila tanto os aguardando execução quanto os aplicados aguardando conclusão. Sem marcar a opção, a listagem normal conserva sua ordenação anterior.

O SLA do chamado continua seguindo a regra da categoria desde a abertura; data efetiva de RH não pausa/recalcula o SLA silenciosamente. Configure prazos adequados para essas categorias. O cronograma do aviso e os relógios de SLA são conceitos separados.

## Privacidade

- Visibilidade dos avisos limitada à equipe autorizada do departamento e à administração, inclusive em Meus chamados.
- Ser solicitante ou observador, isoladamente, não libera o aviso. O colaborador afetado não é adicionado como observador automaticamente.
- Não é permitida inclusão de observadores, reclassificação ou transferência entre departamentos. É possível atribuir responsável elegível dentro do departamento.
- A automação usa o tipo congelado no movimento; mudar a categoria depois não reescreve o aviso.
- Avisos de RH não podem originar artigos de conhecimento, tanto pela tela quanto pela API. Notas/anexos seguem a autorização do próprio chamado.
- Nome/e-mail da pessoa selecionada, datas, execução e justificativas ficam preservados para auditoria. A prévia usa a identificação atual e confirma o e-mail antes de executar.

## Cancelamento e retorno

Somente administrador pode cancelar um aviso ainda pendente, com justificativa. Esse é um aviso retirado pelo RH, não uma execução bem-sucedida de bloqueio; pode ser concluído como cancelado sem alterar o colaborador. Não há cancelamento que desfaça um bloqueio já aplicado.

O retorno após férias é manual, por usuário autorizado na Gestão de Acessos, no botão **Retomar** do cadastro Suspenso. Exige e-mail e motivo, término do período quando informado e tratativa original resolvida/fechada.

A retomada só alcança vínculos com marca de suspensão, não vencidos, com sistema e perfil ativos. Datas e escopos originais não são ampliados. Vínculos revogados não voltam. Os que não forem elegíveis permanecem suspensos, para análise; a mensagem informa quantos foram retomados e quantos ficaram pendentes. Solicitações canceladas não são reabertas: novas necessidades seguem o fluxo de aprovação existente.

O botão Ativar comum não substitui a retomada de um cadastro Suspenso. Retorno antecipado com último dia ainda em vigor não está autorizado nesta entrega. Registros antigos no status Afastado (OnLeave) continuam preservados; o novo Suspenso tem valor próprio, sem renumerar enums antigos.

## Instalação

Aplicar sobre 1.17.0-rc.1. Executar integralmente `docs/SGA-1.18.0-rc.1-Migration.sql` no banco de homologação antes do deploy. Pré-requisito: `20261024151709_AddKnowledgeAndLessons`. Nova migration: `20261024171607_AddHrTicketMovements`.

O SQL é idempotente, transacional e inicializa categorias existentes como None, sem automação. Não gere novamente a migration. Se falhar, pare, execute ROLLBACK e confira o erro; nunca insira somente a linha do histórico.

Gerar o pacote com `Publish-Azure.ps1 -Slot homolog` e executar o comando exato exibido. Após aprovação, publicar o mesmo ZIP de publicação no outro ambiente e aplicar o SQL em seu banco, se distinto. O ZIP de fontes não é o pacote do App Service.

## Homologação com cadastros de teste

1. Confirmar versão 1.18.0-rc.1. Cadastrar as duas categorias no departamento RH e liberar Chamados ao operador de teste desse departamento.
2. Abrir aviso para colaborador de teste, data de amanhã. Conferir que cadastro, login e vínculos não mudam; prévia deve impedir executar hoje.
3. Abrir outro aviso de férias com data de hoje e, para testar retorno no mesmo dia, sem último dia. Atribuir e iniciar atendimento. Confirmar e-mail e motivo; conferir Suspenso, vínculos suspensos, sessões recusadas e solicitações abertas canceladas.
4. Tentar resolver antes de aplicar, com e-mail incorreto ou com prévia desatualizada: deve falhar. Aplicar corretamente e resolver: deve funcionar.
5. Como usuário autorizado em Gestão de Acessos, retomar. Só vínculos suspensos elegíveis voltam; vencidos, revogados e sistemas/perfis inativos não devem voltar.
6. Com último dia futuro, conferir que a retomada antecipada é recusada. Não haverá retorno automático ao chegar a data.
7. Executar desligamento em outro cadastro de teste, incluindo caso previamente suspenso. Deve ficar Inativo, sem vínculos ativos/suspensos. Não deve ser possível retomar como férias.
8. Confirmar privacidade com usuário sem Chamados, observador e equipe de outra área; não devem consultar nem executar o aviso.
9. Conferir proteção de conta própria/administradora e rejeição de automação RH combinada com incidente.
10. Conferir ordenação por data, permanência dos aplicados ainda abertos e histórico da execução.
11. Cancelar aviso pendente como administrador; verificar auditoria e ausência de alteração do colaborador. Aviso aplicado não pode ser cancelado para desfazer bloqueios.
12. Em dois navegadores, alterar chamado/dados após a prévia e tentar executar; deve exigir nova conferência, sem duplicação ou alterações parciais.

Verificações de engenharia: builds .NET/UI5, 41 casos de regras/permissões/consultas e testes de tela com APIs simuladas. PostgreSQL, concorrência e autenticação reais ficam para a homologação na Azure. Nenhum deploy foi executado por nós.
