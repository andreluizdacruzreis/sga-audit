-- SGA 1.18.0-rc.1 — Avisos de RH e controle de acessos
-- Execute integralmente em homologação antes do deploy.
-- Se falhar, pare e execute ROLLBACK; não registre somente a linha de histórico.
START TRANSACTION;
DO $SGA$
BEGIN
 IF to_regclass('public."__EFMigrationsHistory"') IS NULL THEN
  RAISE EXCEPTION 'Banco sem histórico do SGA. Aplique as migrations anteriores.';
 END IF;
 IF NOT EXISTS (SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId"='20261024151709_AddKnowledgeAndLessons') THEN
  RAISE EXCEPTION 'Pré-requisito ausente: AddKnowledgeAndLessons (1.17.0-rc.1).';
 END IF;
END $SGA$;


DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024171607_AddHrTicketMovements') THEN
    ALTER TABLE sga.user_accesses ADD "IsSuspended" boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024171607_AddHrTicketMovements') THEN
    ALTER TABLE sga.ticket_categories ADD "HrAction" character varying(20) NOT NULL DEFAULT 'None';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024171607_AddHrTicketMovements') THEN
    CREATE TABLE sga.ticket_hr_movements (
        "Id" uuid NOT NULL,
        "TicketId" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "EmployeeName" character varying(200) NOT NULL,
        "EmployeeEmail" character varying(254) NOT NULL,
        "Action" character varying(20) NOT NULL,
        "EffectiveDate" date NOT NULL,
        "LeaveEndDate" date,
        "State" character varying(20) NOT NULL,
        "AppliedAt" timestamp with time zone,
        "AppliedBy" text,
        "AffectedAccessCount" integer NOT NULL,
        "CancelledRequestCount" integer NOT NULL,
        "CancellationReason" character varying(1000),
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_ticket_hr_movements" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_hr_action" CHECK ("Action" IN ('Offboarding','Leave')),
        CONSTRAINT "CK_hr_period" CHECK ("LeaveEndDate" IS NULL OR ("Action"='Leave' AND "LeaveEndDate" >= "EffectiveDate")),
        CONSTRAINT "CK_hr_state" CHECK ("State" IN ('Pending','Applied','Cancelled')),
        CONSTRAINT "FK_ticket_hr_movements_service_tickets_TicketId" FOREIGN KEY ("TicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_hr_movements_users_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024171607_AddHrTicketMovements') THEN
    ALTER TABLE sga.ticket_categories ADD CONSTRAINT "CK_ticket_category_hr" CHECK ("HrAction" IN ('None','Offboarding','Leave') AND ("HrAction" = 'None' OR ("DepartmentId" IS NOT NULL AND NOT "CreatesIncident")));
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024171607_AddHrTicketMovements') THEN
    CREATE INDEX "IX_ticket_hr_movements_EmployeeId" ON sga.ticket_hr_movements ("EmployeeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024171607_AddHrTicketMovements') THEN
    CREATE INDEX "IX_ticket_hr_movements_State_EffectiveDate" ON sga.ticket_hr_movements ("State", "EffectiveDate");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024171607_AddHrTicketMovements') THEN
    CREATE UNIQUE INDEX "IX_ticket_hr_movements_TicketId" ON sga.ticket_hr_movements ("TicketId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024171607_AddHrTicketMovements') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261024171607_AddHrTicketMovements', '10.0.12');
    END IF;
END $EF$;
COMMIT;

