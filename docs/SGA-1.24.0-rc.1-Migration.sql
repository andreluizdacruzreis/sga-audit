-- SGA 1.24.0-rc.1 — Checklists de admissão por departamento
-- Execute INTEGRALMENTE no banco de HOMOLOGAÇÃO antes do deploy 1.24.
-- Script transacional e idempotente. Não grave somente a linha de histórico.
START TRANSACTION;
DO $SGA$
BEGIN
 IF to_regclass('public."__EFMigrationsHistory"') IS NULL THEN
  RAISE EXCEPTION 'Banco sem histórico SGA. Aplique as migrations anteriores.';
 END IF;
 IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId"='20261024215750_AddTicketEquipmentCustody') THEN
  RAISE EXCEPTION 'Pré-requisito ausente: AddTicketEquipmentCustody (1.23).';
 END IF;
END $SGA$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    CREATE TABLE sga.admission_checklists (
        "Id" uuid NOT NULL,
        "TicketId" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "DepartmentId" uuid NOT NULL,
        "Title" character varying(160) NOT NULL,
        "TemplateVersion" integer NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_admission_checklists" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_admission_checklists_departments_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES sga.departments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_admission_checklists_service_tickets_TicketId" FOREIGN KEY ("TicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_admission_checklists_users_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    CREATE TABLE sga.admission_templates (
        "Id" uuid NOT NULL,
        "DepartmentId" uuid NOT NULL,
        "Title" character varying(160) NOT NULL,
        "StepsJson" text NOT NULL,
        "Active" boolean NOT NULL,
        "Version" integer NOT NULL,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_admission_templates" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_admission_templates_departments_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES sga.departments ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    CREATE TABLE sga.admission_checklist_steps (
        "Id" uuid NOT NULL,
        "ChecklistId" uuid NOT NULL,
        "Kind" character varying(30) NOT NULL,
        "Title" character varying(160) NOT NULL,
        "Instructions" character varying(2000) NOT NULL,
        "Required" boolean NOT NULL,
        "OwnerRole" character varying(30) NOT NULL,
        "OwnerUserId" uuid,
        "DueOn" date NOT NULL,
        "Position" integer NOT NULL,
        "DocumentId" uuid,
        "State" character varying(30) NOT NULL,
        "Evidence" character varying(4000) NOT NULL,
        "EvidenceAttachmentId" uuid,
        "CompletedBy" uuid,
        "CompletedAt" timestamp with time zone,
        "ExceptionRequestedBy" uuid,
        "ExceptionRequestedAt" timestamp with time zone,
        "ExceptionReason" character varying(1000) NOT NULL,
        "ExceptionDecidedBy" uuid,
        "ExceptionDecidedAt" timestamp with time zone,
        "ExceptionDecision" character varying(1000) NOT NULL,
        "FinalState" character varying(30) NOT NULL,
        "FinalEvidence" character varying(4000) NOT NULL,
        "SealedAt" timestamp with time zone,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_admission_checklist_steps" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_admission_exception_separation" CHECK ("ExceptionDecidedBy" IS NULL OR "ExceptionRequestedBy" <> "ExceptionDecidedBy"),
        CONSTRAINT "CK_admission_step_kind" CHECK ("Kind" IN ('Approval','Provision','Equipment','Terms','Acknowledgements','Manual')),
        CONSTRAINT "CK_admission_step_state" CHECK ("State" IN ('Pending','Completed','ExceptionRequested','ExceptionRejected','Waived')),
        CONSTRAINT "FK_admission_checklist_steps_admission_checklists_ChecklistId" FOREIGN KEY ("ChecklistId") REFERENCES sga.admission_checklists ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_admission_checklist_steps_governance_documents_DocumentId" FOREIGN KEY ("DocumentId") REFERENCES sga.governance_documents ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_admission_checklist_steps_ticket_attachments_EvidenceAttach~" FOREIGN KEY ("EvidenceAttachmentId") REFERENCES sga.ticket_attachments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_admission_checklist_steps_users_OwnerUserId" FOREIGN KEY ("OwnerUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    CREATE UNIQUE INDEX "IX_admission_checklist_steps_ChecklistId_Position" ON sga.admission_checklist_steps ("ChecklistId", "Position");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    CREATE INDEX "IX_admission_checklist_steps_DocumentId" ON sga.admission_checklist_steps ("DocumentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    CREATE INDEX "IX_admission_checklist_steps_EvidenceAttachmentId" ON sga.admission_checklist_steps ("EvidenceAttachmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    CREATE INDEX "IX_admission_checklist_steps_OwnerUserId_State_DueOn" ON sga.admission_checklist_steps ("OwnerUserId", "State", "DueOn");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    CREATE INDEX "IX_admission_checklists_DepartmentId" ON sga.admission_checklists ("DepartmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    CREATE INDEX "IX_admission_checklists_EmployeeId" ON sga.admission_checklists ("EmployeeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    CREATE UNIQUE INDEX "IX_admission_checklists_TicketId" ON sga.admission_checklists ("TicketId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    CREATE UNIQUE INDEX "IX_admission_templates_DepartmentId" ON sga.admission_templates ("DepartmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261024222527_AddAdmissionChecklists', '10.0.12');
    END IF;
END $EF$;

COMMIT;
