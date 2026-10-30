-- SGA 1.21.0-rc.1 — Problemas, Ações Corretivas e navegação por categorias
-- Execute INTEGRALMENTE no banco de HOMOLOGAÇÃO antes da publicação.
-- Em caso de falha: ROLLBACK; não grave apenas a linha de histórico.
START TRANSACTION;
DO $SGA$
BEGIN
 IF to_regclass('public."__EFMigrationsHistory"') IS NULL THEN
  RAISE EXCEPTION 'Banco sem histórico do SGA. Aplique as migrations anteriores.';
 END IF;
 IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId"='20261024195859_AddChangeManagement') THEN
  RAISE EXCEPTION 'Pré-requisito ausente: AddChangeManagement (1.20.0-rc.1).';
 END IF;
END $SGA$;


DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    ALTER TABLE sga.auth_module_access ADD "Problems" boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE TABLE sga.problem_records (
        "Id" uuid NOT NULL,
        "DepartmentId" uuid NOT NULL,
        "OwnerUserId" uuid NOT NULL,
        "VerifierUserId" uuid NOT NULL,
        "Code" character varying(40) NOT NULL,
        "Title" character varying(180) NOT NULL,
        "Description" character varying(4000) NOT NULL,
        "Impact" character varying(2000) NOT NULL,
        "State" character varying(30) NOT NULL,
        "Cycle" integer NOT NULL,
        "RootCause" character varying(4000) NOT NULL,
        "AnalysisEvidence" character varying(4000) NOT NULL,
        "Workaround" character varying(4000) NOT NULL,
        "LessonsLearned" character varying(4000) NOT NULL,
        "VerificationDue" date,
        "MonitoringStartedAt" timestamp with time zone,
        "ClosedAt" timestamp with time zone,
        "ClosureEvidence" character varying(4000) NOT NULL,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_problem_records" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_problem_cycle" CHECK ("Cycle" > 0),
        CONSTRAINT "CK_problem_people" CHECK ("OwnerUserId" <> "VerifierUserId"),
        CONSTRAINT "CK_problem_state" CHECK ("State" IN ('New','Investigating','ActionPlan','Monitoring','Closed','Cancelled')),
        CONSTRAINT "FK_problem_records_departments_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES sga.departments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_problem_records_users_OwnerUserId" FOREIGN KEY ("OwnerUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_problem_records_users_VerifierUserId" FOREIGN KEY ("VerifierUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE TABLE sga.corrective_actions (
        "Id" uuid NOT NULL,
        "ProblemId" uuid NOT NULL,
        "Cycle" integer NOT NULL,
        "OwnerUserId" uuid NOT NULL,
        "VerifierUserId" uuid NOT NULL,
        "Title" character varying(180) NOT NULL,
        "Plan" character varying(4000) NOT NULL,
        "DueDate" date NOT NULL,
        "State" character varying(30) NOT NULL,
        "ExecutionEvidence" character varying(4000) NOT NULL,
        "VerificationEvidence" character varying(4000) NOT NULL,
        "SubmittedAt" timestamp with time zone,
        "VerifiedAt" timestamp with time zone,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_corrective_actions" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_corrective_cycle" CHECK ("Cycle" > 0),
        CONSTRAINT "CK_corrective_people" CHECK ("OwnerUserId" <> "VerifierUserId"),
        CONSTRAINT "CK_corrective_state" CHECK ("State" IN ('Open','InProgress','PendingVerification','Effective','Ineffective')),
        CONSTRAINT "FK_corrective_actions_problem_records_ProblemId" FOREIGN KEY ("ProblemId") REFERENCES sga.problem_records ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_corrective_actions_users_OwnerUserId" FOREIGN KEY ("OwnerUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_corrective_actions_users_VerifierUserId" FOREIGN KEY ("VerifierUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE TABLE sga.problem_entries (
        "Id" uuid NOT NULL,
        "ProblemId" uuid NOT NULL,
        "Kind" character varying(40) NOT NULL,
        "Text" character varying(9000) NOT NULL,
        "SnapshotJson" text NOT NULL,
        "EvidenceUrl" character varying(2000) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_problem_entries" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_problem_entries_problem_records_ProblemId" FOREIGN KEY ("ProblemId") REFERENCES sga.problem_records ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE TABLE sga.problem_links (
        "Id" uuid NOT NULL,
        "ProblemId" uuid NOT NULL,
        "Kind" character varying(20) NOT NULL,
        "TargetId" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_problem_links" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_problem_link_kind" CHECK ("Kind" IN ('Ticket','Incident','Change')),
        CONSTRAINT "FK_problem_links_problem_records_ProblemId" FOREIGN KEY ("ProblemId") REFERENCES sga.problem_records ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE INDEX "IX_corrective_actions_OwnerUserId" ON sga.corrective_actions ("OwnerUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE INDEX "IX_corrective_actions_ProblemId_Cycle_State_DueDate" ON sga.corrective_actions ("ProblemId", "Cycle", "State", "DueDate");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE INDEX "IX_corrective_actions_VerifierUserId" ON sga.corrective_actions ("VerifierUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE INDEX "IX_problem_entries_ProblemId_CreatedAt" ON sga.problem_entries ("ProblemId", "CreatedAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE UNIQUE INDEX "IX_problem_links_ProblemId_Kind_TargetId" ON sga.problem_links ("ProblemId", "Kind", "TargetId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE UNIQUE INDEX "IX_problem_records_Code" ON sga.problem_records ("Code");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE INDEX "IX_problem_records_DepartmentId_State" ON sga.problem_records ("DepartmentId", "State");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE INDEX "IX_problem_records_OwnerUserId" ON sga.problem_records ("OwnerUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE INDEX "IX_problem_records_VerifierUserId" ON sga.problem_records ("VerifierUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261024202004_AddProblemManagement', '10.0.12');
    END IF;
END $EF$;

COMMIT;
