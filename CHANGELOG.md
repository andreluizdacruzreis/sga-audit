## 1.31.0-rc.1 — Inventário físico e conciliação

- Campanhas com escopo por departamento gestor e localização, inventariante, conferente independente e prazo.
- Dados de referência preservados na abertura, sem alterar ativos, reservas, custódias ou manutenções.
- Conferência manual por patrimônio/série, condição física e responsável observado; fotos opcionais.
- Divergências, itens não localizados e encontrados sem cadastro com plano aprovado, execução registrada e validação final.
- Reconferência explícita de ativos alterados após validação, antes da conclusão da campanha.
- Cards, gráficos de progresso/situação, filtros, paginação e histórico de decisões por item.
- Até três fotos PNG/JPEG opcionais por item, com limite de 5 MB cada, hash e download autenticado.
- Segregação entre inventariante e conferente, revisões de concorrência e acesso restrito aos responsáveis/administração.

## 1.30.0-rc.1 — Aquisição, garantia e manutenção de ativos

- Fornecedor, referência de compra, data de aquisição, valor em BRL e validade da garantia, sem inventar dados legados.
- Manutenção vinculada a chamado em atendimento, com defeito, responsável, prazo, diagnóstico, assistência, serviço, evidência e custo.
- Serviço submetido a conferência independente: aprovação disponibiliza; reprovação mantém manutenção e permite retrabalho.
- Bloqueios de reserva, entrega, liberação manual e encerramento de chamado enquanto a manutenção estiver aberta.
- Cancelamento somente antes de registrar serviço, sem liberar automaticamente o equipamento.
- Histórico auditado no ativo, manutenção e nota interna no chamado; permissões e proteção de informações preservadas.
- Cards de garantias próximas do vencimento, manutenções, conferências e atrasos; gráfico de custo e contagens por ativo.

## 1.29.0-rc.1 — Inventário de ativos e governança

- Evolução do inventário físico existente sem duplicar patrimônios, custódias ou termos.
- Departamento gestor e responsável pela gestão, distintos do usuário em custódia.
- Criticidade e classificação da informação explícitas; dados antigos não classificados.
- Cards, distribuição por tipo e filtros combinados por situação, tipo, departamento e pendências.
- Consulta paginada da trilha cadastral e de movimentações, restrita ao módulo Patrimônio.
- Dados de governança ocultos na consulta pessoal; respostas sem cache.
- Pendências de liberação patrimonial identificadas no estoque e fora das novas entregas na tela.

## 1.28.0-rc.1 — Não conformidades e planos de ação
- Avaliações confirmadas com desvio podem originar uma tratativa vinculada em Problemas, com confirmação do compartilhamento das descrições.
- Registro do esperado, observado, impacto, prazo, investigação e verificação independente, sem copiar anexos ou modificar a avaliação original.
- Vínculo explícito de nova avaliação confirmada após a eficácia; desvio persistente encaminhado para retomada da investigação.
- Um vínculo por avaliação, com histórico, concorrência e restrições de exclusão no banco.
- Filtro de origem em Problemas, navegação autorizada nos dois sentidos e pendências nas centrais.
- Retomada de tratativa cancelada preservando o ciclo anterior; nenhuma alteração para cancelamento de problemas comuns.
- Arquivamento bloqueado enquanto houver acompanhamento aberto; critérios retirados não recebem novas retomadas da antiga tratativa.
- Gráficos de Problemas com raiz única para evitar repetição em atualizações sucessivas.
- Migration AddControlFindings e SQLs incremental/acumulado em UTF-8 sem BOM.

## 1.27.0-rc.1 — Matriz de Controles e Evidências
- Controles de acessos, pessoas, patrimônio e políticas com objetivo, periodicidade, responsável e revisor independente.
- Avaliações por ciclo: preparação, proposta, revisão, devolução e classificação confirmada com justificativa.
- Vínculos autorizados a chamados, campanhas, termos e versões de políticas, com referência de integridade da submissão.
- Bloqueio de revisão diante de fontes alteradas, indisponíveis ou sem autorização do revisor.
- Histórico por ciclo, reatribuição controlada e arquivamento sem eliminação das evidências.
- Cards, gráficos, pesquisa, categorias, paginação e visualização responsiva.
- Pendências e próximas revisões na Central de Trabalho e no painel de Conformidade.
- Migração AddComplianceControlMatrix, com SQL incremental/acumulado em UTF-8 sem BOM.
- Corrigida repetição dos gráficos da Conformidade em atualizações sucessivas.

## 1.26.0-rc.1 — Central de Conformidade
- Painel com cards, gráficos de áreas e prazos, e até oito prioridades vinculadas à origem.
- Visão pessoal e visão departamental restrita a coordenadores/administradores, sem ampliar permissões.
- Revisões documentais publicadas e efetivas integradas à Central de Trabalho.
- Escopo e área preservados ao abrir a fila; abertura direta da revisão documental.
- Consultas agregadas no servidor, leitura consistente, respostas sem cache e limpeza de conteúdo após falha.
- Sem nova migration; mantém a correção visual dos pop-ups da 1.25.1.

## 1.25.1-rc.1 — Espaçamento dos pop-ups
- Recuo interno consistente de 20px no desktop e 16px em telas pequenas.
- Corrigida a soma de largura integral com margens nos formulários das janelas.
- Preservados os componentes internos e o espaçamento padrão das mensagens do UI5.
- Correção visual, sem alterações de banco ou regras de autorização.

## 1.25.0-rc.1 — Desligamento seguro e devolução patrimonial
- Checklist confidencial de desligamento com bloqueio lógico independente da devolução física.
- Recolhimentos delegados, termo de devolução, assinatura anexada e histórico por equipamento.
- Quarentena e conferência humana do tratamento de dados antes da reutilização.
- Política publicada vigente, responsável e revisão de privacidade; preservação com liberação por outra autoridade.
- Exceções com dupla conferência, acompanhamento e evidências preservadas na conclusão/reabertura.
- Pendências na Central de Trabalho, cards responsivos e SQL acumulado oficial para homologação.

## 1.24.0-rc.1 — Checklist de admissão por departamento
- Modelos versionados por departamento, com regras preservadas em cada nova admissão.
- Cards, progresso rotulado, filtros, responsáveis, prazos e evidências por etapa, com layout responsivo.
- Conferência automática de autorização, provisionamento, patrimônio, termos anexados e ciências vigentes.
- Conferências manuais com evidência e anexo do chamado; atribuição de responsáveis e prazo.
- Exceções com solicitante e aprovador distintos, justificativas e auditoria, sem contornar aprovação/provisionamento/entrega.
- Bloqueio de conclusão com pendências obrigatórias, preservação das evidências na auditoria e nova conferência na reabertura.
- Pendências e decisões de exceção integradas à Central de Trabalho.

## 1.23.0-rc.1 — Patrimônio na admissão
- Inventário de notebooks, desktops, celulares/telefones, monitores, tablets, periféricos e outros equipamentos, com localização.
- Uma ou mais reservas de equipamentos no chamado de admissão, independentes dos acessos solicitados.
- Entrega explícita com custódia, termo, rastreabilidade, substituição e cancelamento justificado; pendências na Central de Trabalho.
- Proteção contra dupla reserva/entrega e conclusão com reservas pendentes. Históricos e documentos anteriores preservados.
- Correção consolidada das dependências de Problemas da Central de Trabalho, como na versão 1.22.1-rc.1.

# SGA — Histórico de versões

## 1.18.0-rc.1 — 24/10/2026
- Categorias de RH para desligamento e férias, com colaborador e data efetiva obrigatórios.
- Execução explícita na tratativa, prévia versionada e confirmação de e-mail.
- Inativação/revogação ou suspensão, invalidação das sessões e cancelamento de solicitações abertas.
- Resolução condicionada à execução consistente; fila de RH por data e proteção de informações.
- Retomada manual de vínculos suspensos elegíveis e auditoria por operação.
- Migration AddHrTicketMovements e SQL incremental sobre 1.17.0-rc.1.

## 1.17.0-rc.1 — 24/10/2026
- Base de conhecimento e lições aprendidas vinculadas a incidentes, com pesquisa, cards e visão por situação/categoria.
- Artigos de apoio, públicos autorizados, rascunho/revisão/publicação e preservação das versões anteriores.
- Lições restritas a Incidentes: causa, aprendizado, plano de melhoria, responsável, prazo, privacidade e eficácia.
- Revisão administrativa de privacidade/público antes de publicar; arquivamento e restauração em nova versão.
- Artigo a partir de chamado resolvido e referência versionada no histórico interno.
- Migration AddKnowledgeAndLessons e SQL incremental. Sprints/projetos fora desta entrega.

## 1.15.0-rc.1 — 23/10/2026
- Cards compactos por estado com filtro ao clicar e opção de limpar filtros.
- Gráficos de distribuição por estado e cumprimento de SLA de resolução.
- Indicadores existentes preservados, com totais de todos os registros autorizados nos filtros.
- Tratamento explícito de ausência de dados e organização responsiva dos indicadores.
- Sem nova migration. Incremental sobre 1.14.0-rc.1.

## 1.14.0-rc.1 — 23/10/2026
- Alertas internos de primeira resposta e resolução: prevenção, vencimento e escalonamento por minutos de atendimento.
- Fila do departamento, contador pessoal e leitura individual sem encerrar o chamado.
- Gestor de departamento para escalonamento, destinatários autorizados e fallback administrativo auditado.
- Worker periódico, coordenação PostgreSQL entre instâncias, deduplicação por ciclo/meta/destinatário e monitoramento da última varredura.
- Configuração opt-in no SLA; regras e chamados anteriores preservados.
- Migration AddTicketSlaAlerts e SQL incremental para homologação incluídos. Backups pausados.

## 1.13.0-rc.1 — 23/10/2026
- Calendários de atendimento com dias, intervalo diário, zona de Brasília e datas explícitas de fechamento.
- Vínculo de calendário à regra de SLA e cópia da versão aplicada no chamado.
- Pausa explícita e justificada da resolução, autorizada por regra, com retomada e crédito de tempo de atendimento.
- Bloqueio de pausa de meta vencida e preservação da primeira resposta.
- Card de pausados, indicação do prazo provisório e trilha de auditoria.
- Migration AddTicketBusinessCalendars e SQL incremental para homologação incluídos.
- Regras anteriores mantidas em 24 × 7 sem autorização de pausa. Backups pausados.

## 1.12.0-rc.1 — 23/10/2026
- Matriz de impacto × urgência e triagem autorizada para cálculo de prioridade.
- Metas de primeira resposta e resolução por prioridade, categoria ou departamento, com fallback geral.
- Snapshot e revisão de SLA por chamado; aplicação explícita auditada sem reiniciar o relógio.
- Primeira resposta por início formal ou resposta pública da equipe; cards e identificação de legados.
- Migration AddTicketSlaPolicies e SQL incremental para homologação Azure incluídos.
- Publicador verifica telas no preload; aplicação solicita revalidação dos arquivos estáticos próprios.
- Validação funcional na Azure homolog e promoção do mesmo ZIP após aprovação. Backups pausados.

## 1.11.0-rc.1 — 23/10/2026
- Categorias de chamados administráveis, globais ou por departamento, com ativação e auditoria.
- Categoria pode criar um incidente vinculado, com tipo, severidade e responsável autorizado.
- Criação transacional, proteção contra reenvio e um incidente por chamado.
- Reclassificação explícita e navegação entre registros respeitando as permissões; notas e anexos internos não são copiados.
- Estados independentes e histórico preservado ao mudar a classificação.
- Migration AddTicketIncidentCategories incluída. Backups permanecem pausados.

## 1.10.0-rc.1 — 22/10/2026
- Modo explícito Temporary: geração em diretório privado do servidor e download autenticado para o computador, sem Azure Blob Storage.
- Instância única obrigatória para esse modo; retenção padrão de 2 horas, limite inicial de 512 MB por arquivo e 1 GB reservado para arquivos prontos.
- Verificação de espaço livre, limpeza de órfãos e reconciliação de arquivos perdidos após troca da instância; histórico e permissões preservados.
- Interface informa disponibilidade do executor, validade e indisponibilidade de arquivos temporários; evita downloads simultâneos pela mesma tela.
- Publicador inclui scripts para preparar pg_dump/pg_restore 16 no Ubuntu 24.04 após recriações da instância, sem bloquear a inicialização da API.
- Nenhuma migration nova; Storage permanece opcional para uma etapa futura.

## 1.9.0-rc.1 — 22/10/2026
- Central de Aplicações: cadastro administrativo, categorias, busca, destaques, ativação/inativação e auditoria; consulta para funcionários autenticados.
- URLs HTTPS sem credenciais; abertura em nova aba. Não altera as permissões dos sistemas externos.
- Central de Deploys: protótipo visual administrativo, com dados ilustrativos e seleção local do nome/tamanho do ZIP, sem envio ou execução.
- Nova apresentação do login, navegação recolhível, dashboard e cards; identidade SGA e versão visíveis.
- Publicador ZIP com parâmetro opcional de slot. Mantém o runtime .NET 10 existente.
- Migration AddCompanyApplications incluída. O executor de backups PostgreSQL segue pendente de validação no Azure.

# SGA — Sistema de Gestão e Auditoria

## 1.8.0-rc.2 — 2026-10-21

- Cadastro por campos separados: servidor, porta, banco, usuário e senha, restrito ao administrador.
- Credenciais criptografadas com AES-256-GCM e chave externa, identificador de chave e suporte à rotação.
- Senha não devolvida à tela; vazio preserva e valor preenchido substitui.
- Cadastros anteriores por referência preservados até a conversão explícita.
- Inicialização idempotente da chave local em User Secrets e nova migration aditiva.

## 1.8.0-rc.1 — 2026-10-21

- Bancos sob demanda na Gestão de Backups para Azure PostgreSQL Flexible Server.
- Referências a conexões do ambiente; configuração restrita a SGA.Admin.
- Permissões por banco para solicitar e baixar; fila persistente e auditoria.
- pg_dump, arquivos privados, SHA-256, validade e download autenticado em stream.
- Desenvolvimento com pasta privada; Azure com Blob e identidade gerenciada.
- Migration, SQL idempotente, guia e Dockerfile opcional.
- Base: cópia enviada pelo usuário na versão 1.7.0-rc.2, com chamados validados.
