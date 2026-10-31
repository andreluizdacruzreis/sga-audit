# SGA 1.38.0-rc.1 — Kit de preparação do módulo LGPD/ROPA

**Estado:** proposta técnica pronta para integração; **não instalada, testada ou publicada**.
**Base de referência:** SGA 1.37.0-rc.3, .NET 10, SAP UI5, EF Core e PostgreSQL no Azure. A estrutura exata do código-fonte privado não foi inspecionada nesta preparação.

## Objetivo
Criar um inventário de operações de tratamento de dados pessoais com responsáveis, finalidades, bases legais, categorias de titulares e dados, recursos tecnológicos, compartilhamentos, retenção, controles, revisão e evidências.

## Arquivos

| Arquivo | Conteúdo | Uso |
|---|---|---|
| `ESPECIFICACAO.md` | Requisitos funcionais, arquitetura, campos, permissões e regras | Base para implementação |
| `database/ROPA_SCHEMA_REFERENCIA_NAO_EXECUTAR_EM_PRODUCAO.sql` | Modelo relacional PostgreSQL de referência | Traduzir para migrations EF Core, **não executar na Azure** |
| `api/openapi-ropa.yaml` | Contrato REST para planejamento e implementação | Adaptar à autenticação/roteamento do SGA |
| `frontend/TELAS_UI5.md` | Fluxos, telas e validações da interface | Alinhar com padrão visual existente |
| `tests/CENARIOS_ACEITE.md` | Casos positivos/negativos, segurança e auditoria | Validação de homologação |
| `ci/sga-validation.yml` | Pipeline apenas de build, **sem deploy** | Adaptar e copiar para `.github/workflows/` após revisão |
| `PLANO_ENTREGA.md` | Sequência incremental, rollback e aceites | Implementação segura |

## Segurança e implantação

1. Criar branch `feature/lgpd-ropa` a partir da branch consolidada `feature/auth-local`, após confirmar que o trabalho atual está sincronizado.
2. Conferir o código real do projeto: `SgaDbContext`, serviços DI, endpoints, identificadores de usuários, catálogo de aplicações e configuração do menu SAP UI5.
3. Adaptar as entidades e gerar uma **migration EF Core** no projeto correto. A SQL fornecida é **somente um modelo de referência**, e não substitui a migration.
4. Implementar primeiro backend, testes e controle de acesso; depois frontend e exportações.
5. Implantar apenas no slot **homolog**, sob Gestão de Mudanças, com backup/ponto de recuperação aplicável, plano de rollback e validação jurídica/DPO.
6. Manter produção intocada até aprovação formal. Nenhum segredo deve ser colocado no repositório ou no kit.

## Premissas
- Inventariar **categorias e metadados** sobre tratamentos, **não importar registros de titulares** (nomes, CPFs, prontuários etc.).
- O SGA registra a hipótese legal informada, mas não a determina automaticamente; a adequação deve ser validada por DPO/jurídico.
- A atuação como controlador/operador é definida **por operação**, não uma classificação única da organização.
- Prazos sugeridos para revisão são políticas internas, não prazos fixados universalmente pela LGPD.

## Referências oficiais
- Artigo 37 da LGPD: https://www.planalto.gov.br/ccivil_03/_ato2015-2018/2018/lei/l13709.htm
- ANPD — materiais e publicações: https://www.gov.br/anpd/pt-br/centrais-de-conteudo/materiais-educativos-e-publicacoes
- ANPD — modelo de registro para agentes de pequeno porte: https://www.gov.br/anpd/pt-br/centrais-de-conteudo/materiais-educativos-e-publicacoes/guia-orientativo-sobre-seguranca-da-informacao-para-agentes-de-tratamento-de-pequeno-porte
- ANPD — guia de legítimo interesse: https://www.gov.br/anpd/pt-br/assuntos/noticias/anpd-lanca-guia-orientativo-sobre-legitimo-interesse
