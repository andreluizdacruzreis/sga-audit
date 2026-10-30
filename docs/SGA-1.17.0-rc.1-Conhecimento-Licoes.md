# SGA 1.17.0-rc.1 — Conhecimento e lições aprendidas

## Escopo

Dois tipos de conteúdo com propósitos distintos:

- **Artigo de apoio:** problema/contexto, causa, solução/prática, categoria e palavras-chave. Complementa práticas e rotinas; não substitui a aprovação/versionamento de políticas e POPs no módulo de documentos.
- **Lição aprendida:** análise estruturada vinculada a um incidente, com causa, aprendizado, plano de melhoria, responsável, prazo, avaliação de privacidade, verificação de eficácia e evidência. A origem mantém os impactos e demais registros do incidente.

**Fora desta entrega:** sprints, projetos e o fluxo de atualização de sistemas. A pedido do usuário, esse trabalho ficou para um módulo futuro inspirado no OpenProject, após a conclusão dos chamados. Backups e notificações por e-mail permanecem pausados.

## Permissões

| Operação | Quem pode |
|---|---|
| Consultar artigo para toda a empresa | Colaborador autenticado ativo |
| Consultar artigo do departamento | Colaborador do departamento ou administrador |
| Consultar artigo interno | Equipe de Chamados do departamento ou administrador |
| Criar/editar artigo | Equipe com módulo Chamados no departamento do conteúdo ou administrador |
| Consultar/criar/editar lição | Usuário autorizado no módulo Incidentes ou administrador, conforme o escopo já usado no módulo de incidentes |
| Enviar para revisão / retornar a rascunho | Equipe autorizada a gerir aquele conteúdo |
| Publicar, arquivar ou restaurar | Administrador do SGA |
| Vincular artigo ao chamado | Equipe que pode gerir o chamado e consultar a publicação |

As permissões vigentes são reconstruídas pelo middleware a cada requisição. Ser observador de um chamado não concede acesso à gestão da base nem às lições de incidentes. O servidor valida escopo, mesmo que o usuário tente chamar a API diretamente.

As lições são sempre restritas a Incidentes, independentemente do campo de público enviado pelo cliente. O título e os conteúdos dessas lições não entram na pesquisa nem nos indicadores de usuários sem essa permissão. Para divulgar uma orientação geral, a equipe deve produzir separadamente um artigo sanitizado e submetê-lo à revisão.

## Fluxo de conteúdo

1. Salvar rascunho, com título e justificativa. Pode ficar incompleto enquanto é elaborado.
2. Preencher contexto e solução/aprendizado. Artigos precisam de categoria ativa compatível com o departamento.
3. Lições também exigem causa, plano de melhoria, pessoa responsável ativa autorizada em Incidentes, prazo, plano de verificação e avaliação de privacidade explícita. Se a melhoria estiver concluída, é necessária evidência da eficácia.
4. Enviar à revisão. Edição fica bloqueada nesse estado; retornar a rascunho permite corrigir o conteúdo.
5. Administrador publica com justificativa e confirmação de revisão de privacidade/público. Uma lição só pode ser publicada quando seu incidente estiver resolvido ou fechado.
6. Cada edição cria uma versão preservada. Alterar um conteúdo publicado mantém a versão anterior em circulação até a aprovação da nova. Campos de público/categoria/título da versão em elaboração também ficam restritos à gestão.
7. Arquivar retira o conteúdo da consulta, inclusive para o administrador em modo de leitura. A gestão autorizada conserva o histórico. Restaurar cria uma nova versão em rascunho e não republica automaticamente.

Publicar um artigo ou lição não encerra incidentes/chamados, não conclui automaticamente ações e não autoriza mudanças de sistemas. Não há exclusão de versões pela interface.

A revisão administrativa é registrada. A versão atual não obriga que o aprovador seja uma pessoa diferente do autor; eventuais regras adicionais de segregação devem ser definidas na política da organização antes de serem automatizadas.

## Integração com incidentes

Em Gestão de Incidentes, abra os detalhes e clique em **Registrar lições aprendidas**. O rascunho traz contexto, causa, aprendizado, ações e evidência já registrados na origem, para revisão. Nenhum anexo é copiado. Dados pessoais não declarados na origem não são automaticamente considerados ausentes: é necessária avaliação explícita antes da revisão.

Há um registro principal por incidente, com novas versões para novos aprendizados. Tentar criar novamente pela mesma origem abre o registro existente quando o usuário pode geri-lo. Revisar o registro da base não sobrescreve a linha do tempo nem os campos do incidente.

Também é possível iniciar por Registrar lição na base. A seleção oferece até os 500 incidentes mais recentes; para os demais, use os detalhes do próprio incidente. O plano de melhoria possui um responsável e prazo principais; várias tarefas operacionais independentes não são um novo módulo de projetos nesta entrega.

## Integração com chamados

A equipe pode criar rascunho de artigo a partir de um chamado resolvido/fechado. Só contexto, título, categoria e solução são preparados: notas e anexos não são copiados. O padrão de público é interno. O conteúdo deve ser revisado e sanitizado antes da publicação.

Em **Consultar e vincular artigo de apoio**, a equipe seleciona uma publicação acessível e justifica a referência. O vínculo registra a versão utilizada no histórico interno, sem publicar o conteúdo para solicitante/observadores. Fechados devem ser reabertos antes de receber novo vínculo.

Quando a publicação for atualizada, o histórico preserva a versão utilizada; o botão de consulta apresenta a publicação atual autorizada. Se o artigo for arquivado ou deixar de ser acessível, o vínculo não libera seu conteúdo por outra via.

## Indicadores

Cards de publicações disponíveis, lições, rascunhos/revisões no modo de gestão e melhorias vencidas; gráfico compacto por situação e até dez categorias com maior volume nos filtros. Todos usam o conjunto autorizado e filtrado, além da página de 30 registros.

Um registro em rascunho pode manter uma versão anterior publicada. Por isso, os cards de situação podem se sobrepor. A consulta usa a publicação aprovada; a gestão usa a versão atual de trabalho. O atraso de uma melhoria é aferido pelo prazo em data de Brasília e situação diferente de Concluída. Não há reclassificação automática como incidente nem disparo de e-mail.

## Segurança, privacidade e evidências

- Conteúdo exibido como texto, sem execução de HTML do autor.
- Transações e revisão otimista protegem edição/decisões concorrentes; vínculos e origens têm índices únicos.
- Histórico de versões e decisões administrativas preservados; publicações guardam autor/data de publicação e a trilha de auditoria registra ator, motivo e contexto da operação.
- Não registrar senhas, tokens, documentos pessoais ou evidências sensíveis desnecessárias no texto. Use os mecanismos de evidência já autorizados para o incidente.
- Não há expurgo automático. Retenção, periodicidade de revisão, responsáveis e eventuais procedimentos de eliminação precisam seguir as políticas do SGSI/PIMS da BrGaap.

O desenho oferece apoio ao aprendizado com incidentes e à melhoria contínua, com acesso e evidências para análise. Não é uma declaração de conformidade ou certificação ISO. A adequação exige validar escopo, políticas e edição da norma adotados pela organização.

Referências de enquadramento:
- [ISO/IEC 27001:2022 — visão geral oficial](https://committee.iso.org/standard/27001).
- [ISO/IEC 27701:2025 — visão geral oficial](https://www.iso.org/standard/27701).
- [EASA — referências públicas de controles de segurança, incluindo aprendizado com incidentes](https://www.easa.europa.eu/en/document-library/easy-access-rules/online-publications/easy-access-rules-information-security?erules-id=ERULES-1963177438-24028).

Essas referências orientam o desenho e não substituem a norma licenciada nem o mapeamento de controles do responsável pelo SGSI/PIMS. O controle de gestão de mudanças será tratado separadamente quando o módulo futuro for retomado.

## Instalação e homologação

Incremental sobre 1.16.0-rc.1. Extraia na raiz do projeto. Aplique integralmente `docs/SGA-1.17.0-rc.1-Migration.sql` no banco de homologação antes de publicar. A migration é `20261024151709_AddKnowledgeAndLessons` e exige a migration de satisfação da 1.16. O SQL é idempotente e transacional. Em caso de erro, pare e execute ROLLBACK; nunca registre só a linha no histórico.

Publique no momento combinado pelo script `Publish-Azure.ps1 -Slot homolog` e execute o comando exato que ele exibir. Após aprovação, promova o mesmo pacote de publicação; se o outro ambiente usar outro banco, aplique o SQL correspondente antes.

### Roteiro

1. Confirmar versão 1.17.0-rc.1 e menu Conhecimento e lições.
2. Criar artigo de teste interno; rascunho não aparece na consulta publicada.
3. Preencher, enviar à revisão, retornar, editar e reenviar. Usuário comum não pode publicar; administrador deve confirmar privacidade/público e justificar.
4. Publicar para empresa/departamento/interno e conferir com usuários de áreas/permissões distintas.
5. Editar a publicação, mudando título/público. A versão anterior deve continuar sendo a única visível na consulta até a nova aprovação.
6. Arquivar: consulta deixa de mostrar. Restaurar: nova versão em rascunho, sem republicação automática.
7. Em incidente de teste, criar lição, preencher melhoria/responsável/prazo/privacidade/verificação, revisar e publicar após resolver o incidente. Sem esses campos, revisão deve ser rejeitada.
8. Conferir que usuário apenas de Chamados, solicitante ou observador não consulta lições de Incidentes.
9. Informar melhoria Concluída sem evidência e tentar revisão; deve falhar. Após informar evidência, deve permitir.
10. Criar artigo de chamado resolvido, publicar e vincular ao chamado com justificativa; conferir histórico interno e versão usada.
11. Tentar criar de novo pela mesma origem; deve abrir o registro existente ou retornar conflito de concorrência, sem duplicação.
12. Conferir pesquisa, filtros, cards, categorias e paginação, inclusive conjunto com mais de 30 registros.
13. Abrir o mesmo conteúdo em dois navegadores; salvar/decidir com revisão antiga deve dar conflito, sem perder a versão anterior.

Verificação de engenharia: build .NET sem erros/avisos, build SAPUI5, 34 verificações de regras/escopo/publicação/arquivamento e consultas Npgsql, e testes de tela com APIs simuladas. Banco PostgreSQL e autenticação reais permanecem para homologação na Azure.
