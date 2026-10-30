# SGA 1.19.0-rc.1 — Admissão e licenciamento

O chamado estrutura a solicitação de acesso e sua aprovação pelo coordenador do departamento de destino. O departamento executor é o da categoria (configurar Infraestrutura); o departamento autorizador é o do funcionário cadastrado. Não há integração externa.

## Fluxo

1. Cadastrar coordenador ativo com login no departamento, sistemas/perfis com permissões ativas e capacidade dos produtos.
2. Criar a categoria com a opção `AccessOnboarding`, departamento executor definido e sem outras automações.
3. Abrir em **Meus chamados → Liberação de acessos**, informando funcionário e até 30 itens com sistema, perfil, escopo, ambiente e período.
4. O chamado e as solicitações de acesso ficam pendentes. Se o solicitante for o coordenador atual do destino, já serão aprovados, com auditoria da autorização automática.
5. O coordenador encontra os registros em **Meus chamados**, inclusive sem acesso ao módulo administrativo de Chamados. Use o filtro de liberações aguardando sua aprovação. O vínculo não concede acesso aos demais chamados do departamento.
6. Coordenador aprova ou reprova o conjunto. A aprovação reserva capacidade; falta de saldo impede a aprovação, sem concessão parcial. Quando o próprio coordenador abre e não há saldo, a abertura é recusada: ajuste o saldo e repita.
7. Operador da Infraestrutura com permissão de Chamados ou administrador atribui responsável e inicia atendimento. O botão de conferência apresenta o plano aprovado e os saldos.
8. Provisionar cria os vínculos ativos, registra as solicitações como provisionadas e ativa o funcionário que estava pendente. Datas futuras/expiradas, perfis inválidos, funcionário suspenso/inativo, aprovação desatualizada ou duplicidade impedem a execução inteira.
9. Resolver/fechar exige provisionamento concluído, reprovação ou cancelamento explícitos. Reabertura não duplica os acessos.

## Coordenadores

O campo existente `Department.ManagerUserId` é reutilizado. A manutenção fica em **Departamentos e Cargos → Coordenadores**, exclusiva de administrador, com justificativa e verificação de alteração concorrente. O responsável selecionável deve estar ativo, possuir login e pertencer ao departamento. O responsável já cadastrado para SLA aparece automaticamente; revise sua elegibilidade.

O vínculo também é utilizado pelos alertas de SLA; receber esses alertas continua sujeito às permissões anteriores do módulo. A autorização de acessos pelo chamado não exige dar ao coordenador acesso a todos os módulos.

Somente o coordenador atual do destino aprova, inclusive quando o solicitante é administrador. O administrador pode configurar o coordenador e executar a etapa operacional; não ganha uma exceção de aprovação. A aprovação automática é identificada no histórico.

## Licenças

**Sistemas / Recursos → Licenças dos produtos** apresenta cards por produto: contratadas, atribuídas, reservadas e disponíveis. A configuração é administrativa e auditada; quantidade nula significa produto sem limite quantitativo, zero significa nenhuma licença disponível. Não é permitido reduzir a contratação abaixo das licenças comprometidas.

A unidade desta versão é **um funcionário por produto**, somando seus perfis, ambientes e escopos. Não há subgrupos de SKU/plano ou licenciamento concorrente. Se cada SKU exigir contratação separada, cadastre produtos distintos.

Atribuídas são os funcionários com pelo menos um vínculo ativo ou suspenso. Reservadas são os funcionários com solicitação aprovada que ainda não possuem vínculo atribuído naquele produto. Disponíveis = contratadas − atribuídas − reservadas. Os produtos continuam guardando o total contratado.

- Pendência e reprovação não reservam; aprovação reserva.
- Provisionamento converte reserva em atribuição, sem consumir duas vezes.
- Cancelar a solicitação libera reserva, inclusive quando o RH já cancelou os pedidos subjacentes.
- Revogar o último vínculo ativo/suspenso do produto libera sua licença. Revogar só um perfil não libera se houver outro vínculo.
- Férias/suspensão preservam a atribuição; desligamento revoga os vínculos e libera a licença.
- Vencimento de data sozinho não devolve licença nesta versão: vínculos ainda marcados ativos/suspensos contam até a revogação. Reservas também exigem conclusão/cancelamento explícitos.
- Pedidos avulsos aprovados e vínculos anteriores entram automaticamente no cálculo. As novas colunas não alteram os totais existentes: produtos começam sem limite até configuração explícita.

Aprovações e provisionamentos das rotas antigas também verificam capacidade. A aprovação avulsa passa a exigir o coordenador do destino, além da permissão AccessManager já existente. Quem não tem esse módulo usa o fluxo do chamado. Aprovações antigas concluídas não são reescritas.

## Integridade e auditoria

Plano imutável e itens ligados a AccessRequest/AccessApproval. Não há edição silenciosa após aprovação: cancelar e abrir outro preserva a evidência original. Mudança de funcionário, departamento, perfil/escopo/ambiente/datas exige nova solicitação. Mudança de coordenador após aprovação impede provisionar com autorização anterior.

Transações abrangem plano, pedidos, aprovações, vínculos, ativação e auditoria. Locks de funcionário/departamento e um advisory lock transacional compartilhado pelas rotas de licenciamento serializam o comprometimento do saldo. Revisões impedem comandos concorrentes desatualizados. Operações interrompidas não devem ser marcadas como concluídas.

A ativação inicial via cadastro manual é bloqueada. Reativação de inativos e retomada após férias mantêm seus fluxos próprios; este fluxo aceita somente funcionários ativos ou pendentes. Solicitações vinculadas não admitem aprovação/provisionamento pela rota avulsa. RH pode cancelar pedidos abertos; se isso ocorrer, o plano deverá ser cancelado/recriado, nunca provisionado parcialmente.

O chamado mantém seu departamento executor e não admite reclassificação ou inclusão de observadores neste fluxo. Coordenação recebe leitura do conteúdo compartilhado, não das notas/anexos internos. Não se pode gerar artigo de conhecimento a partir do registro de admissão.

## Banco e implantação

Migration incluída: `20261024182710_AddTicketAccessOnboarding` (C#, Designer e snapshot).

SQL incremental idempotente: `docs/SGA-1.19.0-rc.1-Migration.sql`. Requer `20261024171607_AddHrTicketMovements`, cria duas tabelas, adiciona capacidade nullable e indicador da categoria. Execute integralmente no banco de homologação antes de publicar. Não execute apenas o INSERT de histórico.

Depois de extrair na raiz do projeto:

```powershell
cd C:\projetos\SGA_Corporativo
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\Publish-Azure.ps1 -Slot homolog
```

Execute o comando de deploy impresso, mantendo `--slot homolog`. Confira versão 1.19.0-rc.1. Após aprovação, promova o mesmo ZIP publicado para o ambiente da equipe, aplicando SQL no banco dele se distinto. Nenhum deploy é executado por esta entrega.

## Roteiro de homologação

1. Administrador define coordenador e produto com duas licenças; configure perfis/permissões.
2. Pessoa comum solicita para funcionário pendente. Conferir: sem ativação e sem reserva antes da aprovação; ativação manual bloqueada.
3. Outra pessoa/administrador que não seja coordenador tenta aprovar: deve ser impedido. O coordenador do destino vê e aprova o chamado; um colega do departamento sem vínculo não deve vê-lo.
4. Coordenador abre outra solicitação: conferir aprovação automática e reserva.
5. Tentar exceder saldo, inclusive por duas aprovações simultâneas e pela Gestão de Acessos: não pode haver excesso. Pedido sem saldo permanece pendente; abertura automática sem saldo é recusada.
6. Infraestrutura inicia atendimento, atribui responsável e provisiona. Conferir funcionário ativo, todos os vínculos, conversão de reserva, histórico e auditoria.
7. Tentar resolver antes de provisionar, repetir comando e mudar destino/coordenador após aprovação. Conferir bloqueios; cancelar/refazer quando indicado.
8. Reprovar/cancelar outra solicitação; confirmar saldo e ausência de concessões.
9. Adicionar dois perfis do mesmo produto: uma licença. Revogar um mantém; revogar o último libera.
10. Suspensão por férias mantém licença; desligamento libera. Confirmar rotinas de RH anteriores.
11. Conferir que solicitações vinculadas exibem o tipo de chamado na Gestão de Acessos e não oferecem decisões avulsas.

## Verificações internas

Build .NET sem erros/avisos; build SAPUI5 concluído; 36 testes de regras/contabilização e tradução de consultas, além de 41 verificações de regressão do RH; testes no navegador com APIs simuladas para abertura, decisão, provisionamento, filtro, coordenadores e cards. As simulações não substituem os testes de transações, permissões e concorrência com banco e usuários reais na Azure. O SQL não foi executado no banco Azure durante a preparação.
