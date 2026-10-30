-- SGA 1.20.0-rc.1 — Gestão de Mudanças
-- Execute integralmente no banco de HOMOLOGAÇÃO antes do deploy.
-- Caso falhe, execute ROLLBACK; não grave o histórico isoladamente.
START TRANSACTION;
DO $SGA$
BEGIN
 IF to_regclass('public."__EFMigrationsHistory"') IS NULL THEN
  RAISE EXCEPTION 'Banco sem histórico do SGA. Aplique as migrations anteriores.';
 END IF;
 IF NOT EXISTS (SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId"='20261024182710_AddTicketAccessOnboarding') THEN
  RAISE EXCEPTION 'Pré-requisito ausente: AddTicketAccessOnboarding (1.19.0-rc.1).';
 END IF;
END $SGA$;


DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    ALTER TABLE sga.auth_module_access ADD "Changes" boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE TABLE sga.change_requests (
        "Id" uuid NOT NULL,
        "DepartmentId" uuid NOT NULL,
        "RequesterUserId" uuid NOT NULL,
        "SourceTicketId" uuid,
        "Code" character varying(40) NOT NULL,
        "Title" character varying(180) NOT NULL,
        "Category" character varying(40) NOT NULL,
        "Type" character varying(40) NOT NULL,
        "Description" character varying(4000) NOT NULL,
        "BusinessReason" character varying(2000) NOT NULL,
        "AffectedScope" character varying(2000) NOT NULL,
        "Environment" character varying(40) NOT NULL,
        "AssetId" uuid NOT NULL,
        "OwnerUserId" uuid NOT NULL,
        "ApproverUserId" uuid NOT NULL,
        "ValidatorUserId" uuid NOT NULL,
        "WindowStart" timestamp with time zone NOT NULL,
        "WindowEnd" timestamp with time zone NOT NULL,
        "Impact" integer NOT NULL,
        "Likelihood" integer NOT NULL,
        "Risk" character varying(40) NOT NULL,
        "RiskAssessment" character varying(2000) NOT NULL,
        "BackupRequired" boolean NOT NULL,
        "BackupPlan" character varying(2000) NOT NULL,
        "ExecutionPlan" character varying(4000) NOT NULL,
        "ValidationPlan" character varying(2000) NOT NULL,
        "RollbackPlan" character varying(4000) NOT NULL,
        "CommunicationPlan" character varying(2000) NOT NULL,
        "EmergencyReason" character varying(2000) NOT NULL,
        "State" character varying(40) NOT NULL,
        "PlanVersion" integer NOT NULL,
        "Revision" uuid NOT NULL,
        "SubmittedAt" timestamp with time zone,
        "ApprovedAt" timestamp with time zone,
        "ApprovedBy" uuid,
        "RiskApprovedAt" timestamp with time zone,
        "RiskApprovedBy" uuid,
        "StartedAt" timestamp with time zone,
        "FinishedAt" timestamp with time zone,
        "ClosedAt" timestamp with time zone,
        "Outcome" character varying(40) NOT NULL,
        "CompletionEvidence" character varying(4000) NOT NULL,
        "ValidationEvidence" character varying(4000) NOT NULL,
        "BackupEvidence" character varying(4000) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_change_requests" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_change_risk" CHECK ("Impact" BETWEEN 1 AND 3 AND "Likelihood" BETWEEN 1 AND 3),
        CONSTRAINT "CK_change_separation" CHECK ("ApproverUserId" <> "RequesterUserId" AND "ApproverUserId" <> "OwnerUserId" AND "ValidatorUserId" <> "OwnerUserId"),
        CONSTRAINT "CK_change_state" CHECK ("State" IN ('Draft','PendingApproval','Approved','Scheduled','Executing','PendingValidation','Closed','Rejected','Cancelled')),
        CONSTRAINT "CK_change_window" CHECK ("WindowEnd" > "WindowStart"),
        CONSTRAINT "FK_change_requests_assets_AssetId" FOREIGN KEY ("AssetId") REFERENCES sga.assets ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_change_requests_departments_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES sga.departments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_change_requests_service_tickets_SourceTicketId" FOREIGN KEY ("SourceTicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_change_requests_users_ApprovedBy" FOREIGN KEY ("ApprovedBy") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_change_requests_users_ApproverUserId" FOREIGN KEY ("ApproverUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_change_requests_users_OwnerUserId" FOREIGN KEY ("OwnerUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_change_requests_users_RequesterUserId" FOREIGN KEY ("RequesterUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_change_requests_users_RiskApprovedBy" FOREIGN KEY ("RiskApprovedBy") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_change_requests_users_ValidatorUserId" FOREIGN KEY ("ValidatorUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE TABLE sga.change_entries (
        "Id" uuid NOT NULL,
        "ChangeId" uuid NOT NULL,
        "Kind" character varying(40) NOT NULL,
        "Description" character varying(9000) NOT NULL,
        "SnapshotJson" text NOT NULL,
        "EvidenceUrl" character varying(2000) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_change_entries" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_change_entries_change_requests_ChangeId" FOREIGN KEY ("ChangeId") REFERENCES sga.change_requests ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE INDEX "IX_change_entries_ChangeId_CreatedAt" ON sga.change_entries ("ChangeId", "CreatedAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE INDEX "IX_change_requests_ApprovedBy" ON sga.change_requests ("ApprovedBy");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE INDEX "IX_change_requests_ApproverUserId" ON sga.change_requests ("ApproverUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE INDEX "IX_change_requests_AssetId_Environment_WindowStart" ON sga.change_requests ("AssetId", "Environment", "WindowStart");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE UNIQUE INDEX "IX_change_requests_Code" ON sga.change_requests ("Code");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE INDEX "IX_change_requests_DepartmentId_State_WindowStart" ON sga.change_requests ("DepartmentId", "State", "WindowStart");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE INDEX "IX_change_requests_OwnerUserId" ON sga.change_requests ("OwnerUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE INDEX "IX_change_requests_RequesterUserId" ON sga.change_requests ("RequesterUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE INDEX "IX_change_requests_RiskApprovedBy" ON sga.change_requests ("RiskApprovedBy");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE INDEX "IX_change_requests_SourceTicketId" ON sga.change_requests ("SourceTicketId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE INDEX "IX_change_requests_ValidatorUserId" ON sga.change_requests ("ValidatorUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261024195859_AddChangeManagement', '10.0.12');
    END IF;
END $EF$;

COMMIT;
