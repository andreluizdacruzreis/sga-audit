-- Auditoria nao destrutiva, nao cria dados nem altera roles.
-- Executar no Query Tool do SGA-HOMOLOG.
SELECT current_database() AS banco, current_user AS executor;
SELECT c.relname AS tabela, c.relrowsecurity AS rls, c.relforcerowsecurity AS force_rls,
       (SELECT count(*) FROM pg_policies p WHERE p.schemaname='finance_security' AND p.tablename=c.relname) AS politicas
FROM pg_class c JOIN pg_namespace n ON n.oid=c.relnamespace
WHERE n.nspname='finance_security' AND c.relkind='r' ORDER BY c.relname;
SELECT r.rolname, r.rolcanlogin, r.rolsuper, r.rolbypassrls,
       has_schema_privilege(r.rolname,'finance_security','USAGE') AS schema_usage,
       has_table_privilege(r.rolname,'finance_security.personal_grants','SELECT') AS personal_select,
       has_table_privilege(r.rolname,'finance_security.access_audit','SELECT') AS audit_select
FROM pg_roles r WHERE r.rolname IN ('sga_finance_app','sga_finance_runtime') ORDER BY r.rolname;
