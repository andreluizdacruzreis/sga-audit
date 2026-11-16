-- Politicas RLS extraidas do dump PostgreSQL. Aplicar apos migration e roles.
-- Dependencia: app.finance_login_id definido pela API na MESMA transacao.
-- O GUC e alteravel pela sessao; nao constitui identidade confiavel sozinho.
BEGIN;
DO $$
BEGIN
  IF current_database() <> 'SGA-HOMOLOG' THEN
    RAISE EXCEPTION 'Somente homologacao';
  END IF;
  IF EXISTS (SELECT 1 FROM pg_policies WHERE schemaname='finance_security') THEN
    RAISE EXCEPTION 'Ja existem politicas; nao duplicar';
  END IF;
END $$;
ALTER TABLE finance_security.access_audit ENABLE ROW LEVEL SECURITY;
ALTER TABLE finance_security.access_audit FORCE ROW LEVEL SECURITY;
ALTER TABLE finance_security.business_grants ENABLE ROW LEVEL SECURITY;
ALTER TABLE finance_security.business_grants FORCE ROW LEVEL SECURITY;
ALTER TABLE finance_security.companies ENABLE ROW LEVEL SECURITY;
ALTER TABLE finance_security.companies FORCE ROW LEVEL SECURITY;
ALTER TABLE finance_security.company_members ENABLE ROW LEVEL SECURITY;
ALTER TABLE finance_security.company_members FORCE ROW LEVEL SECURITY;
ALTER TABLE finance_security.personal_grants ENABLE ROW LEVEL SECURITY;
ALTER TABLE finance_security.personal_grants FORCE ROW LEVEL SECURITY;

CREATE POLICY finance_business_grants_read ON finance_security.business_grants FOR SELECT TO sga_finance_runtime USING (((login_id = (NULLIF(current_setting('app.finance_login_id'::text, true), ''::text))::uuid) AND (revoked_at IS NULL)));
CREATE POLICY finance_companies_read ON finance_security.companies FOR SELECT TO sga_finance_runtime USING (((is_active = true) AND (EXISTS ( SELECT 1
   FROM finance_security.company_members m
  WHERE ((m.company_id = companies.id) AND (m.login_id = (NULLIF(current_setting('app.finance_login_id'::text, true), ''::text))::uuid) AND (m.revoked_at IS NULL))))));
CREATE POLICY finance_company_members_read ON finance_security.company_members FOR SELECT TO sga_finance_runtime USING (((login_id = (NULLIF(current_setting('app.finance_login_id'::text, true), ''::text))::uuid) AND (revoked_at IS NULL)));
CREATE POLICY finance_personal_read ON finance_security.personal_grants FOR SELECT TO sga_finance_runtime USING (((grantee_login_id = (NULLIF(current_setting('app.finance_login_id'::text, true), ''::text))::uuid) AND (revoked_at IS NULL)));
COMMIT;
