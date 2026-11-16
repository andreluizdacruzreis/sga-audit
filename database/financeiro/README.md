# SGA Financeiro — snapshot de esquema

Origem: upload `finance_security.sql` (arquivo **PostgreSQL Custom Dump**, apesar da extensão `.sql`), analisado em 16/11/2026.

## Inventário extraído

- 5 tabelas (`access_audit`, `business_grants`, `companies`, `company_members`, `personal_grants`)
- 16 constraints de chave primária / estrangeira, além das restrições CHECK contidas nas definições das tabelas
- 4 índices explícitos
- 4 políticas SELECT do RLS; ENABLE e FORCE ROW LEVEL SECURITY nas cinco tabelas
- privilégios SELECT nas quatro tabelas de autorização, sem SELECT em `access_audit`

## Ordem para provisionar uma base nova (somente após revisão e GMUD)

1. `migrations/001_create_finance_security.sql`
2. `security/001_roles_and_grants.sql`
3. `security/002_rls_read_policies.sql`
4. `tests/001_audit_rls_readonly.sql`

**NAO execute esses scripts no `SGA-HOMOLOG` existente:** as tabelas ja foram criadas e as politicas ja estao habilitadas. Os scripts de setup possuem verificacoes para impedir reexecucao parcial.

## Limitacoes e pendencias

- Backup original em formato Custom pode conter dados e instrucoes `CREATE/DROP DATABASE`; nao inclua o dump bruto no Git sem revisao.
- Roles globais PostgreSQL nao sao exportadas em pg_dump de schema; o arquivo de roles foi reconstruido das configuracoes verificadas na conversa, nao extraido do dump.
- A migracao tem FKs para `sga.auth_users` e `sga.users`; um banco dedicado sem essas tabelas exigira redesenho dessas referencias.
- RLS por `current_setting('app.finance_login_id')` depende da integridade do backend e nao protege contra SQL arbitrario capaz de alterar essa configuracao.
- Falta testar Login B, integracao Npgsql, ausencia de BYPASSRLS em runtime, politicas completas de escrita e processo de provisionamento na infraestrutura dedicada.
- Scripts nao foram executados nesta tarefa; conferir com `pg_restore --schema-only` do mesmo backup antes de aprovar para implantacao.
