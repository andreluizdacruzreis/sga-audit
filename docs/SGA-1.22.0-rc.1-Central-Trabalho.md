# SGA 1.22.0-rc.1 — Minha Central de Trabalho

A nova entrada após login concentra pendências que precisam da atenção do usuário. O menu por categorias da 1.21 é preservado; Minha Central de Trabalho aparece como entrada direta, e Visão Geral continua disponível para consultar os módulos e indicadores anteriores.

## Experiência de uso

Cinco cards filtráveis: **Preciso aprovar**, **Minhas tarefas**, **Preciso verificar**, **Prazos vencidos** e **Próximos 3 dias**. Busca por título, código e responsável, seleção de área e prazo, abas por tipo de trabalho, paginação de 30 itens e distribuição quantitativa por área.

Os cards e o gráfico consideram o escopo, a busca e a área selecionados. Abas e filtro de prazo refinam a lista sem alterar o panorama dos cards. Vencidos e próximos prazos não devem ser somados aos tipos de trabalho: a mesma pendência pode exigir aprovação e estar vencida.

A fila ordena primeiro os vencidos; depois, registros com prazo, data/hora, prioridade de fila e antiguidade, com desempate estável. Datas sem horário permanecem válidas até o fim do dia em Brasília; prazos sem data formal não são inventados. Próximos três dias considera até 72 horas para prazos com horário e até o terceiro dia seguinte para datas sem horário.

Prioridade de fila aproveita prioridade de chamado e risco/severidade de mudança/incidente. Ação corretiva ineficaz recebe destaque para retomada. Essa ordenação não altera o risco, o SLA ou a classificação gravados na origem.

Programação futura é identificada como **Programado · aguarde a data**. Janela de mudança encerrada aparece como **Janela encerrada · revisar**. Conferir continua disponível para consultar o contexto; iniciar, aprovar ou encerrar continua sujeito às validações da origem. Disponível para tratativa não significa autorização automática para executar a ação final.

Telas vazias e falhas são distintas. Uma falha ou negativa de acesso limpa a lista anterior; não é apresentada como ausência de trabalho. Respostas antigas de consultas concorrentes são descartadas. Busca e filtros não são armazenados em localStorage. Na entrada da rota, o estado anterior é limpo; ao retomar a janela após pelo menos 30 segundos, a Central atualiza se estiver visível. Há também atualização manual.

## Pendências incluídas

| Origem | Minha fila | Departamento |
|---|---|---|
| Liberação de acessos por chamado | Aprovação pelo coordenador atual do destino; execução aprovada atribuída ao usuário | Aprovações do próprio coordenador e execução da equipe nos módulos autorizados |
| Chamados comuns | Atribuídos ao usuário; solicitação própria aguardando informações quando essa dependência foi marcada explicitamente | Chamados abertos da área, incluindo triagem sem responsável, com permissão de Chamados |
| RH | Avisos atribuídos aguardando data/execução ou conclusão da tratativa | Avisos da área autorizada, sem ampliar sua visibilidade |
| Mudanças | Aprovação designada, revisão administrativa de alto risco, planejamento/agendamento/execução do executor e validação do validador | Etapas pendentes da própria área, com permissão de Mudanças |
| Problemas | Investigação, definição de ações e início de monitoramento que dependem do responsável | Tratativas da área, com permissão de Problemas |
| Ações corretivas | Execução do responsável ou verificação do verificador, somente no ciclo atual | Ações do ciclo atual de problemas com plano aberto |
| Eficácia de problemas | Monitoramento atribuído ao verificador, com a data definida | Monitoramentos da área autorizada |
| Incidentes | Incidentes abertos atribuídos ao usuário, respeitando Incidentes | Incidentes cujos responsáveis pertencem à área, com o módulo liberado |
| Revisões de acesso | Campanhas não concluídas atribuídas ao usuário, com Acessos | Campanhas dos revisores da área, com Acessos |
| Políticas e ciências | Apenas ciências pessoais pendentes de versões publicadas | Não consolida ciências pessoais de outros usuários |
| Conhecimento | Revisão pendente que cabe ao administrador; ações de lições atribuídas ao usuário nos estados editáveis e com Incidentes | Revisões administrativas e ações da área dentro dos módulos autorizados |

Registros concluídos deixam a fila na próxima atualização. Ações de ciclos históricos de problemas não são reaproveitadas como tarefas atuais. Um responsável não recebe como tarefa sua uma ação que está aguardando a verificação de outra pessoa. Chamados estruturados de RH/admissão não são duplicados na fila genérica de chamados.

Filas administrativas podem aparecer para o administrador mesmo sem atribuição nominal, porque a revisão já depende desse papel. Execução e validação designadas continuam pertencendo às pessoas definidas na origem; não passam ao administrador por aparecerem na Central.

Solicitações avulsas de acesso, filas de backups, patrimônio e notificações por e-mail não são agregadas nesta etapa. Não há novos estados, responsáveis ou prazos definidos pela Central. Ela não cria tarefas genéricas nem substitui os módulos existentes.

## Segurança e visão do departamento

A API fica em `/api/v1/auth/work-center`, com autenticação obrigatória, validação de sessão/senha e privilégios reconstruídos do banco pelas rotinas existentes. O usuário e seu departamento vêm do cadastro, não de parâmetros de URL.

**Meu departamento** exige administrador ou `Department.ManagerUserId` igual ao usuário ativo no próprio departamento. Ser operador de um módulo ou responsável por uma tarefa não concede essa visão. A leitura continua limitada aos módulos já liberados. Mesmo o administrador vê nesse modo o departamento ao qual está cadastrado; não é uma consolidação automática de toda a empresa.

Aprovação de admissão continua disponível ao coordenador sem exigir o módulo administrativo de Acessos, seguindo o fluxo já aprovado. Isso não concede consulta aos demais cadastros de acessos. Pendências pessoais de ciência e resposta a chamado próprio também preservam seus acessos autenticados existentes.

Filtros não autorizados não revelam dados. A interface oferece as áreas compatíveis com as permissões. A fila não copia relatos, anexos, senhas, conexões ou evidências confidenciais: apresenta identificação, etapa, responsável e prazo necessários à navegação.

A Central é somente leitura. Consultar não aprova, não marca tarefa como executada, não confirma ciência e não altera qualquer estado. Ao abrir uma ciência pelo link, há uma escolha explícita de consultar o documento; a consulta e confirmação continuam no fluxo original. Autorizações são novamente verificadas no destino, evitando que um link substitua a aprovação ou a verificação independente.

Consultas usam snapshot de leitura para manter a consistência dos contadores e da página. Agregação, busca, ordenação e paginação são executadas no servidor. As respostas usam `no-store`. O desempenho no banco real deve ser validado com o volume de homologação; esta entrega não cria índices ou altera o esquema.

## Padronização visual desta etapa

A Central usa espaçamento e hierarquia visual consistentes, cards adaptados ao celular, tabela responsiva, textos e ícones acompanhando as cores, identificação do registro nos botões de conferência e foco visível por teclado.

O primeiro conjunto de diálogos padronizados abrange Chamados, RH, Admissão/Liberação de Acessos, Mudanças e Problemas, com rótulos, espaçamento de formulários, mensagens e botões consistentes. O CSS é compartilhado e não altera as regras desses fluxos.

O módulo de riscos, controles e evidências permanece como etapa posterior. Esta versão melhora o acompanhamento operacional e preserva a geração de evidências nos processos existentes.

## Instalação

**Sem migration nova.** O projeto e o banco devem estar atualizados até a 1.21.0-rc.1, incluindo `20261024202004_AddProblemManagement`. Não gere migration vazia. Não há novas variáveis de ambiente ou credenciais para configurar.

Depois de validar a versão anterior, extraia os arquivos completos na raiz do projeto e execute:

```powershell
cd C:\projetos\SGA_Corporativo
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\Publish-Azure.ps1 -Slot homolog
```

Execute o comando de deploy impresso pelo script, mantendo `--slot homolog`. Confira versão 1.22.0-rc.1 e faça novo login. Minha Central de Trabalho será a entrada padrão; links diretos válidos continuam funcionando e Visão Geral permanece disponível.

Após aprovação, promova o mesmo ZIP de publicação para o ambiente da equipe. O banco desse ambiente também precisa das migrations anteriores; esta versão não acrescenta uma nova. Nenhuma publicação Azure foi feita durante a preparação.

## Roteiro de homologação

1. Entrar como funcionário sem módulos administrativos: Central disponível, sem exposição de tarefas de outros usuários; ciências próprias e dependência explícita de resposta a chamado podem aparecer.
2. Como coordenador, abrir a fila de aprovação de admissão e navegar ao chamado correto. Conferir que não ganhou acesso aos demais cadastros de Acessos.
3. Comparar funcionário comum com coordenador e administrador: Meu departamento somente para os autorizados. Sem módulo de Incidentes/Problemas/Mudanças, não deve haver dados dessas áreas.
4. Atribuir chamado, mudança, incidente e ação corretiva à conta de teste. Conferir identificação, responsável, prazo e navegação para o registro exato.
5. Enviar ação para verificação de outra pessoa: sai da execução do responsável e aparece para o verificador. Histórico de ciclo anterior não volta à fila.
6. Confirmar ciência ou concluir uma tratativa na origem; atualizar a Central e conferir a saída. Confirmar que o clique em Conferir não executou nem aprovou nada automaticamente.
7. Testar cards, abas, busca, área, prazo, paginação, filtro sem resultados e limpeza de filtros. Contadores de panorama não devem ser somados aos de prazos.
8. Conferir datas sem horário no próprio dia, vencidas no dia seguinte, programações futuras e janelas encerradas. Nenhum prazo deve ser criado onde a origem não o define.
9. Retirar a permissão de um módulo ou trocar o coordenador; atualizar e conferir a retirada dos dados/visão departamental. Testar acesso direto ao endpoint com conta sem autorização para departamento.
10. Testar teclado e tela móvel. Em indisponibilidade da API, a tela deve mostrar falha e limpar os dados anteriores, em vez de indicar que está tudo em dia.
11. Conferir formulários dos fluxos padronizados e regressão do login, troca obrigatória de senha, links diretos e Visão Geral.

## Verificações internas

Build .NET sem erros/avisos; build SAPUI5 concluído; XML e JavaScript verificados; 53 verificações de filtragem por pessoa/módulo/departamento, papel do coordenador, eficácia por ciclo, datas, ordenação e tradução de consultas PostgreSQL. Testes em navegador real com APIs simuladas cobriram cards, abas, origem exata, modo departamental, perda de autorização, estados vazio/erro, teclado e ausência de rolagem horizontal no celular. Inspeção visual feita com dados fictícios.

Nenhuma alteração de modelo de domínio ou infraestrutura foi incluída. Autenticação real, transações de leitura e desempenho ainda devem ser validados na Azure; não foi executada uma homologação real do banco durante a preparação.
