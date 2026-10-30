# SGA 1.16.0-rc.1 — Avaliação do atendimento

## Regras

- Somente o solicitante autenticado pode enviar avaliação. Perfil de administração, responsabilidade pelo atendimento ou inclusão como observador não substituem essa identidade.
- A avaliação é liberada após resolver o chamado e continua disponível se ele for fechado.
- Nota inteira obrigatória de 1 a 5; comentário opcional de até 2000 caracteres.
- Um envio definitivo por ciclo. Repetição do mesmo conteúdo no mesmo ciclo é idempotente; tentativa de alteração retorna conflito.
- Reabrir não apaga avaliações. Enquanto aberto, o chamado não aceita avaliação; ao resolver novamente, gera novo ciclo e permite nova nota.
- A submissão bloqueia a linha do chamado dentro de transação. A reabertura e o envio concorrentes são serializados; um formulário de ciclo antigo não pode avaliar uma nova resolução.
- Índice único por ciclo e check de nota no banco complementam a validação da API.
- Avaliação não encerra o chamado e não modifica SLA, prioridade, atribuição ou incidentes.

## Privacidade e auditoria

Notas e comentários estão disponíveis ao solicitante e a quem pode gerir o chamado segundo as permissões atuais (equipe do departamento ou administração). Ser observador, inclusive de outro departamento, não libera esse conteúdo. O registro no histórico operacional é interno e a consulta do solicitante ocorre pelo bloco específico de avaliações.

A API também restringe os indicadores: somente chamados próprios ou sob gestão autorizada entram nas métricas de satisfação, dentro dos filtros de estado/pesquisa atuais. Portanto, ser observador pode aumentar a lista geral de chamados sem aumentar a base de satisfação.

O ciclo conserva solicitante, departamento, responsável, prazo e instante da resolução como evidência. Alterações de equipe não reescrevem esse snapshot; a autorização para consultar segue o acesso atual ao chamado.

## Indicadores

- Média: soma das notas dividida pelas avaliações recebidas, escala de 1 a 5.
- Recebidas: quantidade de avaliações dos ciclos autorizados nos filtros, incluindo ciclos anteriores já avaliados.
- Ciclos elegíveis: ciclos já avaliados mais ciclos atuais resolvidos/fechados que aguardam avaliação.
- Participação: recebidas ÷ ciclos elegíveis × 100.
- Ciclo antigo sem avaliação deixa de ser elegível após reabrir; a nova resolução entra na base. Uma avaliação já enviada permanece na base histórica.
- Ausência de avaliações mostra travessão na média. Base elegível vazia mostra travessão na participação; sem respostas numa base existente mostra 0%.
- O gráfico distribui as avaliações por nota. Os totais abrangem todos os registros autorizados nos filtros, além da página exibida.

A coleta inicia com esta versão. Resoluções anteriores não são inventadas nem convertidas em convites retroativos. Uma nova resolução futura de um chamado antigo pode criar um ciclo normal. Não é necessário modificar registros antigos para adotar a funcionalidade.

## Aplicação do pacote

Incremental sobre 1.15.0-rc.1. Inclui arquivos completos alterados, migration, Designer, snapshot e SQL idempotente. Extraia na raiz do projeto. Aplique `docs/SGA-1.16.0-rc.1-Migration.sql` no banco de homologação antes de publicar. O SQL verifica o pré-requisito `20261023171546_AddTicketSlaAlerts` e executa as mudanças em transação. Caso falhe, pare e use ROLLBACK; nunca registre apenas a migration no histórico.

Nenhuma configuração adicional de Azure, e-mail ou backups é exigida. Publique pelo script existente com `-Slot homolog`, usando o comando e o ZIP versionado exibidos. Após aprovação, promova o mesmo pacote de publicação no momento combinado. Se os bancos forem diferentes, aplique também o SQL no banco correspondente antes da promoção.

## Homologação

1. Conferir versão 1.16.0-rc.1.
2. Abrir, atribuir e resolver um chamado de teste.
3. Como solicitante, conferir o botão Avaliar atendimento; enviar sem nota deve falhar, com nota válida e comentário opcional deve funcionar.
4. Conferir nota, datas de resolução/avaliação e comentário no histórico. Novo envio não deve editar ou duplicar a nota.
5. Fechar sem avaliar: o solicitante ainda deve conseguir avaliar esse ciclo.
6. Reabrir: nota anterior permanece; não pode avaliar durante o atendimento. Resolver novamente: permite nova nota e mantém ambas.
7. Conferir que observador não recebe notas, comentários ou indicadores derivados desse chamado; atendente e administrador podem consultar, mas não avaliar em nome de outra pessoa.
8. Trocar departamento: a equipe anterior perde a consulta se não possuir outra via autorizada; snapshot do ciclo anterior permanece no banco.
9. Conferir cards, gráfico, pesquisa, estado, dados vazios e paginação, inclusive mais de 50 chamados.
10. Com dois navegadores, abrir o formulário e reabrir o chamado antes de enviar; o formulário antigo deve receber conflito. Abrir duas vezes e enviar a mesma avaliação não deve duplicar registros.

Consulte a seção de verificação no LEIA-ME. Os testes contra o banco real e a autenticação do ambiente permanecem na homologação da Azure.
