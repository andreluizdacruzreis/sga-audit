# SGA — Sistema de Gestão de Acessos

Plataforma corporativa para gestão de identidades, sistemas, recursos, perfis, permissões, solicitações, aprovações, revisões, revogações e trilhas de auditoria.

## Stack

- Front-end: SAPUI5 / SAP Fiori
- Back-end: C# + ASP.NET Core + .NET 10
- SGBD: PostgreSQL
- Identidade: Microsoft Entra ID (OIDC/OAuth 2.0)
- Cloud: Microsoft Azure App Service
- Segredos: Azure Key Vault
- Observabilidade: Azure Monitor / Application Insights

## Arquitetura

O projeto usa um **monólito modular** com separação em camadas. Essa abordagem reduz complexidade operacional no início, mantém baixo acoplamento e permite extração futura de módulos para serviços independentes quando houver necessidade real.

```text
SAPUI5
  ↓ HTTPS
SGA.Api (.NET 10)
  ↓
Application
  ↓
Domain
  ↓
Infrastructure
  ↓
PostgreSQL
```

## Módulos de negócio

- Usuários
- Departamentos
- Cargos
- Sistemas e Recursos
- Perfis de Acesso
- Permissões
- Solicitações e Aprovações
- Acessos vigentes
- Revisões de acesso
- Auditoria
- Administração

## Modelo de autorização

```text
Usuário
  ↓
Sistema/Recurso
  ↓
Perfil
  ↓
Permissões
  ↓
Escopo
  ↓
Ambiente
  ↓
Vigência
  ↓
Exceções
  ↓
Permissões efetivas
```

O SGA trabalha com RBAC, escopo e exceções controladas. Cada sistema mantém seu próprio catálogo de permissões.

## Executando o back-end

> Requer .NET SDK 10 e PostgreSQL.

```bash
cd backend/src/SGA.Api
dotnet restore
dotnet ef database update --project ../SGA.Infrastructure --startup-project .
dotnet run
```

## Executando o front-end

```bash
cd frontend
npm install
npm start
```

O front-end espera a API em `http://localhost:5080/api/v1` por padrão. Ajuste em `frontend/webapp/config/runtime.json`.

## Variáveis de ambiente

Nunca versionar segredos reais. Use Azure Key Vault em HML/PRD.

Exemplo:

```env
ConnectionStrings__SgaDb=Host=localhost;Port=5432;Database=sga;Username=sga;Password=change-me
Authentication__Authority=https://login.microsoftonline.com/<tenant-id>/v2.0
Authentication__Audience=api://<client-id>
Cors__AllowedOrigins__0=http://localhost:8080
```

## Padrão de e-mail

Todos os exemplos e validações corporativas usam o domínio:

```text
@brgaap.com
```

## LGPD e minimização de dados

O cadastro armazena apenas dados necessários à gestão de acesso: nome, e-mail corporativo, matrícula, vínculo organizacional, gestor, status e identificadores corporativos. CPF, RG, endereço residencial, dados bancários e dados sensíveis não fazem parte do modelo padrão.

## Documentação

- `docs/ARCHITECTURE.md`
- `docs/API.md`
- `docs/SCRUM.md`
- `docs/AZURE.md`
- `docs/DATA_MODEL.md`
