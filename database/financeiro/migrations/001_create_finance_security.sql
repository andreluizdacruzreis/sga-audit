-- SGA Financeiro | snapshot do schema exportado em 16/11/2026
-- IMPORTANTE: script para provisionar uma base NOVA, nao executar no SGA-HOMOLOG existente.
-- Requer sga.users e sga.auth_users ja criadas e role com privilegios de DDL.
BEGIN;
DO $$
BEGIN
  IF current_database() NOT IN ('SGA-HOMOLOG') THEN
    RAISE EXCEPTION 'Este snapshot de homologacao permite somente SGA-HOMOLOG; adaptar sob GMUD para outra base';
  END IF;
  IF to_regnamespace('finance_security') IS NOT NULL THEN
    RAISE EXCEPTION 'finance_security ja existe; nao executar migração inicial por cima';
  END IF;
  IF to_regclass('sga.auth_users') IS NULL OR to_regclass('sga.users') IS NULL THEN
    RAISE EXCEPTION 'Dependencias sga.auth_users e sga.users ausentes';
  END IF;
END $$;
CREATE SCHEMA finance_security;
CREATE TABLE finance_security.access_audit (
    id uuid DEFAULT gen_random_uuid() NOT NULL,
    actor_login_id uuid,
    action character varying(100) NOT NULL,
    entity_type character varying(100) NOT NULL,
    entity_id uuid,
    details jsonb DEFAULT '{}'::jsonb NOT NULL,
    created_at timestamp with time zone DEFAULT now() NOT NULL
);

CREATE TABLE finance_security.business_grants (
    id uuid DEFAULT gen_random_uuid() NOT NULL,
    company_id uuid NOT NULL,
    login_id uuid NOT NULL,
    can_read boolean DEFAULT false NOT NULL,
    can_write boolean DEFAULT false NOT NULL,
    can_approve boolean DEFAULT false NOT NULL,
    granted_by_login_id uuid NOT NULL,
    granted_at timestamp with time zone DEFAULT now() NOT NULL,
    revoked_at timestamp with time zone,
    CONSTRAINT ck_fin_business_dates CHECK (((revoked_at IS NULL) OR (revoked_at >= granted_at)))
);

CREATE TABLE finance_security.companies (
    id uuid DEFAULT gen_random_uuid() NOT NULL,
    name character varying(200) NOT NULL,
    document_number character varying(20),
    is_active boolean DEFAULT true NOT NULL,
    created_at timestamp with time zone DEFAULT now() NOT NULL,
    created_by_login_id uuid NOT NULL,
    CONSTRAINT ck_fin_companies_name CHECK ((length(btrim((name)::text)) > 0))
);

CREATE TABLE finance_security.company_members (
    id uuid DEFAULT gen_random_uuid() NOT NULL,
    company_id uuid NOT NULL,
    login_id uuid NOT NULL,
    granted_by_login_id uuid NOT NULL,
    granted_at timestamp with time zone DEFAULT now() NOT NULL,
    revoked_at timestamp with time zone,
    CONSTRAINT ck_fin_members_dates CHECK (((revoked_at IS NULL) OR (revoked_at >= granted_at)))
);

CREATE TABLE finance_security.personal_grants (
    id uuid DEFAULT gen_random_uuid() NOT NULL,
    owner_user_id uuid NOT NULL,
    grantee_login_id uuid NOT NULL,
    can_read boolean DEFAULT false NOT NULL,
    can_write boolean DEFAULT false NOT NULL,
    granted_by_login_id uuid NOT NULL,
    granted_at timestamp with time zone DEFAULT now() NOT NULL,
    revoked_at timestamp with time zone,
    CONSTRAINT ck_fin_personal_dates CHECK (((revoked_at IS NULL) OR (revoked_at >= granted_at)))
);

ALTER TABLE ONLY finance_security.access_audit
    ADD CONSTRAINT access_audit_pkey PRIMARY KEY (id);
ALTER TABLE ONLY finance_security.business_grants
    ADD CONSTRAINT business_grants_pkey PRIMARY KEY (id);
ALTER TABLE ONLY finance_security.companies
    ADD CONSTRAINT companies_pkey PRIMARY KEY (id);
ALTER TABLE ONLY finance_security.company_members
    ADD CONSTRAINT company_members_pkey PRIMARY KEY (id);
ALTER TABLE ONLY finance_security.personal_grants
    ADD CONSTRAINT personal_grants_pkey PRIMARY KEY (id);
ALTER TABLE ONLY finance_security.access_audit
    ADD CONSTRAINT access_audit_actor_login_id_fkey FOREIGN KEY (actor_login_id) REFERENCES sga.auth_users("Id");
ALTER TABLE ONLY finance_security.business_grants
    ADD CONSTRAINT business_grants_company_id_fkey FOREIGN KEY (company_id) REFERENCES finance_security.companies(id);
ALTER TABLE ONLY finance_security.business_grants
    ADD CONSTRAINT business_grants_granted_by_login_id_fkey FOREIGN KEY (granted_by_login_id) REFERENCES sga.auth_users("Id");
ALTER TABLE ONLY finance_security.business_grants
    ADD CONSTRAINT business_grants_login_id_fkey FOREIGN KEY (login_id) REFERENCES sga.auth_users("Id");
ALTER TABLE ONLY finance_security.companies
    ADD CONSTRAINT companies_created_by_login_id_fkey FOREIGN KEY (created_by_login_id) REFERENCES sga.auth_users("Id");
ALTER TABLE ONLY finance_security.company_members
    ADD CONSTRAINT company_members_company_id_fkey FOREIGN KEY (company_id) REFERENCES finance_security.companies(id);
ALTER TABLE ONLY finance_security.company_members
    ADD CONSTRAINT company_members_granted_by_login_id_fkey FOREIGN KEY (granted_by_login_id) REFERENCES sga.auth_users("Id");
ALTER TABLE ONLY finance_security.company_members
    ADD CONSTRAINT company_members_login_id_fkey FOREIGN KEY (login_id) REFERENCES sga.auth_users("Id");
ALTER TABLE ONLY finance_security.personal_grants
    ADD CONSTRAINT personal_grants_granted_by_login_id_fkey FOREIGN KEY (granted_by_login_id) REFERENCES sga.auth_users("Id");
ALTER TABLE ONLY finance_security.personal_grants
    ADD CONSTRAINT personal_grants_grantee_login_id_fkey FOREIGN KEY (grantee_login_id) REFERENCES sga.auth_users("Id");
ALTER TABLE ONLY finance_security.personal_grants
    ADD CONSTRAINT personal_grants_owner_user_id_fkey FOREIGN KEY (owner_user_id) REFERENCES sga.users("Id");

CREATE INDEX ix_fin_access_audit_created ON finance_security.access_audit USING btree (created_at DESC);
CREATE UNIQUE INDEX ux_fin_business_grant_active ON finance_security.business_grants USING btree (company_id, login_id) WHERE (revoked_at IS NULL);
CREATE UNIQUE INDEX ux_fin_company_member_active ON finance_security.company_members USING btree (company_id, login_id) WHERE (revoked_at IS NULL);
CREATE UNIQUE INDEX ux_fin_personal_grant_active ON finance_security.personal_grants USING btree (owner_user_id, grantee_login_id) WHERE (revoked_at IS NULL);
COMMIT;
