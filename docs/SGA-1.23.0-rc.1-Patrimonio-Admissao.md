# SGA 1.23.0-rc.1 — Patrimônio na admissão

## Cadastro e visão do inventário

O módulo passa a se chamar **Equipamentos e Custódia**, dentro de Patrimônio. Mantém os IDs, permissões e endereços existentes para preservar os vínculos anteriores. Os tipos disponíveis são Notebook, Desktop, Celular/telefone, Monitor, Tablet, Periférico e Outro equipamento. Cada unidade tem patrimônio e série únicos, fabricante, modelo, hostname opcional, localização e situação. Para conjuntos, cadastre as unidades individualmente; acessórios menores podem constar na entrega.

Cards mostram disponíveis, reservados, em custódia e demais situações. A pesquisa também considera tipo e localização; existe filtro de reservados. “Reservado” é calculado pelos chamados, sem alterar a situação física do inventário. Custódias encerradas continuam consultáveis por equipamento e usuário, incluindo o chamado de origem quando houver.

## Abertura e aprovação

Use a categoria com automação **Liberação de acessos**, já vinculada à Infraestrutura. Selecione funcionário cadastrado e departamento de destino como no fluxo anterior. É possível solicitar acessos, equipamento ou ambos. Para solicitar somente patrimônio, remova a linha inicial de acesso. Se marcar reserva de patrimônio, selecione pelo menos uma unidade; até 20 por chamado.

O seletor apresenta apenas unidades disponíveis, sem custódia aberta e sem reserva. Mostra identificação mínima, sem observações privadas do inventário nem histórico de outros usuários. Pesquisa ou troca de categoria limpa a seleção para evitar reservar itens de uma lista anterior. A disponibilidade é conferida novamente na transação de abertura: a reserva só existe após o chamado ser criado com sucesso. Se outra pessoa reservar primeiro, atualize e escolha outra unidade; nenhuma parte da abertura deve permanecer gravada.

O plano de admissão continua sujeito ao coordenador do departamento de destino, com aprovação automática quando ele for o solicitante. A aprovação de acessos e a entrega física são ações distintas. Mesmo numa admissão somente com equipamento, a eventual ativação do cadastro no SGA exige a aprovação e o provisionamento explícitos do plano. A entrega física não ativa usuário nem concede acesso a sistema algum. Não há integrações externas.

## Entrega, substituição e cancelamento

No detalhe do chamado, abra **Patrimônio · reservas e entregas**. O solicitante e demais leitores autorizados acompanham as reservas. A operação exige, simultaneamente, os módulos Chamados e Patrimônio e autorização para tratar o chamado na área executora (ou administrador). Ter somente Patrimônio ou somente Chamados não libera a entrega pela admissão.

Para entregar, inicie atendimento, atribua responsável ativo e informe data entre a reserva e hoje, condição, acessórios, observações e justificativa. A previsão de devolução é opcional. O funcionário deve estar ativo ou pendente de ativação e permanecer no departamento original da admissão. Não é permitida entrega a funcionário suspenso/inativo ou plano cancelado.

Confirmar cria a custódia, marca a reserva entregue, registra eventos e emite o termo PDF na mesma transação. O termo conserva tipo, localização e chamado de origem. Use **Termo e documento assinado** para baixar e anexar a versão conferida e assinada. A emissão não representa assinatura. O anexo assinado permanece no fluxo já existente e não é um bloqueio adicional de conclusão nesta versão.

Substituir exige outra unidade disponível e justificativa. A reserva antiga permanece cancelada no histórico, e a nova é criada como um registro separado. Cancelar reserva libera a unidade sem criar custódia. Cancelar o plano de admissão libera as reservas ainda pendentes, preservando equipamentos já entregues. Reprovar acessos não cancela automaticamente a demanda física: o operador precisa entregar ou cancelar as reservas conforme a decisão registrada.

Uma reserva entregue não pode ser apagada, cancelada ou substituída para desfazer a entrega. Registre devolução ou transferência no inventário. O chamado conserva a ocorrência original mesmo depois dessas movimentações.

O sistema bloqueia entrega/transferência manual de unidade reservada; o vínculo deve ser tratado no chamado. Bloqueia mudança de tipo/situação com reserva e mudança de tipo após a primeira custódia. Resolver ou fechar o chamado exige que todas as reservas estejam entregues ou canceladas e que o plano de acessos também tenha situação final compatível com o fluxo anterior. As entregas pendentes aparecem na Central de Trabalho para operadores autorizados.

## Banco, preservação e publicação

Migration `20261024215750_AddTicketEquipmentCustody`. O pacote inclui C#, Designer, snapshot e `docs/SGA-1.23.0-rc.1-Migration.sql`. O SQL exige `20261024202004_AddProblemManagement`, é transacional e idempotente. Execute completo no banco correto de homologação antes do deploy; não insira somente a linha no histórico. Não use `migrations add` para recriar uma migration já fornecida.

As tabelas técnicas anteriores de notebooks/custódias são mantidas. Colunas novas são aditivas; os notebooks e custódias existentes recebem tipo Notebook, localização vazia e origem sem chamado. PDFs emitidos anteriormente continuam com os mesmos bytes. Novos termos usam modelo 1.1. Não há migração destrutiva de custódias nem recriação de equipamentos. Um rollback de código pode manter essas colunas extras; a reversão da migration remove os novos dados, portanto não a execute para reverter publicação sem planejamento específico.

Os bloqueios seguem chamado → funcionário → equipamentos ordenados, compatíveis com funcionário → equipamento nas movimentações antigas. Índices únicos protegem reserva ativa por equipamento e custódia aberta por equipamento; revisões detectam dados desatualizados. Essas proteções precisam ser verificadas com sessões concorrentes em homologação.

## Roteiro de homologação

1. Confira um notebook antigo, seu responsável, histórico, PDF emitido e anexo assinado antes/depois da atualização; devem permanecer disponíveis.
2. Cadastre um monitor e um celular. Confira localização, tipos, cards e filtros. Valide duplicidade de patrimônio/série.
3. Abra admissão para um funcionário pendente, com acesso e dois equipamentos. Confirme reserva imediata, chamado de origem e ausência de custódia antes da entrega.
4. Em duas sessões, tente abrir admissões diferentes usando a mesma unidade simultaneamente. Apenas uma deve reservar; a outra deve receber erro sem chamado/plano/acesso parcialmente gravado. Para o mesmo funcionário, o bloqueio de plano em aberto também se aplica.
5. Tente entregar a unidade manualmente no inventário e mudar sua situação enquanto reservada; deve bloquear. Com uma revisão antiga, tente confirmar novamente; deve rejeitar.
6. Com usuário somente de Chamados, acompanhe mas não entregue. Com somente Patrimônio, não trate a admissão. Com ambos, mas de outra área, não altere o chamado. Confira também remoção de permissão após novo login.
7. Inicie atendimento e atribua responsável. Entregue um equipamento com condição/acessórios. Confirme custódia no funcionário, termo, origem no histórico e manutenção do status do funcionário pendente até provisionamento autorizado.
8. Baixe o termo, anexe PDF conferido e confira documentos também no inventário. Após devolução, confira que a tela do chamado permite o termo de devolução no mesmo histórico.
9. Substitua a outra reserva; confira histórico cancelado e nova reserva. Cancele com justificativa, confira disponibilidade restabelecida e ausência de custódia indevida.
10. Abra uma admissão somente com equipamento (remova a linha de acesso). Confira aprovação do coordenador e entrega como etapas distintas. Confira a Central de Trabalho antes/depois da entrega.
11. Cancele um plano com duas reservas, sendo uma entregue. Somente a pendente deve ser liberada. A entregue exige devolução formal. Reprovação de acessos deve manter a reserva física para decisão do operador.
12. Tente resolver com reserva pendente; deve bloquear. Entregue/cancele todas e finalize o plano de acessos antes de resolver. Confira histórico e auditoria com atores, justificativas e IDs de vínculo.
13. Confira data futura, anterior à reserva e sobreposição com custódia anterior; devem ser rejeitadas. Confira funcionário inativo/suspenso ou departamento alterado.
14. Após aprovação em homologação, promova o mesmo ZIP gerado pelo publicador ao ambiente da equipe; aplique o mesmo SQL somente se o banco de destino for separado/ainda não atualizado.

## Verificação técnica realizada

Build da API e interface; 30 verificações automatizadas de estados, autorização, consultas PostgreSQL geradas e termo PDF; regressão da Central de Trabalho; teste de interface com SAPUI5 1.136 de inventário, admissão somente com equipamento, confirmação e documentos; verificação móvel sem rolagem horizontal da página. O teste de interface usa dados simulados. A migration foi gerada pelo EF e o modelo foi conferido sem alterações pendentes. A execução do SQL e a validação transacional/concorrente em PostgreSQL real ficam para homologação Azure. Esses recursos apoiam rastreabilidade e gestão de ativos; não representam certificação ou garantia de conformidade ISO.
