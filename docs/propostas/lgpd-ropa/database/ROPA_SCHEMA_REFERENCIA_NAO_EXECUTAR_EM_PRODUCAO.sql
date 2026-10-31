-- SGA 1.38.0-rc.1 / LGPD ROPA
-- MODELO DE REFERÊNCIA: NÃO EXECUTAR EM PRODUÇÃO.
-- Traduzir para entidades e migrations EF Core depois de inspecionar SgaDbContext
-- e os tipos de IDs dos usuários/departamentos/aplicações existentes.
-- PostgreSQL 16+; gen_random_uuid() disponível nas versões suportadas.
BEGIN;
CREATE SCHEMA IF NOT EXISTS privacy;

CREATE TABLE IF NOT EXISTS privacy.ropa_activities (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    code varchar(32) NOT NULL UNIQUE,
    name varchar(240) NOT NULL,
    business_process varchar(240) NOT NULL,
    department_ref varchar(120),       -- Integrar com FK real do catálogo de departamentos
    owner_user_ref varchar(120),       -- Integrar com usuário SGA
    reviewer_user_ref varchar(120),
    agent_role varchar(32) NOT NULL
      CHECK (agent_role IN ('CONTROLLER','PROCESSOR','JOINT_CONTROLLER')),
    controller_name varchar(240),
    processor_instruction_ref varchar(240),
    purpose text NOT NULL,
    necessity_justification text,
    processing_operations text,
    information_origin text,
    collection_channel text,
    storage_location text,
    retention_rule text,
    retention_trigger text,
    disposal_method text,
    security_measures text,
    international_transfer_declared boolean NOT NULL DEFAULT false,
    no_sharing_declared boolean NOT NULL DEFAULT false,
    children_best_interest_notes text,
    privacy_risk_notes text,
    status varchar(24) NOT NULL DEFAULT 'DRAFT'
      CHECK (status IN ('DRAFT','IN_REVIEW','APPROVED','RETIRED')),
    current_version integer NOT NULL DEFAULT 1 CHECK (current_version > 0),
    row_version bigint NOT NULL DEFAULT 1 CHECK (row_version > 0),
    last_reviewed_at timestamptz,
    next_review_due_at timestamptz,
    approved_at timestamptz,
    retired_at timestamptz,
    retirement_reason text,
    created_at timestamptz NOT NULL DEFAULT now(),
    created_by varchar(160) NOT NULL,
    updated_at timestamptz NOT NULL DEFAULT now(),
    updated_by varchar(160) NOT NULL
);
CREATE INDEX IF NOT EXISTS ix_ropa_activities_status_dept
    ON privacy.ropa_activities (status, department_ref);
CREATE INDEX IF NOT EXISTS ix_ropa_activities_next_review
    ON privacy.ropa_activities (next_review_due_at);

CREATE TABLE IF NOT EXISTS privacy.ropa_subject_categories (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    activity_id uuid NOT NULL REFERENCES privacy.ropa_activities(id) ON DELETE RESTRICT,
    category_name varchar(180) NOT NULL,
    includes_children boolean NOT NULL DEFAULT false,
    includes_adolescents boolean NOT NULL DEFAULT false,
    description text
);
CREATE INDEX IF NOT EXISTS ix_ropa_subject_categories_activity
    ON privacy.ropa_subject_categories (activity_id);

CREATE TABLE IF NOT EXISTS privacy.ropa_data_categories (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    activity_id uuid NOT NULL REFERENCES privacy.ropa_activities(id) ON DELETE RESTRICT,
    category_name varchar(180) NOT NULL,
    is_sensitive boolean NOT NULL DEFAULT false,
    legal_basis_code varchar(20),     -- Ex.: ART7_II, ART11_II_A; não inferir automaticamente.
    legal_basis_justification text,
    examples_without_personal_values text,
    CHECK (
      legal_basis_code IS NULL OR
      (is_sensitive = true AND legal_basis_code LIKE 'ART11_%') OR
      (is_sensitive = false AND legal_basis_code LIKE 'ART7_%')
    )
);
CREATE INDEX IF NOT EXISTS ix_ropa_data_categories_activity
    ON privacy.ropa_data_categories (activity_id);

CREATE TABLE IF NOT EXISTS privacy.ropa_systems (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    activity_id uuid NOT NULL REFERENCES privacy.ropa_activities(id) ON DELETE RESTRICT,
    application_ref varchar(120),     -- Integrar com catálogo de aplicativos do SGA
    asset_ref varchar(120),           -- Integrar com inventário do SGA
    system_name varchar(240) NOT NULL,
    environment varchar(80),
    location_country varchar(80),
    notes text
);
CREATE INDEX IF NOT EXISTS ix_ropa_systems_activity
    ON privacy.ropa_systems (activity_id);

CREATE TABLE IF NOT EXISTS privacy.ropa_sharing (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    activity_id uuid NOT NULL REFERENCES privacy.ropa_activities(id) ON DELETE RESTRICT,
    recipient_name varchar(240) NOT NULL,
    recipient_role varchar(32) NOT NULL
      CHECK (recipient_role IN ('CONTROLLER','PROCESSOR','SUBPROCESSOR','OTHER')),
    sharing_purpose text NOT NULL,
    receiving_country varchar(80),
    cross_border boolean NOT NULL DEFAULT false,
    transfer_mechanism text,
    contract_or_evidence_ref varchar(240)
);
CREATE INDEX IF NOT EXISTS ix_ropa_sharing_activity
    ON privacy.ropa_sharing (activity_id);

-- Snapshots de versões. Revisões aprovadas não devem ser sobrescritas.
CREATE TABLE IF NOT EXISTS privacy.ropa_revisions (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    activity_id uuid NOT NULL REFERENCES privacy.ropa_activities(id) ON DELETE RESTRICT,
    version_no integer NOT NULL CHECK (version_no > 0),
    snapshot jsonb NOT NULL,
    sha256_hex char(64) NOT NULL CHECK (sha256_hex ~ '^[0-9a-fA-F]{64}$'),
    change_summary text NOT NULL,
    status_at_revision varchar(24) NOT NULL,
    recorded_at timestamptz NOT NULL DEFAULT now(),
    recorded_by varchar(160) NOT NULL,
    UNIQUE (activity_id, version_no)
);

-- Aprovações/devoluções; sem exclusão via API.
CREATE TABLE IF NOT EXISTS privacy.ropa_reviews (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    activity_id uuid NOT NULL REFERENCES privacy.ropa_activities(id) ON DELETE RESTRICT,
    version_no integer NOT NULL CHECK (version_no > 0),
    decision varchar(20) NOT NULL
      CHECK (decision IN ('APPROVED','RETURNED')),
    reviewer_ref varchar(160) NOT NULL,
    rationale text NOT NULL,
    decided_at timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX IF NOT EXISTS ix_ropa_reviews_activity
    ON privacy.ropa_reviews (activity_id, decided_at DESC);

-- Eventos auditáveis; inserts pela aplicação em transação junto à alteração.
CREATE TABLE IF NOT EXISTS privacy.ropa_events (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    activity_id uuid NOT NULL REFERENCES privacy.ropa_activities(id) ON DELETE RESTRICT,
    event_type varchar(64) NOT NULL,
    actor_ref varchar(160) NOT NULL,
    event_at timestamptz NOT NULL DEFAULT now(),
    details jsonb NOT NULL DEFAULT '{}'::jsonb
);
CREATE INDEX IF NOT EXISTS ix_ropa_events_activity_time
    ON privacy.ropa_events (activity_id, event_at DESC);

-- Exportações: guardar metadados mínimos, não o PDF/CSV gerado.
CREATE TABLE IF NOT EXISTS privacy.ropa_export_audit (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    requested_by varchar(160) NOT NULL,
    format varchar(10) NOT NULL CHECK (format IN ('CSV','PDF')),
    scope_description text,
    data_version varchar(80),
    sha256_hex char(64) CHECK (sha256_hex IS NULL OR sha256_hex ~ '^[0-9a-fA-F]{64}$'),
    generated_at timestamptz NOT NULL DEFAULT now()
);

-- Este SQL NÃO deve ser aplicado sem revisão da equipe e migration EF Core.
-- Além disso, implementar autorização, imutabilidade de revisões, aprovações,
-- relatórios e consistência de row_version no serviço; DDL isolada não basta.
COMMIT;
