# SGA 1.21.0-rc.1 — Problemas, Ações Corretivas e navegação

## Navegação por áreas

| Categoria | Páginas |
|---|---|
| Meu Espaço | Central de Aplicações, Meus Chamados, Minhas Ciências, Conhecimento e Lições |
| Controle de Acessos | Usuários, Departamentos e Cargos, Sistemas e Perfis de Acesso, Solicitações, Acessos Temporários, Revisões, Pendências |
| Patrimônio | Notebooks e Custódia, Softwares Homologados |
| Atendimento e Operações | Gestão de Chamados, Alertas de SLA, Gestão de Mudanças, Problemas e Ações Corretivas, Backups |
| Governança e Segurança | Incidentes, Políticas e Procedimentos, Acompanhamento das Ciências, Trilha de Auditoria |
| Administração | Módulos por Usuário, Categorias, Prioridades/SLA, Calendários, Gestores, Deploys · Prévia |

Visão Geral permanece como entrada direta; Sair permanece fixo. Categorias começam recolhidas e são abertas pelo título. A seleção de página abre seu grupo e recolhe os demais; navegação por link direto também expande a categoria correspondente. No celular, tocar a categoria mantém o menu aberto para escolher o destino; escolher a página recolhe a barra lateral.

Permissões existentes continuam sendo aplicadas nos itens e nas rotas/API. Grupos sem itens autorizados ficam ocultos. Softwares Homologados continua tendo a consulta autenticada que já possuía: sua presença em Patrimônio não concede Notebooks. Meus chamados continua disponível aos usuários autenticados elegíveis, inclusive coordenadores sem módulo administrativo de Chamados. A organização dos menus não altera o banco por si só.

## Problemas e Ações Corretivas

Módulo independente `Problems`, começando desabilitado para contas comuns; administrador tem acesso global. Operadores consultam os registros do seu departamento. Responsáveis e verificadores precisam estar ativos, com login e módulo liberado no departamento executor.

Problema registra sintomas, impacto, responsável pela investigação e verificador independente. São pessoas diferentes. Responsabilidade principal e identificação são fixadas na abertura; correções de análise seguem as etapas autorizadas e ficam no histórico. Não existe exclusão física pela API.

### Tratamento

- **Registrado:** registro inicial de falha recorrente ou causa que precisa ser investigada.
- **Em investigação:** registrar causa raiz, evidências da análise, contorno (ou justificar não aplicável) e lições aprendidas. Os quatro campos são obrigatórios.
- **Plano de ações:** investigação concluída; cadastrar ações individuais com executor, verificador diferente, prazo e procedimento/critérios de eficácia. Até 100 ações por ciclo.
- **Em monitoramento:** permitido somente com pelo menos uma ação e todas as ações do ciclo eficazes. Define-se uma data de verificação, igual ou posterior ao dia atual em Brasília, conforme a política da organização.
- **Encerrado:** apenas o verificador designado do problema encerra, com evidência de eficácia do conjunto e após alcançar a data definida.
- **Cancelado:** administrador pode cancelar registros iniciais/em investigação, com justificativa. Não é uma alternativa para apagar planos de ações em andamento.

Responsável do problema ou administrador conduz investigação, planejamento e monitoramento. Cada ação é executada somente por seu executor e verificada somente por seu verificador. Administrador não substitui automaticamente a verificação final do problema nem a verificação das ações.

### Ações e eficácia

Planejada → Em execução → Aguardando verificação → Eficaz ou Ineficaz. Cada submissão e verificação exige evidência textual. Ação Ineficaz deve ser retomada pelo executor, com novas evidências e nova verificação independente. A retomada limpa os campos correntes da tentativa anterior; seus snapshots permanecem no histórico.

Monitoramento e encerramento são bloqueados enquanto houver qualquer ação atual que não esteja Eficaz, inclusive ações em verificação ou ineficazes. Não existe conclusão automática baseada apenas no envio de evidência pelo executor.

Ações em aberto são consideradas vencidas após seu prazo, inclusive enquanto aguardam verificação. Prazo deve estar entre o dia atual e três anos; o prazo original é preservado nesta etapa, sem reprogramação silenciosa.

### Recorrência e ciclos

Responsável, verificador do problema ou administrador pode registrar recorrência quando houver plano de ações, monitoramento ou encerramento. Evidência da recorrência é obrigatória. Incrementa o ciclo e retorna à investigação; limpa as conclusões correntes para exigir nova análise. Ações anteriores ficam históricas e não podem ser executadas ou reaproveitadas como evidência do novo ciclo. Mesmo que todas as ações antigas fossem eficazes, o novo ciclo exige sua própria investigação e suas próprias ações.

A história de cada etapa guarda snapshot do problema e, quando aplicável, da ação. A consulta histórica permite ler causas, contornos, lições e evidências anteriores. Não edita registros passados. São exibidas as 1.000 ações mais recentes, com aviso de limite; todos os dados permanecem no banco. O ciclo atual tem no máximo 100 ações e não é omitido por essa paginação histórica. A linha do tempo apresenta até 500 entradas recentes, com aviso de limite.

### Registros relacionados e conhecimento

Problemas podem relacionar até 200 chamados comuns, incidentes e mudanças, com seleção de registros cadastrados e pesquisa de até 100 resultados por consulta. A seleção e cada acesso conferem o escopo e as permissões do módulo de origem. Sem permissão, o vínculo não revela título/conteúdo nem é apresentado como contador de registros restritos.

Chamados de RH e liberação de acessos são excluídos desse vínculo. Mudanças novas relacionadas precisam ter aprovação registrada; rascunhos, pendências, reprovadas e canceladas não são selecionáveis. O vínculo é do problema, não de uma ação individual. Não encerra, aprova ou executa nenhum dos registros relacionados. Se uma mudança voltar a rascunho posteriormente, seu estado deve ser acompanhado no módulo de Mudanças; o vínculo histórico não substitui a nova aprovação.

As telas de chamados, incidentes e mudanças mostram os problemas relacionados apenas para usuários com Problemas e escopo correspondente. Não há cópia automática de relatos, anexos ou informações sigilosas.

Lições aprendidas ficam no problema e no histórico. O botão da base de conhecimento permite usar o processo existente de criação/revisão/publicação. Não há publicação automática de artigos ou lições. Para incidentes relacionados, o registro de lições do próprio módulo de Incidentes continua disponível.

Evidências aceitas: texto e links HTTPS sem credenciais embutidas. O servidor não baixa esses links nem verifica o conteúdo do repositório de origem. Este módulo não recebe anexos binários nesta etapa; podem ser mantidos no chamado ou repositório corporativo e referenciados com a devida permissão.

## Painel e integridade

Cards por estado, ações vencidas, verificações pendentes, recorrências e monitoramentos a verificar. Gráficos por situação do problema e das ações de ciclos atuais em problemas abertos. Indicadores aplicam os filtros e o escopo a todos os registros; lista paginada em 30 itens. Recorrência é a quantidade de novos ciclos explicitamente registrados, não uma inferência automática por semelhança textual.

Comandos transacionais bloqueiam o problema antes de mudar ações, vínculos ou estado. Revisão otimista do problema e da ação impede atualizações concorrentes desatualizadas. O encerramento consulta todas as ações do ciclo no banco. As transações e a concorrência com PostgreSQL real permanecem para validação em homologação.

## Implantação

Pré-requisito: 1.20.0-rc.1 com migration `20261024195859_AddChangeManagement` aplicada. Esta entrega inclui `20261024202004_AddProblemManagement`, Designer, snapshot e SQL idempotente `docs/SGA-1.21.0-rc.1-Migration.sql`.

O SQL adiciona `auth_module_access.Problems` com false para contas comuns e quatro tabelas de problemas, ações, vínculos e histórico, com índices, FKs e constraints. Não muda credenciais ou variáveis de ambiente.

Após validar a versão anterior, extraia na raiz, aplique o SQL integralmente no banco de homologação e prepare a publicação:

```powershell
cd C:\projetos\SGA_Corporativo
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\Publish-Azure.ps1 -Slot homolog
```

Execute o comando de deploy impresso, mantendo `--slot homolog`. Confira a versão 1.21.0-rc.1. Após aprovação, promova o mesmo ZIP de publicação para o ambiente da equipe; aplique o SQL se o banco for distinto. Nenhum deploy Azure é realizado automaticamente por esta entrega.

## Roteiro de homologação

1. Verificar menu com administrador e usuário limitado a Notebooks: categorias recolhidas, itens sem autorização ocultos, Patrimônio abre pelo título e seus destinos funcionam. Conferir também navegação por links diretos e celular.
2. Liberar Problemas para duas pessoas do mesmo departamento. Criar problema com responsável A e verificador B. Outra pessoa sem módulo/fora do departamento não deve obter acesso pela API.
3. Registrar causa, evidências, contorno e lições; abrir plano; cadastrar duas ações com executor e verificador independentes.
4. A inicia e envia evidência. Tentar encerrar o problema antes da verificação: bloquear. B marca uma ação Ineficaz; confirmar que monitoramento continua bloqueado.
5. A retoma, envia nova evidência; B verifica ambas como Eficazes. Iniciar monitoramento para hoje ou uma data futura conforme o teste desejado.
6. Antes da data, encerramento deve ser bloqueado. Na data, apenas B encerra com evidências do conjunto.
7. Registrar recorrência: ciclo incrementa, investigação corrente limpa, ações antigas históricas e novas ações obrigatórias. Conferir snapshots e auditoria.
8. Relacionar chamado, incidente e mudança aprovada. Conferir seleção, links de ida/volta e ausência de conteúdo para contas sem permissão de origem. RH/liberação de acessos não devem ser oferecidos.
9. Testar duas atualizações simultâneas e tentativa com revisão antiga; conferir conflito sem alterações parciais.
10. Regressão: menus de Acessos, Patrimônio, Chamados, Mudanças, Políticas/ciências e Auditoria devem continuar acessíveis conforme a permissão.

## Verificações internas

Build .NET sem erros/avisos e SAPUI5 concluído; 46 verificações de regras, eficácia por ciclo, prazos, recorrência, escopo e tradução de consultas PostgreSQL; testes de navegador com APIs simuladas para registro, investigação e abertura de plano. Navegação categorizada testada com permissão limitada, abertura de grupo sem navegar, destino filho e expansão do grupo por rota direta. Essas verificações não substituem testes de permissões, banco, transações e concorrência na Azure.
