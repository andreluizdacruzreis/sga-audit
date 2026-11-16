-- Roles globais do cluster: aprovar via GMUD e revisar antes de executar.
-- Executar SOMENTE em ambiente autorizado; nao habilitar LOGIN aqui.
BEGIN;
DO $$
BEGIN
  IF current_database() <> 'SGA-HOMOLOG' THEN
    RAISE EXCEPTION 'Somente homologacao';
  END IF;
  IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname='sga_finance_app') THEN
    CREATE ROLE sga_finance_app NOLOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE NOREPLICATION NOBYPASSRLS NOINHERIT;
  END IF;
  IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname='sga_finance_runtime') THEN
    CREATE ROLE sga_finance_runtime NOLOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE NOREPLICATION NOBYPASSRLS NOINHERIT;
  END IF;
  IF EXISTS (SELECT 1 FROM pg_roles WHERE rolname IN ('sga_finance_app','sga_finance_runtime')
             AND (rolcanlogin OR rolsuper OR rolbypassrls OR rolcreatedb OR rolcreaterole OR rolinherit)) THEN
    RAISE EXCEPTION 'Role financeira com atributos nao esperados';
  END IF;
END $$;
GRANT USAGE ON SCHEMA finance_security TO sga_finance_app, sga_finance_runtime;
GRANT SELECT ON finance_security.companies, finance_security.company_members,
                finance_security.personal_grants, finance_security.business_grants
TO sga_finance_app, sga_finance_runtime;
-- access_audit permanece sem SELECT.
COMMIT;
