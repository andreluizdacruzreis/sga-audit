# SGA 1.20.0-rc.1 — Gestão de Mudanças

Controle de mudanças manuais, conectado aos chamados, desde o planejamento até a validação. O módulo documenta o processo: não executa comandos, backups, instalações ou deploys e não envia notificações por e-mail.

## Painel

Cards filtráveis de rascunhos, pendências de aprovação, aprovadas, agendadas, em execução, aguardando validação e concluídas; gráficos quantitativos por situação e resultado; calendário mensal e agenda diária das janelas; lista paginada com sistema, ambiente, risco, janela, executor e resultado.

Indicadores consideram todos os registros acessíveis nos filtros, não só a página. O mês filtra o calendário, sem limitar os indicadores/lista. O calendário apresenta até 500 registros por mês, com aviso de limite; a verificação de conflito consulta todos os registros, sem esse limite. Dias com múltiplos registros priorizam a marcação de execução, depois agendamento e demais estados. Horários de consulta são exibidos em Brasília; o formulário usa o horário do navegador e envia datas com offset UTC.

## Acesso e participantes

Novo módulo independente `Changes`, sem herdar a permissão de Chamados. Contas comuns começam sem essa permissão; o administrador tem acesso global. Operadores com o módulo veem os registros do próprio departamento. Ser participante de um chamado não concede acesso a mudanças de outros departamentos.

Executor, aprovador operacional e validador são usuários ativos com login e módulo de Mudanças no mesmo departamento executor. O departamento do registro é determinado pelo executor na criação e não muda posteriormente. Solicitante/executor não pode aprovar a própria mudança. O validador deve ser diferente do executor; pode ser o mesmo aprovador operacional.

Para risco Alto/Crítico, além da aprovação operacional exige-se uma revisão por administrador diferente de solicitante, executor e aprovador. O administrador não substitui automaticamente a aprovação operacional. As duas aprovações podem ocorrer em qualquer ordem, mas ambas devem estar registradas antes de agendar. No início, a revisão administrativa precisa continuar elegível. A classificação de risco deriva de impacto × probabilidade (1 a 3): 1–2 Baixo, 3–4 Moderado, 6 Alto e 9 Crítico.

Permissões e elegibilidade são conferidas no servidor. Remoção de módulo ou inativação bloqueia ações futuras; o vínculo de responsável não concede permissões. Cadastros anteriores de coordenadores e licenças permanecem preservados.

## Planejamento

Campos obrigatórios: título, categoria, tipo, sistema/recurso, ambiente, descrição, motivo/benefício, escopo, executor/aprovador/validador, janela de até sete dias, impacto, probabilidade, avaliação de riscos, plano de backup ou justificativa de não aplicabilidade, passos de execução, validação, rollback e comunicação.

Categorias: aplicação, banco, infraestrutura, rede, segurança, instalação e outros. Tipos: Normal ou Emergencial. Emergência exige justificativa adicional e segue as mesmas aprovações: não é um atalho para execução sem autorização.

O backup pode ser marcado obrigatório. Nesse caso o início exige evidência textual do backup realizado. O campo não executa nem verifica um backup automaticamente. Comunicação também é um plano registrado, não disparo automático.

## Estados e execução

1. **Rascunho:** planejamento editável pelo solicitante, executor ou administrador.
2. **Aguardando aprovação:** plano congelado; responsáveis analisam o escopo e a janela.
3. **Aprovada:** aprovações suficientes registradas; ainda não executável.
4. **Agendada:** janela confirmada após verificar conflito de sistema/ambiente.
5. **Em execução:** executor inicia somente dentro da janela; pode registrar etapas e evidências.
6. **Aguardando validação:** executor conclui com Sucesso, Falha ou Rollback, e evidência.
7. **Concluída:** validador confirma o resultado e registra evidência. Se divergir, encerra como Falha, preservando o relato anterior no histórico. Correções exigem outra mudança aprovada.

Reprovação e cancelamento são registrados com justificativa. Depois de iniciada, a mudança não pode ser apagada por cancelamento: precisa registrar o resultado e passar pela validação. Reabertura informal de execução não existe nesta etapa.

Revisar uma mudança pendente/aprovada/agendada/reprovada retorna a Rascunho, invalida ambas as aprovações e desfaz o agendamento. Salvar o planejamento incrementa sua versão. Nova submissão e novas aprovações são obrigatórias, inclusive para mudar a janela. Histórico e auditoria preservam as etapas anteriores.

Execução que ultrapassar a janela pode registrar conclusão, mas aparece como extrapolação enquanto estiver em execução. O registro não deve ser iniciado retroativamente: janela expirada exige revisão/aprovação. Uma execução ativa também bloqueia o início de outra para o mesmo sistema e ambiente, mesmo que extrapole sua janela original.

## Conflitos e concorrência

O agendamento impede sobreposição estrita de janelas Agendadas/Em execução para o mesmo sistema e ambiente, independentemente do departamento. Janelas adjacentes são permitidas. Rascunhos/pendências/aprovadas não reservam janela; o compromisso nasce ao agendar. Mudanças em sistemas distintos ou ambientes distintos não são automaticamente consideradas conflitantes nesta versão; dependências cruzadas devem constar na análise de risco.

O calendário mostra somente o escopo autorizado. Conflito com registro de outro departamento informa que há conflito, sem revelar seus detalhes. Um advisory lock transacional serializa agendamento/início; revisão do registro impede atualização concorrente desatualizada. Não foram executados testes simultâneos em PostgreSQL Azure durante a preparação: inclua-os na homologação.

## Chamados e evidências

Em chamado comum sob gestão autorizada, usuários que também possuem Mudanças podem usar **Planejar mudança vinculada**. O vínculo é imutável e não copia descrição, anexos ou notas. Avisos de RH e liberações de acessos são excluídos desse atalho.

O chamado recebe entradas internas na submissão, término da execução e validação. Não muda automaticamente de estado nem é encerrado junto com a mudança. A mudança apresenta acesso ao chamado apenas quando o usuário continua autorizado; o chamado lista as mudanças somente quando o usuário possui escopo de Mudanças correspondente.

Evidências aceitas nesta etapa: descrições e links HTTPS sem credenciais embutidas. Os links são consultados pelo usuário, não baixados pelo servidor. Não existe upload de arquivos binários no módulo; use um documento corporativo ou anexo do chamado e registre o link/identificação apropriada. Links não substituem as permissões do repositório de origem.

Cada etapa gera registro imutável, snapshot do planejamento e auditoria. O histórico permite consultar o planejamento daquela etapa em somente leitura. As listas de histórico exibem os 500 registros mais recentes, avisando o limite, e não removem dados anteriores do banco.

## Implantação

Pré-requisito: 1.19.0-rc.1 aplicada, com `20261024182710_AddTicketAccessOnboarding` no banco.

Migration incluída: `20261024195859_AddChangeManagement`. SQL idempotente: `docs/SGA-1.20.0-rc.1-Migration.sql`. Adiciona `auth_module_access.Changes` (false para contas comuns), `change_requests`, `change_entries`, índices, FKs e constraints. Não exige alteração de credenciais ou variáveis de ambiente.

Aplique após concluir a validação da 1.19. Extraia os arquivos na raiz, execute o SQL completo no banco de homologação e prepare a publicação:

```powershell
cd C:\projetos\SGA_Corporativo
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\Publish-Azure.ps1 -Slot homolog
```

Execute o comando de deploy impresso e mantenha `--slot homolog`. Confira versão 1.20.0-rc.1. Depois de aprovar, promova o mesmo ZIP de publicação para o ambiente da equipe e aplique o SQL se o banco for distinto. Nenhuma publicação Azure é feita por este pacote.

## Roteiro de homologação

1. Administrador libera Mudanças para duas pessoas do mesmo departamento. Pessoa A solicita/executa; pessoa B aprova/valida. Sem permissão, menu e API devem ficar bloqueados. Operador de outro departamento não deve ver o registro.
2. Criar mudança Normal com risco Moderado, janela vigente/futura, backup e planos completos. Confirmar Rascunho e ausência de execução.
3. Submeter. Tentar alterar plano e tentar autoaprovar: bloquear. Aprovador B aprova; executor A agenda.
4. Criar outra mudança no mesmo sistema/ambiente e tentar agendar janela sobreposta: bloquear. Testar duas tentativas simultâneas e janelas adjacentes.
5. Antes da janela, tentar iniciar: bloquear. Dentro dela, testar falta de evidência de backup; depois registrar e iniciar corretamente.
6. Registrar etapas e link HTTPS; finalizar com sucesso. Somente B valida. Confirmar resultado, histórico, planejamento histórico e auditoria.
7. Testar conclusão com Falha e Rollback; validação divergente deve encerrar como Falha, sem retornar a execução não aprovada.
8. Criar risco Alto/Crítico com terceira conta administrativa independente. Uma aprovação só não libera agendamento. Confirmar ambas as ordens de aprovação e impedimento de revisão pelo solicitante/executor/aprovador operacional.
9. Após aprovar/agendar, revisar janela. Confirmar retorno a Rascunho, perda das autorizações, preservação do histórico e exigência de nova aprovação.
10. Criar via chamado comum, acompanhar entradas internas e conferir que fechamento/estado dos registros é independente. Sem acesso ao chamado, não deve haver exposição de seu conteúdo.
11. Conferir cards, filtros, paginação, calendário mensal e diário e manutenção dos módulos de RH/liberação de acessos.

## Verificações internas

Build .NET sem erros/avisos; build SAPUI5 concluído; XML/JavaScript verificados; 54 testes de domínio, separação de funções, escopo, contabilização de risco, transições, janelas e tradução de consultas PostgreSQL. Navegador real com APIs simuladas verificou painel, filtros, criação de plano, consulta ao planejamento histórico, submissão e aprovação sem execução automática. EF sem alterações pendentes de modelo. O SQL e as transações não foram executados no banco Azure: permissões reais e concorrência permanecem para homologação.
