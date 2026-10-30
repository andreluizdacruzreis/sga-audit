-- SGA 1.16.0-rc.1 — Avaliação de atendimento
-- Incremental sobre AddTicketSlaAlerts; a versão 1.15 não altera o banco.
-- Execute integralmente no banco de homologação antes do deploy.
-- Em caso de erro, pare, execute ROLLBACK e confira o erro antes de prosseguir.
START TRANSACTION;

DO $SGA$
BEGIN
    IF to_regclass('public."__EFMigrationsHistory"') IS NULL THEN
        RAISE EXCEPTION 'Banco sem histórico do SGA. Aplique as migrations anteriores antes desta atualização.';
    END IF;
    IF NOT EXISTS (SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023171546_AddTicketSlaAlerts') THEN
        RAISE EXCEPTION 'Pré-requisito ausente: aplique AddTicketSlaAlerts (versão 1.14.0-rc.1) antes desta atualização.';
    END IF;
END $SGA$;


DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024000550_AddTicketSatisfaction') THEN
    ALTER TABLE sga.service_tickets ADD "ResolutionCycleId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024000550_AddTicketSatisfaction') THEN
    CREATE TABLE sga.ticket_resolution_cycles (
        "Id" uuid NOT NULL,
        "TicketId" uuid NOT NULL,
        "RequesterUserId" uuid NOT NULL,
        "DepartmentId" uuid NOT NULL,
        "AssignedUserId" uuid,
        "ResolvedAt" timestamp with time zone NOT NULL,
        "DueAt" timestamp with time zone NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_ticket_resolution_cycles" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_ticket_resolution_cycles_departments_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES sga.departments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_resolution_cycles_service_tickets_TicketId" FOREIGN KEY ("TicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_resolution_cycles_users_AssignedUserId" FOREIGN KEY ("AssignedUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_resolution_cycles_users_RequesterUserId" FOREIGN KEY ("RequesterUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024000550_AddTicketSatisfaction') THEN
    CREATE TABLE sga.ticket_satisfaction_ratings (
        "Id" uuid NOT NULL,
        "CycleId" uuid NOT NULL,
        "UserId" uuid NOT NULL,
        "Score" integer NOT NULL,
        "Comment" character varying(2000) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_ticket_satisfaction_ratings" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_ticket_rating_score" CHECK ("Score" BETWEEN 1 AND 5),
        CONSTRAINT "FK_ticket_satisfaction_ratings_ticket_resolution_cycles_CycleId" FOREIGN KEY ("CycleId") REFERENCES sga.ticket_resolution_cycles ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_satisfaction_ratings_users_UserId" FOREIGN KEY ("UserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024000550_AddTicketSatisfaction') THEN
    CREATE INDEX "IX_ticket_resolution_cycles_AssignedUserId" ON sga.ticket_resolution_cycles ("AssignedUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024000550_AddTicketSatisfaction') THEN
    CREATE INDEX "IX_ticket_resolution_cycles_DepartmentId" ON sga.ticket_resolution_cycles ("DepartmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024000550_AddTicketSatisfaction') THEN
    CREATE INDEX "IX_ticket_resolution_cycles_RequesterUserId" ON sga.ticket_resolution_cycles ("RequesterUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024000550_AddTicketSatisfaction') THEN
    CREATE INDEX "IX_ticket_resolution_cycles_TicketId_ResolvedAt" ON sga.ticket_resolution_cycles ("TicketId", "ResolvedAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024000550_AddTicketSatisfaction') THEN
    CREATE UNIQUE INDEX "IX_ticket_satisfaction_ratings_CycleId" ON sga.ticket_satisfaction_ratings ("CycleId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024000550_AddTicketSatisfaction') THEN
    CREATE INDEX "IX_ticket_satisfaction_ratings_UserId" ON sga.ticket_satisfaction_ratings ("UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024000550_AddTicketSatisfaction') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261024000550_AddTicketSatisfaction', '10.0.12');
    END IF;
END $EF$;
COMMIT;

