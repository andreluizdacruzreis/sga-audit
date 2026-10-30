-- SGA 1.27.0-rc.1 — Matriz de Controles e Evidências
-- Execute integralmente no banco de HOMOLOGAÇÃO após uma cópia de segurança.
-- Em caso de falha: ROLLBACK; depois investigue o PRIMEIRO erro.
-- Não insira o histórico do EF manualmente. UTF-8 sem BOM.
START TRANSACTION;
SELECT pg_advisory_xact_lock(734719056);
DO $SGA$
BEGIN
 IF to_regclass('public."__EFMigrationsHistory"') IS NULL THEN
  RAISE EXCEPTION 'Banco sem histórico. Use o SQL acumulado desta versão.';
 END IF;
 IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId"='20261024235729_AddOffboardingChecklists') THEN
  RAISE EXCEPTION 'Pré-requisito ausente: AddOffboardingChecklists (1.25). Use o SQL acumulado.';
 END IF;
END $SGA$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE TABLE sga.compliance_controls (
        "Id" uuid NOT NULL,
        "DepartmentId" uuid NOT NULL,
        "OwnerUserId" uuid NOT NULL,
        "ReviewerUserId" uuid NOT NULL,
        "Code" character varying(30) NOT NULL,
        "Title" character varying(180) NOT NULL,
        "Objective" character varying(4000) NOT NULL,
        "Category" character varying(20) NOT NULL,
        "Frequency" character varying(20) NOT NULL,
        "Archived" boolean NOT NULL,
        "Cycle" integer NOT NULL,
        "NextReviewOn" date,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_compliance_controls" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_control_category" CHECK ("Category" IN ('Access','People','Assets','Policies')),
        CONSTRAINT "CK_control_cycle" CHECK ("Cycle" > 0),
        CONSTRAINT "CK_control_frequency" CHECK ("Frequency" IN ('Monthly','Quarterly','Semiannual','Annual','AdHoc')),
        CONSTRAINT "CK_control_people" CHECK ("OwnerUserId" <> "ReviewerUserId"),
        CONSTRAINT "FK_compliance_controls_departments_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES sga.departments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_compliance_controls_users_OwnerUserId" FOREIGN KEY ("OwnerUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_compliance_controls_users_ReviewerUserId" FOREIGN KEY ("ReviewerUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE TABLE sga.control_assessments (
        "Id" uuid NOT NULL,
        "ControlId" uuid NOT NULL,
        "Cycle" integer NOT NULL,
        "DueOn" date NOT NULL,
        "State" character varying(30) NOT NULL,
        "Result" character varying(30) NOT NULL,
        "Rationale" character varying(4000) NOT NULL,
        "ReviewReason" character varying(4000) NOT NULL,
        "ProofJson" text NOT NULL,
        "SubmittedBy" uuid,
        "SubmittedAt" timestamp with time zone,
        "ReviewedBy" uuid,
        "ReviewedAt" timestamp with time zone,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_control_assessments" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_assessment_result" CHECK ("Result" IN ('Pending','Met','Partial','NotMet','NotApplicable')),
        CONSTRAINT "CK_assessment_separation" CHECK ("ReviewedBy" IS NULL OR "SubmittedBy" <> "ReviewedBy"),
        CONSTRAINT "CK_assessment_state" CHECK ("State" IN ('Draft','PendingReview','Approved')),
        CONSTRAINT "FK_control_assessments_compliance_controls_ControlId" FOREIGN KEY ("ControlId") REFERENCES sga.compliance_controls ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_control_assessments_users_ReviewedBy" FOREIGN KEY ("ReviewedBy") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_control_assessments_users_SubmittedBy" FOREIGN KEY ("SubmittedBy") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE TABLE sga.control_entries (
        "Id" uuid NOT NULL,
        "ControlId" uuid NOT NULL,
        "AssessmentId" uuid NOT NULL,
        "Action" character varying(40) NOT NULL,
        "Reason" character varying(4000) NOT NULL,
        "ProofJson" text NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_control_entries" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_control_entries_compliance_controls_ControlId" FOREIGN KEY ("ControlId") REFERENCES sga.compliance_controls ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_control_entries_control_assessments_AssessmentId" FOREIGN KEY ("AssessmentId") REFERENCES sga.control_assessments ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE TABLE sga.control_evidence (
        "Id" uuid NOT NULL,
        "Removed" boolean NOT NULL,
        "AssessmentId" uuid NOT NULL,
        "Kind" character varying(30) NOT NULL,
        "TargetId" uuid NOT NULL,
        "Reason" character varying(2000) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_control_evidence" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_control_evidence_kind" CHECK ("Kind" IN ('Ticket','ReviewCampaign','NotebookTerm','PolicyVersion')),
        CONSTRAINT "FK_control_evidence_control_assessments_AssessmentId" FOREIGN KEY ("AssessmentId") REFERENCES sga.control_assessments ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE UNIQUE INDEX "IX_compliance_controls_Code" ON sga.compliance_controls ("Code");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE INDEX "IX_compliance_controls_DepartmentId_Archived" ON sga.compliance_controls ("DepartmentId", "Archived");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE INDEX "IX_compliance_controls_OwnerUserId" ON sga.compliance_controls ("OwnerUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE INDEX "IX_compliance_controls_ReviewerUserId" ON sga.compliance_controls ("ReviewerUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE UNIQUE INDEX "IX_control_assessments_ControlId_Cycle" ON sga.control_assessments ("ControlId", "Cycle");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE INDEX "IX_control_assessments_ReviewedBy" ON sga.control_assessments ("ReviewedBy");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE INDEX "IX_control_assessments_SubmittedBy" ON sga.control_assessments ("SubmittedBy");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE INDEX "IX_control_entries_AssessmentId" ON sga.control_entries ("AssessmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE INDEX "IX_control_entries_ControlId_CreatedAt" ON sga.control_entries ("ControlId", "CreatedAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE UNIQUE INDEX "IX_control_evidence_AssessmentId_Kind_TargetId" ON sga.control_evidence ("AssessmentId", "Kind", "TargetId") WHERE "Removed" = FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261025010354_AddComplianceControlMatrix', '10.0.12');
    END IF;
END $EF$;

COMMIT;
