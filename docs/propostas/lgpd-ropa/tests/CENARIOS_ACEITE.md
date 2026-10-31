# Cenários de aceite — LGPD/ROPA

## Testes funcionais

| ID | Cenário | Resultado esperado |
|---|---|---|
| ROPA-01 | Criar rascunho de operação de RH com dados fictícios | HTTP 201, código estável e evento CREATE |
| ROPA-02 | Salvar rascunho incompleto | Permitido, sem aprovação |
| ROPA-03 | Enviar registro sem finalidade | HTTP 422, regra clara e sem dados sensíveis na mensagem |
| ROPA-04 | Enviar com categorias de titulares, dados, base válida, responsável, retenção e segurança | Transição DRAFT -> IN_REVIEW |
| ROPA-05 | Categoria sensível usando ART7_IX | Rejeição (400/422) no backend, UI não oferece opção |
| ROPA-06 | Categoria sensível com hipótese art. 11 e justificativa válida | Permite submissão, sujeita à revisão |
| ROPA-07 | Aprovação do revisor autorizado | Snapshot de versão persistido, timestamp, autor e hash |
| ROPA-08 | Devolução motivada | Volta para DRAFT com motivo e evento auditável |
| ROPA-09 | Atualização de versão aprovada | Nova revisão, sem sobrescrever o registro histórico aprovado |
| ROPA-10 | Dois editores com ETag antigo | Segundo pedido retorna 409 |
| ROPA-11 | Cadastro com menores | Sinaliza revisão especializada e justificativa do melhor interesse |
| ROPA-12 | Compartilhamento internacional declarado sem país/mecanismo | Rejeita submissão ou sinaliza pendência jurídica |
| ROPA-13 | Desativar atividade aprovada | Mantém histórico, exige motivo, impede exclusão física via API |
| ROPA-14 | Filtro por departamento/status | Paginação e totais corretos no servidor |
| ROPA-15 | Exportar CSV/PDF com autorização | Arquivo transitório gerado, evento de exportação, sem PDF salvo |
| ROPA-16 | Restauração do mesmo commit em clone limpo | Backend .NET 10 e SAP UI5 compilam; migrations presentes |

## Testes de autorização e privacidade

| ID | Cenário | Resultado esperado |
|---|---|---|
| SEC-01 | Usuário sem `LGPD.ROPA.View` consulta GET | 403, sem vazamento de dados |
| SEC-02 | Usuário com `View` tenta POST/PUT | 403 |
| SEC-03 | Usuário com `Edit` tenta aprovar | 403 |
| SEC-04 | Usuário com `View` tenta exportar | 403 |
| SEC-05 | Usuário fora do escopo troca UUID na URL | 403 ou 404 sem existência revelada |
| SEC-06 | Autor tenta aprovar o próprio cadastro com segregação ativa | 403/422 |
| SEC-07 | Payload tenta injetar CPF, senha ou prontuário em campos livres | Política de conteúdo/limites aplicada; registro e logs sem segredos |
| SEC-08 | Requisições repetidas de aprovação | Uma única transição e histórico consistente |
| SEC-09 | Tentativa de modificar evento/revisão por API | Não há endpoint de modificação/exclusão |
| SEC-10 | Testes com filtros maliciosos e parâmetros longos | Falha segura e uso parametrizado pelo EF Core |

## Verificações operacionais

- Testar migration e rollback em banco **isolado de homologação**, com backup verificado.
- Não executar migrações sobre produção durante a validação.
- A nova versão não pode modificar fluxos existentes de LoginModuleAccess, GMUD, ativos, backups ou incidentes.
- Verificar consistência de data/hora UTC e timezone de exibição.
- Rodar Gitleaks sobre arquivos alterados e histórico antes do push.
- Verificar exportações Unicode/UTF-8, integridade do SHA-256 e paginação.
- Auditoria de aprovação e revisão deve funcionar com usuário não-administrador devidamente autorizado.
- Confirmar link entre operações e aplicações existentes de SGA sem inventar novos registros duplicados.

## Definition of Done

Todos os testes críticos (ROPA-01..10, SEC-01..06, integridade de histórico, build, migração e rollback) aprovados, revisão do DPO/jurídico concluída, alteração GMUD aprovada, release documentada, deploy para homologação monitorado.
