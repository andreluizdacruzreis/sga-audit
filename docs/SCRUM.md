# Planejamento Scrum

Sprints de 2 semanas. O objetivo é entregar incrementos utilizáveis, não apenas telas isoladas.

## Sprint 0 — Preparação (3 a 5 dias)

- definir Product Goal;
- validar arquitetura;
- preparar Azure DevOps/Git;
- DEV/HML;
- Definition of Ready e Definition of Done;
- backlog inicial;
- protótipos SAPUI5/Fiori.

## Sprint 1 — Fundação

- solução .NET 10;
- SAPUI5 base;
- PostgreSQL;
- autenticação Entra ID;
- autorização por policies;
- logging e auditoria base;
- health checks;
- pipeline CI/CD.

**Incremento:** usuário autenticado entra no SGA e visualiza menu conforme perfil.

## Sprint 2 — Estrutura organizacional

- departamentos;
- cargos;
- usuários;
- gestor imediato;
- validação de e-mail `@brgaap.com`;
- histórico de alterações.

**Incremento:** cadastro e consulta corporativa de identidades.

## Sprint 3 — Catálogo de sistemas e recursos

- sistemas internos/terceiros;
- recursos;
- ambiente;
- proprietário;
- criticidade;
- catálogo de permissões por ativo.

**Incremento:** inventário de objetos de acesso.

## Sprint 4 — Perfis e permissões

- RBAC;
- perfis;
- perfil-permissão;
- escopo;
- exceções individuais;
- cálculo de permissão efetiva.

**Incremento:** matriz de autorização auditável.

## Sprint 5 — Solicitações e aprovações

- pedido de acesso;
- justificativa;
- vigência;
- fluxo de aprovação;
- aprovação/reprovação;
- notificações.

**Incremento:** workflow ponta a ponta até autorização.

## Sprint 6 — Ciclo de vida do acesso

- concessão;
- alteração;
- revogação;
- acessos temporários;
- expiração;
- desligamento;
- mudança de função.

**Incremento:** gestão completa de acessos ativos.

## Sprint 7 — Revisão e auditoria

- recertificação;
- revisão por risco;
- trilhas de auditoria;
- relatórios;
- evidências;
- indicadores ISO 27001/27701.

**Incremento:** visão de governança para gestores e diretoria.

## Sprint 8 — Hardening e produção

- performance;
- testes de segurança;
- observabilidade;
- backup/restore;
- plano de rollback;
- homologação;
- go-live.

## Cerimônias

- Planning: início da sprint.
- Daily: 15 min/dia.
- Refinamento: 1 sessão/semana.
- Review: último dia da sprint.
- Retrospectiva: após Review.

## Definition of Done

- critérios de aceite cumpridos;
- code review;
- testes unitários e integração;
- autorização negativa testada;
- auditoria implementada quando aplicável;
- documentação atualizada;
- deploy em HML;
- QA + PO aprovados.
