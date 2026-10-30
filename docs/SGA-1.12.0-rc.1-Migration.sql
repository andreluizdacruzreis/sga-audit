START TRANSACTION;

-- Pré-requisito: banco atualizado até AddTicketIncidentCategories. Execute no banco de HOMOLOGAÇÃO.
DO $SGA$
BEGIN
    IF to_regclass('public."__EFMigrationsHistory"') IS NULL THEN
        RAISE EXCEPTION 'Banco sem histórico EF. Este script é incremental, não inicial.';
    END IF;
    IF NOT EXISTS (SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023104843_AddTicketIncidentCategories') THEN
        RAISE EXCEPTION 'Aplique AddTicketIncidentCategories antes deste script.';
    END IF;
END $SGA$;


DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies') THEN
    ALTER TABLE sga.service_tickets ADD "FirstRespondedAt" timestamp with time zone;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies') THEN
    ALTER TABLE sga.service_tickets ADD "FirstResponseDueAt" timestamp with time zone;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies') THEN
    ALTER TABLE sga.service_tickets ADD "FirstResponseTracked" boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies') THEN
    ALTER TABLE sga.service_tickets ADD "Impact" character varying(20) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies') THEN
    ALTER TABLE sga.service_tickets ADD "SlaAppliedAt" timestamp with time zone;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies') THEN
    ALTER TABLE sga.service_tickets ADD "SlaPolicyId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies') THEN
    ALTER TABLE sga.service_tickets ADD "SlaPolicyName" character varying(120) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies') THEN
    ALTER TABLE sga.service_tickets ADD "SlaPolicyRevision" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies') THEN
    ALTER TABLE sga.service_tickets ADD "SlaResolutionMinutes" integer;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies') THEN
    ALTER TABLE sga.service_tickets ADD "SlaResponseMinutes" integer;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies') THEN
    ALTER TABLE sga.service_tickets ADD "Urgency" character varying(20) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies') THEN
    CREATE TABLE sga.ticket_sla_policies (
        "Id" uuid NOT NULL,
        "Name" character varying(120) NOT NULL,
        "ScopeKey" character varying(80) NOT NULL,
        "DepartmentId" uuid,
        "CategoryId" uuid,
        "Priority" character varying(20) NOT NULL,
        "ResponseMinutes" integer NOT NULL,
        "ResolutionMinutes" integer NOT NULL,
        "Active" boolean NOT NULL,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_ticket_sla_policies" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_sla_minutes" CHECK ("ResponseMinutes" BETWEEN 1 AND 525600 AND "ResolutionMinutes" BETWEEN "ResponseMinutes" AND 525600),
        CONSTRAINT "CK_sla_priority" CHECK ("Priority" IN ('Low','Normal','High','Critical')),
        CONSTRAINT "CK_sla_scope" CHECK (NOT ("DepartmentId" IS NOT NULL AND "CategoryId" IS NOT NULL)),
        CONSTRAINT "FK_ticket_sla_policies_departments_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES sga.departments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_sla_policies_ticket_categories_CategoryId" FOREIGN KEY ("CategoryId") REFERENCES sga.ticket_categories ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies') THEN
    INSERT INTO sga.ticket_sla_policies ("Id", "Name", "ScopeKey", "Priority", "ResponseMinutes", "ResolutionMinutes", "Active", "Revision", "CreatedAt", "CreatedBy")
    VALUES ('66661111-0000-4000-8000-000000000001', 'SGA geral · Baixa', 'global', 'Low', 1440, 7200, TRUE, '66662222-0000-4000-8000-000000000001', TIMESTAMPTZ '2026-10-23T00:00:00+00:00', 'migration');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies') THEN
    INSERT INTO sga.ticket_sla_policies ("Id", "Name", "ScopeKey", "Priority", "ResponseMinutes", "ResolutionMinutes", "Active", "Revision", "CreatedAt", "CreatedBy")
    VALUES ('66661111-0000-4000-8000-000000000002', 'SGA geral · Normal', 'global', 'Normal', 480, 4320, TRUE, '66662222-0000-4000-8000-000000000002', TIMESTAMPTZ '2026-10-23T00:00:00+00:00', 'migration');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies') THEN
    INSERT INTO sga.ticket_sla_policies ("Id", "Name", "ScopeKey", "Priority", "ResponseMinutes", "ResolutionMinutes", "Active", "Revision", "CreatedAt", "CreatedBy")
    VALUES ('66661111-0000-4000-8000-000000000003', 'SGA geral · Alta', 'global', 'High', 120, 1440, TRUE, '66662222-0000-4000-8000-000000000003', TIMESTAMPTZ '2026-10-23T00:00:00+00:00', 'migration');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies') THEN
    INSERT INTO sga.ticket_sla_policies ("Id", "Name", "ScopeKey", "Priority", "ResponseMinutes", "ResolutionMinutes", "Active", "Revision", "CreatedAt", "CreatedBy")
    VALUES ('66661111-0000-4000-8000-000000000004', 'SGA geral · Crítica', 'global', 'Critical', 30, 240, TRUE, '66662222-0000-4000-8000-000000000004', TIMESTAMPTZ '2026-10-23T00:00:00+00:00', 'migration');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies') THEN
    CREATE INDEX "IX_service_tickets_SlaPolicyId" ON sga.service_tickets ("SlaPolicyId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies') THEN
    CREATE INDEX "IX_ticket_sla_policies_CategoryId" ON sga.ticket_sla_policies ("CategoryId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies') THEN
    CREATE INDEX "IX_ticket_sla_policies_DepartmentId" ON sga.ticket_sla_policies ("DepartmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies') THEN
    CREATE UNIQUE INDEX "IX_ticket_sla_policies_ScopeKey_Priority" ON sga.ticket_sla_policies ("ScopeKey", "Priority");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies') THEN
    ALTER TABLE sga.service_tickets ADD CONSTRAINT "FK_service_tickets_ticket_sla_policies_SlaPolicyId" FOREIGN KEY ("SlaPolicyId") REFERENCES sga.ticket_sla_policies ("Id") ON DELETE RESTRICT;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261023144002_AddTicketSlaPolicies', '10.0.12');
    END IF;
END $EF$;
COMMIT;

