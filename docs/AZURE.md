# Azure

## Topologia recomendada

- App Service: `sga-web` — SAPUI5
- App Service: `sga-api` — .NET 10
- Azure Database for PostgreSQL Flexible Server
- Azure Key Vault
- Application Insights
- Log Analytics Workspace
- Microsoft Entra ID

## Produção

- HTTPS Only;
- Managed Identity nos App Services;
- segredos recuperados do Key Vault;
- connection string fora do repositório;
- PostgreSQL com acesso de rede restrito;
- backups automáticos do PostgreSQL;
- App Service deployment slots para API;
- health check `/health`;
- logs enviados ao Application Insights/Log Analytics.

## Estratégia de deploy

1. Build e testes.
2. Publicação em slot `staging`.
3. Smoke test.
4. Migração controlada de banco.
5. Swap para produção.
6. Monitoramento pós-deploy.
7. Rollback por swap/reversão de versão, caso necessário.
