# SGA — Calendários e pausas de SLA

Versão 1.13.0-rc.1, 23/10/2026. Base: 1.12.0-rc.1 aprovada em homologação.

## Calendário de atendimento

Administradores cadastram nome, dias da semana, um intervalo diário comum e datas de fechamento, com justificativa e controle de revisão. A zona é Brasília (`America/Sao_Paulo`), tanto para definir os horários quanto para interpretar as datas. O banco mantém os instantes em UTC.

Um calendário pode atender segunda a sexta, finais de semana ou outra combinação. É obrigatório pelo menos um dia e um intervalo positivo, sem cruzar a meia-noite. O fim 24:00 é permitido. Não há desconto automático de almoço: esta versão suporta um único intervalo diário comum, sem turnos diferentes por dia. Os feriados e fechamentos são datas completas AAAA-MM-DD, até 1000 datas, sem importação ou recorrência automática anual. Cadastre também as datas dos anos seguintes conforme necessário.

Vincule o calendário na regra de SLA. Sem vínculo, o cálculo é 24 × 7, preservando a regra anterior. As metas continuam em minutos de atendimento: uma meta de 240 minutos representa quatro horas dentro do expediente, e não quatro horas corridas. Revise as metas antes de vincular um calendário a uma regra operacional: 4320 minutos passam a representar 72 horas de expediente.

Exemplo de cálculo: expediente de segunda a sexta, 08:00–18:00; abertura na sexta-feira às 16:00; meta de quatro horas → segunda às 10:00. Se essa segunda for cadastrada como fechamento, a meta passa a terça às 10:00. Esse exemplo ilustra a regra; o horário real do chamado é sempre o da sua abertura.

Cada aplicação registra ID, revisão, nome e cópia dos dias, intervalo e fechamentos do calendário. Editar o calendário não altera chamados já existentes, inclusive quando uma pausa desses chamados for retomada. Inativar calendário usado por regra ativa é bloqueado: primeiro desvincule o calendário da regra ou inative a regra específica. Os snapshots antigos continuam válidos.

Não há calendário padrão criado automaticamente. O usuário define o expediente real da empresa. O formulário oferece valores iniciais ajustáveis de segunda a sexta, 08:00–18:00.

## Pausa explícita de resolução

A regra precisa autorizar pausas. O chamado precisa ter esse parâmetro registrado por abertura nova ou aplicação explícita na triagem. Editar uma regra não altera a autorização dos chamados anteriores.

Condições para pausar:

- Operador autorizado no departamento responsável ou administrador.
- Estado Em atendimento, primeira resposta registrada e nenhuma pausa ativa.
- Meta de resolução ainda não vencida.
- Motivo permitido: aguardando solicitante ou aguardando terceiro.
- Justificativa compartilhada no histórico.

A ação Pausar SLA de resolução coloca o chamado em Pendente e grava o início e motivo. Alterar simplesmente o estado para Pendente mantém o relógio correndo. A primeira resposta não é pausada; precisa ter sido registrada antes da pausa. Uma meta já vencida não pode ser pausada para esconder o atraso.

Retome por Alterar estado → Em atendimento, com justificativa. O sistema conta apenas o tempo que estaria dentro do expediente registrado durante a pausa. Horas sem expediente, finais de semana não trabalhados e fechamentos já excluídos pelo calendário não são contados novamente. No modo 24 × 7, todo o intervalo conta. O cálculo preserva frações de minuto, sem arredondamento acumulativo.

A meta de resolução é prorrogada pelo tempo de atendimento suspenso, usando o calendário congelado. A meta e o horário da primeira resposta são preservados. Enquanto pausado, o prazo mostrado é o anterior à pausa e fica explicitamente identificado; a prorrogação é consolidada na retomada. O card de atrasados exclui pausas ativas, que aparecem em card separado. Após retomar, a classificação usa o novo prazo.

Não é possível resolver diretamente durante uma pausa: retome primeiro. Triagem e reaplicação de SLA também exigem retomada. Atribuição, transferência e reclassificação não retomam nem substituem automaticamente a regra. Comentários não encerram a pausa automaticamente, mesmo se o solicitante responder; a equipe decide a retomada.

O tempo de atendimento já creditado por pausas encerradas é preservado se uma regra for reaplicada explicitamente. Ao mudar de calendário, esse crédito conserva a duração apurada no calendário anterior e é somado como tempo de atendimento na nova regra; não há reinterpretação retroativa dos intervalos anteriores. Valores anteriores e atuais permanecem na auditoria. Reabertura não reinicia o relógio nem a primeira resposta.

## Permissões, auditoria e limites

Somente administradores configuram calendários e regras. Solicitantes e observadores não pausam nem retomam SLAs. Os endpoints validam as mesmas permissões de gestão do chamado; a tela não é a única barreira.

Criação/edição de calendários, alteração de regras, pausa, retomada e transição de estado são auditadas. Há controle de revisão e bloqueio da linha do chamado na transação. O histórico compartilhado registra motivo e justificativa; a auditoria guarda prazo anterior, novo prazo e duração creditada. Não são copiados anexos nem notas internas para incidentes.

O cálculo limita a busca a 3660 dias para evitar configuração sem horizonte viável. Regras cuja meta não cabe no calendário em dez anos são rejeitadas na configuração/aplicação. Datas de fechamento são exatas, sem busca externa de feriados. Escalonamento e notificações automáticas continuam fora desta entrega.

## Implantação somente em homologação Azure

1. Extraia o pacote na raiz do projeto sobre a versão 1.12.0-rc.1.
2. Conecte o pgAdmin ao banco utilizado pela homologação e execute `docs/SGA-1.13.0-rc.1-Migration.sql` completo. O script é incremental, transacional e idempotente; exige `20261023144002_AddTicketSlaPolicies`. Não crie outra migration e não registre somente uma linha no histórico. Se falhar, interrompa e execute ROLLBACK antes de investigar.
3. Na raiz do projeto, gere o ZIP:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\Publish-Azure.ps1 -Slot homolog
```

4. Execute o comando de deploy exibido pelo script com `--slot homolog`, usando o ZIP recém-gerado.
5. Abra https://sga-audit-homolog.azurewebsites.net em janela anônima; confira versão 1.13.0-rc.1. O publicador verifica a inclusão das novas telas no preload.
6. Faça o aceite abaixo na Azure. Nenhum teste funcional local é exigido.
7. Após aprovação, se o outro ambiente tiver banco separado, aplique nele o mesmo SQL. Publique o MESMO ZIP aprovado no `sga-audit`, retirando somente `--slot homolog`. Não reconstrua o pacote entre aprovação e promoção.

Se os ambientes compartilham banco, alterações de schema e cadastros são compartilhadas. Slots isolam a aplicação, mas não criam isolamento de dados por si só. A configuração real de bancos não foi acessada nesta execução. A migration é aditiva e preserva os prazos, estados e atribuições existentes; regras anteriores ficam sem calendário e sem autorização de pausa.

Conferência:

```sql
SELECT "MigrationId", "ProductVersion"
FROM public."__EFMigrationsHistory"
WHERE "MigrationId" = '20261023152830_AddTicketBusinessCalendars';
```

## Roteiro de aceite em uma categoria de teste

Cadastre uma categoria comum de teste, sem automação de incidente. Cadastre o calendário desejado. Crie uma regra Normal específica dessa categoria, com primeira resposta 60 min, resolução 240 min, calendário selecionado e pausa permitida. Use essa categoria para os testes para preservar as regras gerais.

| Teste | Esperado |
| --- | --- |
| Nova abertura na categoria de teste | Metas calculadas dentro do expediente e nome do calendário nos detalhes |
| Data de fechamento abrangida pelo cálculo | Tempo não consumido nessa data |
| Editar o calendário após abertura | Prazo e calendário registrado no chamado anterior preservados |
| Apenas atribuir responsável | Não registra primeira resposta nem permite pausa antes do início |
| Iniciar atendimento | Primeira resposta registrada; ação de pausa disponível |
| Pausar com motivo e justificativa | Estado Pendente, indicação da pausa e histórico |
| Retomar após breve intervalo dentro do expediente | Novo prazo prorrogado pelo tempo de atendimento suspenso |
| Pausa inteiramente fora do expediente | Nenhum crédito extra de tempo que já não contava |
| Apenas alterar para Pendente | Não aparece como pausa; prazo permanece em contagem |
| Tentar resolver enquanto pausado | Retomada exigida primeiro |
| Tentar pausar meta já vencida | Operação rejeitada |
| Usuário solicitante/observador | Sem operação de pausa/retomada da equipe |
| Inativar calendário vinculado a regra ativa | Bloqueio com orientação para revisar a regra |
| Chamados antigos | Prazos originais e modo anterior preservados |

## Verificação técnica realizada

Compilação .NET sem erros/avisos, build SAPUI5, 119 verificações internas (incluindo regras anteriores, fim de semana, fechamento, limites de expediente, snapshot, autorização de configuração e crédito de pausas) e nove verificações de interface em navegador com APIs simuladas. A migration não foi executada em PostgreSQL real por este assistente; o deploy e o aceite integrado são feitos na homologação Azure pelo usuário.

Referências de processo: [GLPI — calendários](https://help.glpi-project.org/documentation/modules/configuration/dropdowns/calendar) e [níveis de serviço](https://help.glpi-project.org/documentation/modules/configuration/service_levels). O SGA mantém decisões próprias: pausa explícita autorizada e bloqueio de pausa de meta vencida. Esta entrega não afirma equivalência integral a um produto ITSM nem certificação ISO.
