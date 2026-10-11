# Modelo de Dados

## Principais entidades

- `Department`
- `JobTitle`
- `UserAccount`
- `ManagedAsset`
- `Permission`
- `AccessProfile`
- `ProfilePermission`
- `UserAccess`
- `UserPermissionException`
- `AccessRequest`
- `AccessApproval`
- `AccessReview`
- `AuditEvent`

## Identidade do usuário

Não usar CPF como chave do SGA. A chave principal é UUID. Matrícula, e-mail corporativo e Object ID do Entra ID são identificadores auxiliares.

## Dados mínimos

- nome completo;
- e-mail corporativo;
- matrícula;
- status;
- departamento;
- cargo;
- gestor;
- diretoria/unidade quando aplicável;
- tipo de vínculo;
- datas do ciclo de vida;
- identificador Entra ID;
- origem do cadastro.
