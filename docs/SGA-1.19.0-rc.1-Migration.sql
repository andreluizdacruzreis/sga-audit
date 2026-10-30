-- SGA 1.19.0-rc.1 — Admissão, coordenadores e licenças
-- Execute integralmente no banco de HOMOLOGAÇÃO antes do deploy.
-- Em caso de erro: ROLLBACK; corrija a causa antes de repetir.
START TRANSACTION;
DO $SGA$
BEGIN
 IF to_regclass('public."__EFMigrationsHistory"') IS NULL THEN
  RAISE EXCEPTION 'Banco sem histórico do SGA. Aplique as migrations anteriores.';
 END IF;
 IF NOT EXISTS (SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId"='20261024171607_AddHrTicketMovements') THEN
  RAISE EXCEPTION 'Pré-requisito ausente: AddHrTicketMovements (1.18.0-rc.1).';
 END IF;
END $SGA$;


DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    ALTER TABLE sga.ticket_categories ADD "AccessOnboarding" boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    ALTER TABLE sga.assets ADD "LicenseCapacity" integer;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    CREATE TABLE sga.ticket_access_plans (
        "Id" uuid NOT NULL,
        "TicketId" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "DepartmentId" uuid NOT NULL,
        "State" character varying(30) NOT NULL,
        "ApprovedBy" uuid,
        "ApprovedAt" timestamp with time zone,
        "ProvisionedAt" timestamp with time zone,
        "DecisionReason" character varying(1000) NOT NULL,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_ticket_access_plans" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_access_plan_state" CHECK ("State" IN ('PendingApproval','Approved','Rejected','Cancelled','Provisioned')),
        CONSTRAINT "FK_ticket_access_plans_departments_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES sga.departments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_access_plans_service_tickets_TicketId" FOREIGN KEY ("TicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_access_plans_users_ApprovedBy" FOREIGN KEY ("ApprovedBy") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_access_plans_users_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    CREATE TABLE sga.ticket_access_items (
        "Id" uuid NOT NULL,
        "PlanId" uuid NOT NULL,
        "AccessRequestId" uuid NOT NULL,
        "UserAccessId" uuid,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_ticket_access_items" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_ticket_access_items_access_requests_AccessRequestId" FOREIGN KEY ("AccessRequestId") REFERENCES sga.access_requests ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_access_items_ticket_access_plans_PlanId" FOREIGN KEY ("PlanId") REFERENCES sga.ticket_access_plans ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_access_items_user_accesses_UserAccessId" FOREIGN KEY ("UserAccessId") REFERENCES sga.user_accesses ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    ALTER TABLE sga.ticket_categories ADD CONSTRAINT "CK_ticket_category_access" CHECK (NOT "AccessOnboarding" OR ("DepartmentId" IS NOT NULL AND "HrAction" = 'None' AND NOT "CreatesIncident"));
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    ALTER TABLE sga.assets ADD CONSTRAINT "CK_asset_license_capacity" CHECK ("LicenseCapacity" IS NULL OR "LicenseCapacity" >= 0);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    CREATE UNIQUE INDEX "IX_ticket_access_items_AccessRequestId" ON sga.ticket_access_items ("AccessRequestId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    CREATE INDEX "IX_ticket_access_items_PlanId" ON sga.ticket_access_items ("PlanId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    CREATE INDEX "IX_ticket_access_items_UserAccessId" ON sga.ticket_access_items ("UserAccessId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    CREATE INDEX "IX_ticket_access_plans_ApprovedBy" ON sga.ticket_access_plans ("ApprovedBy");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    CREATE INDEX "IX_ticket_access_plans_DepartmentId_State" ON sga.ticket_access_plans ("DepartmentId", "State");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    CREATE INDEX "IX_ticket_access_plans_EmployeeId" ON sga.ticket_access_plans ("EmployeeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    CREATE UNIQUE INDEX "IX_ticket_access_plans_TicketId" ON sga.ticket_access_plans ("TicketId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261024182710_AddTicketAccessOnboarding', '10.0.12');
    END IF;
END $EF$;

COMMIT;
