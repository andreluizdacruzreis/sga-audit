# SAP UI5 — telas e comportamento previstos para LGPD/ROPA

Não são arquivos UI5 compiláveis. É uma especificação para implementar sobre o `manifest.json`, os controllers, models e views **reais** do SGA, sem duplicar navegação e serviços de autenticação.

## Menu lateral
**Privacidade e LGPD** (novo módulo autorizado por `LoginModuleAccess`)
- Inventário de Tratamentos (ROPA) — escopo deste MVP
- Riscos e RIPD — fase seguinte, inicialmente não exibir como operacional
- Titulares — fase seguinte
- Terceiros — fase seguinte

## Tela 1 — Inventário de Tratamentos

Barra superior: `Inventário de Tratamentos (ROPA)` | `Nova operação` (somente `Edit`) | `Exportar` (somente `Export`)

Cards:
- Total inventariado
- Aguardando revisão
- Aprovado
- Revisão vencida
- Com dados sensíveis

Filtros: busca por código/nome/processo, departamento, responsável, status, papel do agente, dados sensíveis, compartilhamento internacional, vencimento de revisão.

Tabela: Código | Nome / processo | Departamento | Papel | Responsável | Sensíveis? | Status | Próxima revisão | Ações.

Paginação server-side (20/50/100) e ordenação permitida; não devolver operações de departamentos fora do escopo.

## Tela 2 — Criar ou editar operação

Um formulário por etapas (ou ObjectPage, conforme padrão atual):
1. Identificação: nome, processo, finalidade, departamento, proprietário, controlador/operador.
2. Titulares e dados: categorias, dados sensíveis, menores de idade, fontes, operações e necessidade.
3. Base legal: por categoria/finalidade, dispositivo legal e justificativa. Se `sensível = sim`, exibir exclusivamente hipóteses do art. 11; negar art. 7º no backend também.
4. Sistemas e terceiros: aplicações/ativos já cadastrados, origem, compartilhamento e transferência internacional.
5. Retenção e segurança: prazo/critério, gatilho, método de descarte, medidas de controle, riscos.
6. Resumo e governança: pendências, usuário revisor, enviar para revisão.

Botões: `Salvar rascunho`, `Enviar para revisão`, `Cancelar`. Rascunho aceita lacunas; envio valida integralmente.

## Tela 3 — Detalhes e auditoria

ObjectPage em leitura, com:
- Identificação e versão aprovada
- Histórico de versões e alterações (ator, data e motivo)
- Histórico de revisões, aprovações e devoluções
- Vínculos com sistemas/aplicações/departamentos
- Exportar a versão permitida
- Nova revisão (gera rascunho de nova versão, sem alterar snapshot anterior)

## Tela 4 — Caixa de revisão do DPO

Lista somente itens `IN_REVIEW` no escopo autorizado, com checklist obrigatório. Ações `Aprovar` ou `Devolver`, exigindo justificativa, e evitando autoaprovação conforme política. Exibir advertências específicas para dados sensíveis, menores, bases legais e transferência internacional.

## Experiência e acessibilidade

- Usar `sap.m.MessageBox`, `sap.m.MessageToast`, `sap.ui.model.json.JSONModel`, controles e tema definidos no projeto atual.
- Status com `ObjectStatus`, mas cor nunca como único indicador; texto claro e acessível.
- Exibir estado de carregamento, paginação e mensagens para 403/409/422 sem vazamento de dados no erro.
- Não salvar dados de formulários nos storages do navegador, logs do console ou analytics.
- Gerar CSV/PDF sob demanda como download autenticado e autorizado.
- Não fornecer automaticamente valores pessoais sensíveis como exemplos de preenchimento.

## Nomes sugeridos de componentes (a confirmar no código real)

- `frontend/webapp/view/RopaList.view.xml`
- `frontend/webapp/controller/RopaList.controller.js`
- `frontend/webapp/view/RopaDetail.view.xml`
- `frontend/webapp/controller/RopaDetail.controller.js`
- `frontend/webapp/view/RopaReview.view.xml`
- `frontend/webapp/controller/RopaReview.controller.js`
- `frontend/webapp/model/Ropa.js`

A ordem de implementação é listagem -> cadastro -> detalhe -> revisão, com teste de login e autorização em cada etapa.
