# API v1

Base path: `/api/v1`

## Usuários

- `GET /users`
- `GET /users/{id}`
- `POST /users`
- `PUT /users/{id}`
- `GET /users/{id}/accesses`

## Departamentos e cargos

- `GET /departments`
- `POST /departments`
- `POST /departments/{id}/jobs`

## Sistemas e recursos

- `GET /assets`
- `POST /assets`
- `POST /assets/{id}/permissions`

## Perfis

- `GET /access-profiles`
- `POST /access-profiles`

## Solicitações

- `POST /access-requests`
- `POST /access-requests/{id}/approve`
- `POST /access-requests/{id}/reject`

## Auditoria

- `GET /audit-events`
