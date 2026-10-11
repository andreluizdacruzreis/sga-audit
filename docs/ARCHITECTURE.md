# Arquitetura

## Decisão principal

O SGA começa como **monólito modular** em .NET 10. Para o tamanho inicial do produto, isso simplifica deploy, troubleshooting, segurança, transações e manutenção. As fronteiras de domínio são mantidas para permitir evolução futura.

## Camadas

### Domain
Entidades, enums e regras puras. Não referencia PostgreSQL, Azure, SAPUI5 ou HTTP.

### Application
Casos de uso, contratos e regras de orquestração.

### Infrastructure
Entity Framework Core, PostgreSQL, integrações e persistência.

### Api
Autenticação, autorização, endpoints REST, middlewares e OpenAPI.

## Regras de segurança

- autorização sempre validada na API;
- princípio do menor privilégio;
- SSO + MFA via Entra ID;
- trilha de auditoria para alterações críticas;
- segredos em Key Vault;
- HTTPS obrigatório;
- acesso ao PostgreSQL apenas pela aplicação e rede autorizada;
- exceções de permissão exigem justificativa.

## Estratégia de evolução

1. Monólito modular.
2. Eventos de domínio internos.
3. Outbox quando surgirem integrações assíncronas críticas.
4. Extração de módulos apenas quando houver necessidade de escala, autonomia ou isolamento.
