# Especificação funcional e técnica — LGPD/ROPA (MVP 1.38.0-rc.1)

## 1. Objetivos e limites

Registrar operações de tratamento de dados pessoais realizadas ou operadas pela organização, manter documentação verificável, apoiar análise de riscos e futuras funções DSAR, RIPD e avaliação de terceiros.

**Fora deste MVP:** registro individual de titulares, gestão de consentimentos, portal público, emissão completa de RIPD/LIA, comunicação regulatória automatizada, certificação de conformidade e integração com DPOnet. Não emitir parecer jurídico automaticamente.

## 2. Estrutura e integrações com o SGA

- Backend: `SGA.Domain` (entidades/enums), `SGA.Infrastructure` (configurações e EF Core migration), `SGA.Api` (endpoints e serviços), `SGA.Application` (regras de domínio conforme arquitetura existente).
- Frontend: SAP UI5 com rotas `/privacy/ropa` (conceituais; URLs reais a verificar em `manifest.json`).
- Catálogos existentes: departamentos, usuários, sistemas/aplicações, ativos, documentos/políticas, matriz de controles e trilha de auditoria. Usar **FK reais somente após inspecionar modelos e tipos de identificadores**; referências textuais na SQL são temporárias.
- Política de acesso: integrar ao mecanismo `LoginModuleAccess`/perfis sem conceder leitura a todos os usuários por padrão.
- PostgreSQL: projetar entidades por configuração EF Core e migrations; não editar migrations antigas nem criar objetos diretamente na produção.
- Relatórios: gerar CSV/PDF apenas sob demanda, com autorização e auditoria, seguindo o padrão existente de dossiês. Não persistir o PDF; guardar somente metadados mínimos, versão, emissor, instante e SHA-256 do conteúdo exportado quando aplicável.

## 3. Conceitos de negócio

**Atividade de tratamento:** uma finalidade operacional específica, para determinado conjunto de dados/titulares e agentes. Se uma operação tiver finalidades/bases incompatíveis, dividi-la em registros distintos.

**Papel do agente:** CONTROLADOR, OPERADOR ou CONTROLADOR_CONJUNTO, avaliado por operação e documentado. Quando OPERADOR, registrar o controlador e a instrução/contrato aplicável.

**Status:** RASCUNHO -> EM_REVISAO -> APROVADO -> DESATIVADO; a revisão pode devolver EM_REVISAO -> RASCUNHO com motivo. Dados aprovados são preservados no histórico; atualização relevante cria nova versão pendente de aprovação em vez de alterar silenciosamente a versão aprovada.

**Versão:** número monotônico por registro, com snapshot JSONB imutável, autor, data, resumo da alteração e hash SHA-256 calculado no serviço da aplicação. Armazenar evento separado para cada ação.

## 4. Campos mínimos e obrigatoriedade

| Grupo | Campos | Regra de aprovação |
|---|---|---|
| Identificação | código automático, nome, processo, unidade/departamento, descrição | nome, departamento, responsável obrigatórios |
| Agentes | papel do agente, organização controladora, operador(es), encarregado/revisor | indicar papel e controlador identificado |
| Finalidade | finalidade específica, justificativa de necessidade, operações (coleta/uso/armazenamento etc.) | finalidade e operações obrigatórias |
| Titulares | categoria (colaborador, candidato, paciente etc.), envolve crianças/adolescentes? | ao menos uma categoria; alerta de revisão quando menores |
| Dados | categoria, exemplos *genéricos*, marcação sensível, origem | ao menos uma categoria; **não inserir valores reais de pessoas** |
| Base legal | art. 7º ou art. 11, inciso e fundamentação registrada para a categoria/finalidade | revisão obrigatória pelo encarregado/jurídico; sem base não aprova |
| Sistemas e suporte | ativo/aplicação existente, ambiente, localização e classificação de acesso | ao menos um sistema/local de armazenamento ou justificativa de tratamento não digital |
| Compartilhamento | destinatário, papel, finalidade, país, transferência internacional, mecanismo jurídico | informar explicitamente ausência ou itens vinculados; revisão de transferência internacional |
| Retenção | prazo ou critério, início de contagem, descarte e exceções legais | prazo/critério e método de descarte obrigatórios |
| Segurança | criptografia, perfis, backups, logs, medidas administrativas e riscos observados | ao menos uma medida ou justificativa documentada |
| Governança | owner, revisor, data última revisão, próxima revisão, motivo de mudanças | aprovação independente quando política exigir |

### Regras legais relevantes

- Uma categoria marcada como **sensível** exige referência a hipótese do **art. 11**, não ao legítimo interesse do art. 7º, IX.
- Dados comuns são tratados sob hipótese pertinente do art. 7º. A fundamentação deve considerar as operações/finalidades, não meramente ser selecionada em uma lista.
- Tratamentos envolvendo crianças/adolescentes exigem análise do melhor interesse e sinalização para revisão especializada.
- Transferência internacional deve registrar país, destinatário e fundamento/mecanismo a ser validado.
- Documento armazenado não equivale, por si só, a conformidade jurídica. Não exibir 'em conformidade' somente porque o formulário foi preenchido.

## 5. Permissões

| Permissão sugerida | Visualizar | Criar/editar rascunho | Enviar revisão | Revisar/aprovar | Exportar |
|---|---:|---:|---:|---:|---:|
| `LGPD.ROPA.View` | Sim | Não | Não | Não | Não |
| `LGPD.ROPA.Edit` | Sim (no escopo) | Sim | Sim | Não | Não |
| `LGPD.ROPA.Review` | Sim (no escopo) | Não | Devolver | Revisar | Não |
| `LGPD.ROPA.Approve` | Sim | Não | Não | Sim | Não |
| `LGPD.ROPA.Export` | Sim (no escopo) | Não | Não | Não | Sim |
| `SGA.Admin` | Conforme política de acesso já vigente, nunca bypass tácito da segregação | | | | |

O backend verifica permissões em **todas** as rotas e restringe linhas por departamento/escopo, quando aplicável. O frontend apenas esconde ações; não substitui a autorização no servidor. Aplicar segregação entre autor e aprovador quando definida na política. Campos pessoais de responsáveis internos exibidos apenas a perfis autorizados.

## 6. Regras de negócio e validações

1. Gerar identificador legível estável (`ROP-000001`), sem reutilizar código desativado.
2. Rascunhos podem estar incompletos; aprovação exige todos os campos do checklist.
3. Status e versão são controlados pelo backend; prevenir alterações concorrentes com `row_version` (optimistic concurrency) e resposta HTTP 409.
4. Salvar auditoria para criação, atualização, envio, devolução, aprovação, desativação, visualização de documentos sensíveis e exportação.
5. Não permitir exclusão física de registros aprovados pela API; manter histórico e motivo de desativação. Política de retenção do próprio registro deve ser definida com DPO/jurídico.
6. Quando usar legítimo interesse, indicar avaliação de finalidade, necessidade e balanceamento/salvaguardas a ser examinada na fase LIA; bloquear aprovação se não houver justificativa/documento de avaliação exigido pela política interna.
7. Alertar revisão periódica; **12 meses é apenas configuração inicial sugerida**, não exigência universal da LGPD.
8. Exportações devem refletir versionamento aprovado e utilizar filtros/autorização do usuário.
9. Sanitizar respostas de erro, aplicar validação de tamanho e formato, evitar log de payloads completos e valores identificáveis de titulares.
10. Garantir idempotência das operações de workflow; a mesma aprovação não pode produzir duas versões.

## 7. Indicadores de gestão (sem alegação automática de conformidade)

- Total de operações cadastradas, em rascunho, em revisão e aprovadas.
- Operações pendentes de base legal ou responsável.
- Operações com dados sensíveis, menores ou compartilhamento internacional.
- Operações com prazo de revisão vencido.
- Operações por departamento, sistema, papel de agente e categoria de titular.

## 8. Exemplo de cadastro — somente dados fictícios

**Código:** ROP-000001
**Processo:** Gestão de candidaturas
**Unidade:** RH (exemplo)
**Papel:** controlador (sujeito a validação no cenário real)
**Finalidade:** selecionar candidatos para vagas da organização
**Titulares:** candidatos a emprego
**Dados:** identificação e contato; histórico profissional, como categoria genérica
**Base legal:** pendente de definição e aprovação do responsável jurídico/DPO
**Sistema:** aplicação do inventário (vínculo a cadastrar)
**Retenção:** critério e descarte pendentes de definição interna
**Status:** RASCUNHO

Nenhum dado pessoal real deve ser utilizado como teste.

## 9. Critérios de aceite

O MVP está pronto quando: (a) APIs testadas com autorizações; (b) cadastro/consulta/revisão/aprovação operacionais; (c) duas versões aprovadas produzem histórico recuperável; (d) interface UI5 e filtros funcionais; (e) categorias sensíveis nunca aceitas com art. 7º; (f) nenhum registro real de titular armazenado; (g) exportação auditada; (h) build da solução .NET 10 e UI5 realizados a partir de clone limpo; (i) homologação em slot, GMUD e rollback documentados.
