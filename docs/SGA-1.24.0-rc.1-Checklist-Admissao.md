# SGA 1.24.0-rc.1 — Checklist de admissão por departamento

## Operação e navegação

O checklist reúne a prontidão da admissão em uma tela vinculada ao chamado. O cabeçalho mostra funcionário, departamento de destino, nome e versão do modelo. Os cards apresentam obrigatórias atendidas, atrasos, exceções autorizadas e decisões pendentes. O progresso é rotulado com quantidade e percentual de **etapas tratadas**, incluindo etapas concluídas, não aplicáveis e dispensadas com registro. Uma etapa dispensada não aparece como execução concluída.

Os estados têm descrição além da cor. É possível filtrar pendências, obrigatórias e histórico de exceções, e abrir diretamente plano de acessos, reservas/entregas/termos e, para o próprio funcionário, Minhas ciências. O layout adapta os cards e formulários à largura disponível. As ações de confirmação apresentam formulário próprio com justificativa/evidência, sem executar ações ao simplesmente consultar ou filtrar a tela.

A configuração fica em **Controle de Acessos → Departamentos e Cargos → Modelos de admissão**, para administradores. A operação fica no detalhe de Meus Chamados/Chamados, em **Checklist de admissão · progresso e pendências**. As tarefas atribuídas e decisões aparecem na Central de Trabalho. Não foi acrescentado outro grupo ao menu.

## Modelos e preservação

Há um modelo versionado por departamento de destino do funcionário, com até 30 etapas. Ao salvar, informe justificativa. O administrador pode configurar título, instruções, obrigatoriedade, prazo em dias corridos e papel responsável. Os três controles centrais — aprovação, provisionamento e patrimônio — são únicos, obrigatórios e não podem ser removidos ou dispensados por exceção. O editor protege esses campos, e o servidor repete a validação.

Cada **nova** admissão recebe uma cópia das etapas vigentes. Alterações posteriores no modelo não mudam os chamados abertos. Modelos inativos e departamentos sem modelo personalizado usam o checklist padrão de seis etapas. As alterações de modelos ficam na auditoria. Chamados anteriores à versão 1.24 permanecem no fluxo original; não há bloqueio retroativo nem criação automática de checklist para chamados antigos.

O prazo é contado da abertura da admissão, em dias corridos, na data de Brasília. Ele não substitui o SLA do chamado nem modifica o prazo de ciência de um documento que já estava atribuído. Um atraso é sinalizado, mas não impede a execução da etapa.

## Controles automáticos

| Controle | Conferência | Responsabilidade |
| --- | --- | --- |
| Autorização | Estado, coordenador e decisão registrados no plano de acessos | Coordenador do destino |
| Provisionamento | Situação final do plano, incluindo provisionamento ou decisão final de não execução | Executor do chamado |
| Patrimônio | Reservas entregues ou canceladas com justificativa | Executor; a entrega mantém a exigência de Chamados + Patrimônio |
| Termos | Anexo de entrega assinado para cada custódia entregue pelo chamado | Executor |
| Ciências | Confirmação do próprio funcionário na versão publicada vigente | Funcionário |

Os controles não são caixas de seleção manuais. A aprovação de acessos e o provisionamento continuam nos fluxos anteriores, inclusive aprovação automática quando o próprio coordenador solicita. A entrega física continua separada da ativação e dos acessos do SGA. Não há integração externa.

O padrão exige termos assinados anexados para todas as entregas do chamado. Sem entrega, esse controle fica “Não se aplica”. A verificação usa os anexos do fluxo de custódia já existente; o responsável deve conferir o conteúdo e a assinatura antes de registrar o anexo. Um cancelamento do plano não elimina essa obrigação quando algum equipamento já foi entregue.

Em uma etapa de ciências, deixe o documento em branco para acompanhar as ciências vigentes já atribuídas ao funcionário. Selecione um documento publicado para torná-lo parte explícita do modelo: o sistema cria a atribuição na abertura, inclusive para funcionário pendente de ativação, e ele confirma após a ativação/login. Atribuir não confirma leitura. Para mais de um documento específico, adicione etapas separadas. O mesmo documento não pode se repetir.

Uma nova publicação durante uma admissão aberta exige a ciência da versão vigente. Se não houver atribuição dessa nova versão, a etapa fica pendente; **Sincronizar ciências configuradas** atualiza apenas os documentos do checklist e os destinatários já ativos quando há acompanhamento geral. Não confirma leitura, não muda o documento e não concede o módulo de Políticas ao funcionário. Documento específico sem publicação vigente bloqueia a etapa e requer correção no módulo de origem ou exceção autorizada.

## Etapas manuais, responsáveis e evidências

As conferências manuais podem usar o responsável pelo chamado, o coordenador atual do departamento de destino ou o funcionário. O executor do chamado pode atribuir responsável específico e prazo a uma etapa manual. Os usuários elegíveis devem estar ativos no departamento executor ou no destino. A lista exibe até 500 usuários elegíveis.

O responsável atribuído ou administrador pode concluir a conferência manual com evidência textual obrigatória de até 4.000 caracteres e, opcionalmente, vínculo a um anexo já existente e visível no chamado. Os arquivos continuam protegidos pelas permissões de anexos compartilhados/internos. Consultar uma etapa não baixa nem anexa arquivos automaticamente.

A atribuição explícita autoriza o responsável a consultar **esse chamado** pela área pessoal e a executar sua etapa; não concede acesso ao módulo completo de Chamados, aos demais chamados ou aos módulos de Acessos e Patrimônio. O funcionário indicado como responsável no checklist recebe a mesma visibilidade restrita, após ativação/login. Notas e anexos internos continuam restritos à equipe autorizada.

A confirmação manual pode ser reaberta com justificativa pelo responsável ou executor. Toda conclusão, reabertura, atribuição e alteração de prazo registra autor e histórico na auditoria. Evite credenciais, senhas e dados pessoais desnecessários nas evidências; utilize descrições objetivas e referências ao registro correspondente.

## Exceções e conclusão

Solicitante do chamado, responsável pela etapa ou executor podem solicitar exceção nos controles que aceitam dispensa. O coordenador **atual** do departamento de destino ou administrador decide, com justificativa. A pessoa que solicitou não pode aprovar nem rejeitar a própria solicitação, mesmo sendo administradora. Ela pode retirar uma solicitação ainda pendente com justificativa, para retomar a execução normal.

A autorização produz o estado **Exceção autorizada**. Não é uma confirmação de execução, ciência ou entrega. No caso de ciências, a obrigação pessoal pode continuar pendente no módulo de origem. Rejeitar a exceção mantém a etapa pendente. Um novo pedido registra nova ocorrência na auditoria, preservando o anterior.

A conclusão do chamado exige todas as obrigatórias tratadas e nenhuma exceção aguardando decisão, inclusive em etapa opcional. A aprovação, o provisionamento e as reservas físicas mantêm também seus bloqueios anteriores; nenhuma exceção do checklist os contorna. “Checklist apto à conclusão” não altera o estado do chamado automaticamente: o executor ainda precisa executar a transição normal.

Ao resolver/fechar, os estados e evidências são preservados nas etapas. A auditoria guarda também identificadores do plano, solicitações provisionadas, reservas, documentos/Hashes de termos e ciências pertinentes. Publicações posteriores não reescrevem a conclusão histórica. Ao reabrir, o sistema registra a conclusão anterior na auditoria e volta a conferir as fontes atuais; confirmações manuais e exceções registradas permanecem, salvo reabertura explícita da etapa.

O cancelamento da admissão dispensa as conferências manuais e ciências do checklist sem inventar confirmação de execução/leitura. Reservas e entregas já efetuadas seguem o tratamento do Patrimônio, e termos de equipamentos entregues continuam sendo conferidos. Uma reprovação de acessos não equivale a cancelar todo o processo físico; o executor precisa tratar as demais etapas conforme o caso.

## Banco e publicação

Migration: `20261024222527_AddAdmissionChecklists`. Acrescenta tabelas de modelos, checklists e etapas; não altera ou remove os registros antigos de acessos, patrimônio, ciências ou chamados. O pacote inclui migration C#, Designer, snapshot e `docs/SGA-1.24.0-rc.1-Migration.sql`.

Aplique sobre 1.23. O SQL exige `20261024215750_AddTicketEquipmentCustody`, é transacional e idempotente. Execute integralmente no banco correto da homologação. Não execute `migrations add` e não insira somente a linha no histórico. Depois publique pelo script habitual com `-Slot homolog` e execute o comando de deploy impresso para o ZIP de publicação recém-gerado. Após aprovação, promova esse mesmo ZIP e aplique o SQL no outro banco, se separado.

Os endpoints de configuração exigem administrador. Os endpoints pessoais de checklist usam autenticação, cadastro ativo, ciclo de senha e visibilidade do chamado. As operações de etapa e conclusão bloqueiam o chamado; a versão do modelo é serializada pelo bloqueio do departamento; ciências usam os bloqueios de documento existentes. As revisões evitam sobrepor edições desatualizadas. Essas regras de transação devem ser verificadas no PostgreSQL da homologação.

## Roteiro de homologação Azure

1. Confirme a migration no banco e versão 1.24.0-rc.1 na tela; faça novo login.
2. Confira um chamado de admissão antigo: deve manter o fluxo anterior, sem checklist criado retroativamente.
3. Como administrador, abra Departamentos e Cargos → Modelos de admissão. Selecione um departamento, revise as seis etapas padrão e salve com justificativa. Os três controles centrais não podem ser removidos, tornados opcionais ou atribuídos ao papel errado.
4. Configure uma etapa manual adicional e uma ciência de documento publicado. Abra uma **nova** admissão para funcionário desse departamento. Confira modelo/versão, responsáveis e prazos. Altere o modelo depois: o chamado aberto deve manter suas regras; uma nova admissão deve usar a nova versão.
5. Confira cards, progresso, filtros, estados, instruções e links. Teste também em tela estreita e navegação por teclado. O percentual é de etapas tratadas, não de controles executados sem exceção.
6. Tente resolver com aprovação ou provisionamento pendentes: deve bloquear. Tente usar uma conferência manual ou uma exceção para concluir esses controles: não deve ser possível.
7. Faça aprovação e provisionamento pelo fluxo autorizado. Para equipamentos, confirme reserva, entrega, custódia e termo. Sem anexo de entrega assinado, o checklist padrão deve permanecer pendente. Anexe pelo fluxo de termos e atualize o checklist.
8. Confira a atribuição da política configurada. Como funcionário ativo, entre em Minhas ciências, consulte e confirme a versão. Nenhum operador deve confirmar a leitura por ele. O checklist deve reconhecer a confirmação real.
9. Publique uma nova versão enquanto a admissão estiver aberta. A etapa deve voltar a exigir a ciência vigente. Use sincronização se necessário; ela não deve confirmar leitura. Para documento específico obsoleto sem substituto, confira o bloqueio.
10. Conclua etapa manual sem evidência: deve rejeitar. Registre evidência e anexo compartilhado do próprio chamado. Tente referenciar anexo de outro chamado ou interno sem permissão: deve rejeitar. Reabra com justificativa e confira o histórico.
11. Atribua etapa manual a outro usuário elegível. Ele deve receber a tarefa e visualizar somente o chamado autorizado pela área pessoal, sem receber acesso aos demais módulos. Usuário sem vínculo não deve enxergar o chamado.
12. Solicite exceção de uma etapa que aceita dispensa. Com o mesmo usuário, inclusive administrador, confirme que não pode decidir a própria solicitação. Teste retirada pelo solicitante. Como outro coordenador/administrador, rejeite uma solicitação e autorize outra, conferindo justificativa, autor, data e auditoria.
13. Confira bloqueio de conclusão enquanto uma exceção aguarda decisão, inclusive se a etapa for opcional. Exceção autorizada deve aparecer com esse nome, sem ativar usuário, entregar equipamento ou confirmar ciência.
14. Com todas as obrigatórias tratadas, resolva pelo fluxo normal. Confira evidências preservadas e evento de conclusão na auditoria. Publique política nova depois: a conclusão histórica não deve ser reescrita. Reabra o chamado: a fonte atual deve voltar a ser conferida, mantendo o evento anterior na auditoria.
15. Cancele uma admissão com e sem equipamentos entregues. Etapas manuais/ciências dispensadas devem registrar cancelamento, sem falsa confirmação. Equipamento entregue continua exigindo custódia/devolução formal e conferência do termo conforme o checklist.
16. Em duas sessões, altere a mesma etapa/modelo e tente salvar com revisão antiga: deve retornar conflito. Tente concluir enquanto outra sessão solicita exceção ou confirma uma etapa: deve prevalecer a verificação transacional, sem conclusão parcial.
17. Confira Central de Trabalho do executor, funcionário e coordenador, além das permissões removidas/alteradas. Homologue antes de promover ao ambiente da equipe.

## Validação técnica

Build Release da API, build da interface, 53 verificações automatizadas de regras/estados/permissões/consultas geradas, regressão de 53 verificações da Central de Trabalho e 30 do Patrimônio. Teste de interface em SAPUI5 1.136 com dados simulados: cards/progresso, evidência/anexo, exceção/retirada, modelo versionado e disposição móvel sem corte lateral no diálogo. A migration foi gerada pelo EF, com modelo conferido sem alterações pendentes. A execução do SQL e a validação funcional e concorrente com PostgreSQL real ficam para homologação Azure.

Referência de UX utilizada: [SAP Fiori — Progress Indicator](https://experience.sap.com/fiori-design-web/progress-indicator/), para progresso rotulado e estados semânticos. Os recursos implementados apoiam rastreabilidade, segregação das decisões e gestão das evidências nos processos internos do SGA.
