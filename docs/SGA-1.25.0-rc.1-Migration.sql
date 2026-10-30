-- SGA 1.25.0-rc.1 — Execute o arquivo inteiro no banco de HOMOLOGAÇÃO.
-- Faça backup antes. Em caso de falha: ROLLBACK; e investigue o PRIMEIRO erro.
-- Não insira linhas de histórico manualmente.
START TRANSACTION;
SELECT pg_advisory_xact_lock(734719056);
DO $SGA$
BEGIN
 IF to_regclass('public."__EFMigrationsHistory"') IS NULL THEN
  RAISE EXCEPTION 'Banco sem histórico: utilize o SQL acumulado desta versão.';
 END IF;
 IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId"='20261024222527_AddAdmissionChecklists') THEN
  RAISE EXCEPTION 'Pré-requisito ausente: AddAdmissionChecklists (1.24). Utilize o SQL acumulado.';
 END IF;
END $SGA$;
﻿
DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    ALTER TABLE sga.notebook_custodies ADD "ReturnSourceTicketId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE TABLE sga.offboarding_checklists (
        "Id" uuid NOT NULL,
        "TicketId" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "EmployeeDepartmentId" uuid NOT NULL,
        "Reference" character varying(30) NOT NULL,
        "EffectiveDate" date NOT NULL,
        "State" character varying(30) NOT NULL,
        "Revision" uuid NOT NULL,
        "PrivacyPolicyVersionId" uuid,
        "PrivacyOwnerId" uuid,
        "PrivacyReviewOn" date,
        "PrivacyReviewedAt" timestamp with time zone,
        "PrivacyReviewedBy" uuid,
        "LegalHold" boolean NOT NULL,
        "HoldReason" character varying(1000) NOT NULL,
        "HoldEstablishedBy" uuid,
        "HoldEstablishedAt" timestamp with time zone,
        "PrivacyEvidence" character varying(4000) NOT NULL,
        "CompletedAt" timestamp with time zone,
        "FinalProofJson" text NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_offboarding_checklists" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_offboarding_state" CHECK ("State" IN ('Open','Completed','Cancelled')),
        CONSTRAINT "FK_offboarding_checklists_departments_EmployeeDepartmentId" FOREIGN KEY ("EmployeeDepartmentId") REFERENCES sga.departments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_offboarding_checklists_governance_document_versions_Privacy~" FOREIGN KEY ("PrivacyPolicyVersionId") REFERENCES sga.governance_document_versions ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_offboarding_checklists_service_tickets_TicketId" FOREIGN KEY ("TicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_offboarding_checklists_users_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_offboarding_checklists_users_PrivacyOwnerId" FOREIGN KEY ("PrivacyOwnerId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE TABLE sga.offboarding_equipment (
        "Id" uuid NOT NULL,
        "ChecklistId" uuid NOT NULL,
        "CustodyId" uuid NOT NULL,
        "NotebookId" uuid NOT NULL,
        "AssetTag" character varying(80) NOT NULL,
        "SerialNumber" character varying(120) NOT NULL,
        "EquipmentType" character varying(30) NOT NULL,
        "Model" character varying(300) NOT NULL,
        "OwnerUserId" uuid,
        "DueOn" date NOT NULL,
        "DataTreatment" character varying(30) NOT NULL,
        "ProcedureReference" character varying(300) NOT NULL,
        "DataEvidence" character varying(4000) NOT NULL,
        "DataReviewedBy" uuid,
        "DataReviewedAt" timestamp with time zone,
        "ReleasedAt" timestamp with time zone,
        "ReleasedBy" uuid,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_offboarding_equipment" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_offboarding_data_treatment" CHECK ("DataTreatment" IN ('Pending','Sanitized','RestrictedStorage','NoDataMedia')),
        CONSTRAINT "FK_offboarding_equipment_notebook_custodies_CustodyId" FOREIGN KEY ("CustodyId") REFERENCES sga.notebook_custodies ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_offboarding_equipment_notebooks_NotebookId" FOREIGN KEY ("NotebookId") REFERENCES sga.notebooks ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_offboarding_equipment_offboarding_checklists_ChecklistId" FOREIGN KEY ("ChecklistId") REFERENCES sga.offboarding_checklists ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_offboarding_equipment_users_OwnerUserId" FOREIGN KEY ("OwnerUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE TABLE sga.offboarding_exceptions (
        "Id" uuid NOT NULL,
        "EquipmentId" uuid NOT NULL,
        "Kind" character varying(30) NOT NULL,
        "RequestedBy" uuid NOT NULL,
        "Reason" character varying(1000) NOT NULL,
        "State" character varying(30) NOT NULL,
        "DecidedBy" uuid,
        "DecidedAt" timestamp with time zone,
        "Decision" character varying(1000) NOT NULL,
        "FollowUpOn" date,
        "FollowUpOwnerId" uuid,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_offboarding_exceptions" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_offboarding_exception_followup" CHECK ("State" <> 'Approved' OR ("FollowUpOn" IS NOT NULL AND "FollowUpOwnerId" IS NOT NULL)),
        CONSTRAINT "CK_offboarding_exception_kind" CHECK ("Kind" IN ('Return','SignedReturn')),
        CONSTRAINT "CK_offboarding_exception_separation" CHECK ("DecidedBy" IS NULL OR "DecidedBy" <> "RequestedBy"),
        CONSTRAINT "CK_offboarding_exception_state" CHECK ("State" IN ('Requested','Approved','Rejected','Withdrawn')),
        CONSTRAINT "FK_offboarding_exceptions_offboarding_equipment_EquipmentId" FOREIGN KEY ("EquipmentId") REFERENCES sga.offboarding_equipment ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_offboarding_exceptions_users_FollowUpOwnerId" FOREIGN KEY ("FollowUpOwnerId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE INDEX "IX_notebook_custodies_ReturnSourceTicketId" ON sga.notebook_custodies ("ReturnSourceTicketId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE INDEX "IX_offboarding_checklists_EmployeeDepartmentId" ON sga.offboarding_checklists ("EmployeeDepartmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE UNIQUE INDEX "IX_offboarding_checklists_EmployeeId" ON sga.offboarding_checklists ("EmployeeId") WHERE "State" = 'Open';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE INDEX "IX_offboarding_checklists_PrivacyOwnerId_PrivacyReviewOn" ON sga.offboarding_checklists ("PrivacyOwnerId", "PrivacyReviewOn");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE INDEX "IX_offboarding_checklists_PrivacyPolicyVersionId" ON sga.offboarding_checklists ("PrivacyPolicyVersionId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE UNIQUE INDEX "IX_offboarding_checklists_Reference" ON sga.offboarding_checklists ("Reference");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE UNIQUE INDEX "IX_offboarding_checklists_TicketId" ON sga.offboarding_checklists ("TicketId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE UNIQUE INDEX "IX_offboarding_equipment_ChecklistId_CustodyId" ON sga.offboarding_equipment ("ChecklistId", "CustodyId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE INDEX "IX_offboarding_equipment_CustodyId" ON sga.offboarding_equipment ("CustodyId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE INDEX "IX_offboarding_equipment_NotebookId" ON sga.offboarding_equipment ("NotebookId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE INDEX "IX_offboarding_equipment_OwnerUserId_DueOn" ON sga.offboarding_equipment ("OwnerUserId", "DueOn");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE UNIQUE INDEX "IX_offboarding_exceptions_EquipmentId_Kind" ON sga.offboarding_exceptions ("EquipmentId", "Kind") WHERE "State" = 'Requested';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE INDEX "IX_offboarding_exceptions_FollowUpOwnerId" ON sga.offboarding_exceptions ("FollowUpOwnerId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    ALTER TABLE sga.notebook_custodies ADD CONSTRAINT "FK_notebook_custodies_service_tickets_ReturnSourceTicketId" FOREIGN KEY ("ReturnSourceTicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261024235729_AddOffboardingChecklists', '10.0.12');
    END IF;
END $EF$;

COMMIT;
