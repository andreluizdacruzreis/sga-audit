# SGA — Prioridades e SLA

Versão 1.12.0-rc.1, 23/10/2026. Primeira etapa da gestão do nível de serviço.

## Escopo entregue

Configuração administrativa de metas de primeira resposta e resolução por prioridade. Cada regra tem abrangência geral, departamento ou categoria. Para cada prioridade calculada, seleciona-se a primeira regra ativa nesta ordem: categoria, departamento, geral. Não é possível cadastrar departamento e categoria simultaneamente na mesma regra. A combinação abrangência + prioridade é única, inclusive entre regras inativas; edite a regra anterior para reutilizá-la.

Administradores criam e alteram regras com justificativa, auditoria e controle de revisão. Não existe exclusão. Regras gerais não podem ser inativadas, pois garantem o fallback. Abrangência e prioridade de uma regra existente são fixas; nome, metas e situação podem ser editados. Metas são inteiros em minutos de 1 a 525600; resolução deve ser maior ou igual à primeira resposta.

## Matriz inicial

A equipe de atendimento avalia alcance do impacto no negócio e tempo disponível para agir. A matriz desta etapa é fixa e visível no cadastro de SLAs. Não é uma tabela obrigatória de ISO ou um prazo contratual predefinido: é a política inicial do SGA, sujeita à homologação da BrGaap.

| Impacto / Urgência | Baixa | Média | Alta |
| --- | --- | --- | --- |
| Baixo | Baixa | Normal | Alta |
| Médio | Normal | Normal | Alta |
| Alto | Alta | Alta | Crítica |

Novos chamados começam com Médio × Média = Normal. O solicitante não escolhe a prioridade nesta etapa. Somente operador autorizado do departamento responsável ou administrador pode executar a triagem. A permissão de observador continua sendo de consulta, sem acesso à configuração ou triagem.

## Metas gerais iniciais, configuráveis

| Prioridade | Primeira resposta | Resolução |
| --- | --- | --- |
| Baixa | 1440 min (24h) | 7200 min (120h) |
| Normal | 480 min (8h) | 4320 min (72h) |
| Alta | 120 min (2h) | 1440 min (24h) |
| Crítica | 30 min | 240 min (4h) |

Os prazos são sugestões iniciais para homologação; ajuste às metas acordadas pela empresa antes de uso operacional definitivo.

## Relógio, versões e histórico

O cálculo usa a abertura original em UTC. A interface exibe datas em Brasília. A atribuição e a transferência não reiniciam o relógio nem substituem a regra já aplicada. Reclassificação de categoria também preserva o SLA vigente; para selecionar uma regra correspondente ao novo departamento ou categoria, aplique-a explicitamente na triagem.

Cada aplicação guarda ID, revisão, nome e valores da regra. Alterar ou inativar a regra não modifica silenciosamente chamados anteriores. A ação Triagem aplica a regra ativa atual e recalcula desde a abertura original, podendo produzir prazo já vencido. A auditoria guarda os valores anteriores e atuais; não restaura o prazo a partir da hora da triagem.

Primeira resposta registra o primeiro destes eventos autorizado pela equipe: início formal do atendimento (estado Em atendimento, ou resolução direta de Pendente quando aplicável) ou comentário público de um operador que não seja o solicitante. Atribuição, transferência, anexos, notas internas, mensagens automáticas e comentários do solicitante não contam. É uma definição operacional desta implementação, apresentada para validação.

O horário da primeira resposta é único e preservado em triagem, transferência e reabertura. Pendente não pausa nenhum prazo nesta fase. Encerrar chamado não encerra o incidente vinculado.

## Chamados anteriores

A migration não altera prioridades, DueAt, datas de resolução, estados nem atribuições anteriores. Eles aparecem como legados, sem meta retroativa de primeira resposta. Pode-se adotar explicitamente SLA de resolução pela triagem de um chamado aberto; o sistema não inventa o horário de primeira resposta nem inclui esse chamado nos novos indicadores de resposta.

A alteração direta de prioridade na atribuição permanece disponível somente para chamados legados sem SLA. Após adoção, use impacto e urgência na triagem. Chamados resolvidos ou fechados precisam ser reabertos para triagem. Reabrir preserva os prazos e a primeira resposta já registrada.

## Indicadores

Os cards respeitam os mesmos filtros e permissões da listagem:

- Aguardando primeira resposta: chamados abertos com meta aferível e ainda sem resposta.
- Resposta fora do prazo: chamados ainda sem resposta após a meta ou respondidos depois dela.
- Respondidos no prazo: primeira resposta registrada até a meta, inclusive na igualdade.
- Resolução no prazo: indicador já existente, baseado na última resolução válida e na meta registrada.

Não há exclusão automática de registros antigos da listagem. Chamados legados são excluídos apenas das métricas novas de primeira resposta. Reaplicações explícitas podem alterar a avaliação contra a nova meta; os valores anteriores ficam na auditoria.

## Implantação e homologação

1. Extraia o ZIP na raiz do projeto, sobre a base 1.11.0-rc.1.
2. No banco utilizado pela homologação, execute `docs/SGA-1.12.0-rc.1-Migration.sql` completo. Pré-requisito: `20261023104843_AddTicketIncidentCategories`. O script é transacional, idempotente e inclui quatro regras iniciais. Se falhar, interrompa e execute `ROLLBACK`; não registre a migration manualmente.
3. Gere o pacote na raiz, sem precisar executar teste funcional local:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\Publish-Azure.ps1 -Slot homolog
```

4. Execute o comando de deploy exibido pelo script. Confirme `--slot homolog` e o novo ZIP `SGA-1.12.0-rc.1-...zip`.
5. Abra https://sga-audit-homolog.azurewebsites.net em janela anônima e confira versão e build. O publicador verifica a presença das telas de categoria/SLA no preload; os arquivos da aplicação passam a solicitar revalidação de cache.
6. Valide a rotina abaixo em homologação. Não publique no ambiente da equipe antes da aprovação.
7. Após aprovação, se o outro ambiente usa banco separado, aplique nele o mesmo SQL. Publique o MESMO ZIP aprovado no `sga-audit`, removendo apenas `--slot homolog` do comando. Não gere uma nova compilação entre aprovação e promoção.

Se os slots compartilham banco, alterações de schema são compartilhadas: o slot não isola os dados. Os campos novos desta migration são aditivos; o novo código exige o schema atualizado antes de iniciar. Não foi verificada a configuração real dos bancos/slots nesta entrega.

Conferência no banco:

```sql
SELECT "MigrationId", "ProductVersion"
FROM public."__EFMigrationsHistory"
WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies';

SELECT "Name", "Priority", "ResponseMinutes", "ResolutionMinutes", "Active"
FROM sga.ticket_sla_policies
ORDER BY "ScopeKey", "Priority";
```

## Aceite na homologação Azure

| Teste | Resultado esperado |
| --- | --- |
| Administração → Prioridades e SLA | Matriz de nove combinações e quatro regras gerais |
| Regra de departamento Normal | Novo chamado comum desse departamento recebe suas metas |
| Regra de categoria Normal com mesmo departamento | Regra da categoria prevalece |
| Inativar regra específica | Nova abertura usa próxima regra ativa; chamados antigos preservados |
| Editar regra com chamado já aberto | Prazos do chamado não mudam até aplicação explícita |
| Triagem Alto × Alta | Prioridade Crítica e metas da regra Crítica selecionada |
| Apenas atribuir responsável | Primeira resposta ainda pendente |
| Iniciar atendimento | Primeira resposta registrada uma única vez |
| Nota interna ou comentário do solicitante | Não altera primeira resposta |
| Pendente, transferência ou reabertura | Nenhum relógio reiniciado ou pausado |
| Chamado legado | Prazo anterior preservado e sem meta retroativa de resposta |
| Usuário sem gestão de chamados ou observador | Não configura SLA nem faz triagem |
| Incidente vinculado | Vínculo e tratamento independente preservados |
| Dois administradores editam a mesma regra | Revisão antiga recebe conflito, sem sobrescrita silenciosa |
| SLA específico de 1 e 2 minutos em categoria de teste | Permite conferir atraso e contadores na homologação |

## Verificações técnicas e limites

Compilação .NET sem avisos/erros; build SAPUI5; 86 verificações internas de regras, permissões existentes, metadados e tradução SQL; cinco verificações de interface em navegador com APIs simuladas. Sem aplicação do SQL em um PostgreSQL real nesta execução e sem deploy realizado por este assistente. O aceite integrado é feito diretamente na homologação Azure, conforme o fluxo definido.

Ainda não implementados nesta etapa: calendário comercial, feriados, pausa por motivo, notificações, escalonamento automático, relatórios por período/departamento e exportação dos indicadores. Não há afirmação de certificação ISO nem de equivalência integral a um produto ITSM.

Referências de processo: [GLPI — gestão de chamados](https://help.glpi-project.org/documentation/modules/assistance/tickets/ticketmanagement) e [níveis de serviço](https://help.glpi-project.org/documentation/modules/configuration/service_levels). A matriz, metas iniciais e definição de primeira resposta acima são decisões desta entrega do SGA.
