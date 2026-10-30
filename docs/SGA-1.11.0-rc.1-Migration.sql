START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023104843_AddTicketIncidentCategories') THEN
    ALTER TABLE sga.service_tickets ADD "CategoryId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023104843_AddTicketIncidentCategories') THEN
    ALTER TABLE sga.service_tickets ADD "ClientRequestHash" character varying(64) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023104843_AddTicketIncidentCategories') THEN
    ALTER TABLE sga.service_tickets ADD "ClientRequestId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023104843_AddTicketIncidentCategories') THEN
    ALTER TABLE sga.security_incidents ADD "SourceCategorySnapshot" character varying(100) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023104843_AddTicketIncidentCategories') THEN
    ALTER TABLE sga.security_incidents ADD "SourceTicketId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023104843_AddTicketIncidentCategories') THEN
    CREATE TABLE sga.ticket_categories (
        "Id" uuid NOT NULL,
        "Name" character varying(100) NOT NULL,
        "NameKey" character varying(200) NOT NULL,
        "Description" character varying(500) NOT NULL,
        "DepartmentId" uuid,
        "Active" boolean NOT NULL,
        "DisplayOrder" integer NOT NULL,
        "CreatesIncident" boolean NOT NULL,
        "IncidentCategory" character varying(40) NOT NULL,
        "IncidentSeverity" character varying(20) NOT NULL,
        "IncidentOwnerUserId" uuid,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_ticket_categories" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_ticket_category_automation" CHECK (NOT "CreatesIncident" OR "IncidentOwnerUserId" IS NOT NULL),
        CONSTRAINT "CK_ticket_category_order" CHECK ("DisplayOrder" >= 0 AND "DisplayOrder" <= 9999),
        CONSTRAINT "FK_ticket_categories_departments_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES sga.departments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_categories_users_IncidentOwnerUserId" FOREIGN KEY ("IncidentOwnerUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023104843_AddTicketIncidentCategories') THEN
    CREATE INDEX "IX_service_tickets_CategoryId" ON sga.service_tickets ("CategoryId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023104843_AddTicketIncidentCategories') THEN
    CREATE UNIQUE INDEX "IX_service_tickets_RequesterUserId_ClientRequestId" ON sga.service_tickets ("RequesterUserId", "ClientRequestId") WHERE "ClientRequestId" IS NOT NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023104843_AddTicketIncidentCategories') THEN
    CREATE UNIQUE INDEX "IX_security_incidents_SourceTicketId" ON sga.security_incidents ("SourceTicketId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023104843_AddTicketIncidentCategories') THEN
    CREATE INDEX "IX_ticket_categories_DepartmentId" ON sga.ticket_categories ("DepartmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023104843_AddTicketIncidentCategories') THEN
    CREATE INDEX "IX_ticket_categories_IncidentOwnerUserId" ON sga.ticket_categories ("IncidentOwnerUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023104843_AddTicketIncidentCategories') THEN
    CREATE UNIQUE INDEX "IX_ticket_categories_NameKey" ON sga.ticket_categories ("NameKey");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023104843_AddTicketIncidentCategories') THEN
    ALTER TABLE sga.security_incidents ADD CONSTRAINT "FK_security_incidents_service_tickets_SourceTicketId" FOREIGN KEY ("SourceTicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023104843_AddTicketIncidentCategories') THEN
    ALTER TABLE sga.service_tickets ADD CONSTRAINT "FK_service_tickets_ticket_categories_CategoryId" FOREIGN KEY ("CategoryId") REFERENCES sga.ticket_categories ("Id") ON DELETE RESTRICT;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023104843_AddTicketIncidentCategories') THEN
    INSERT INTO sga.ticket_categories ("Id", "Name", "NameKey", "Description", "DepartmentId", "Active", "DisplayOrder", "CreatesIncident", "IncidentCategory", "IncidentSeverity", "IncidentOwnerUserId", "Revision", "CreatedAt", "CreatedBy")
    VALUES ('55551111-0000-4000-8000-000000000001', 'Suporte técnico', 'SUPORTE TÉCNICO', '', NULL, TRUE, 10, FALSE, 'Other', 'Medium', NULL, '55552222-0000-4000-8000-000000000001', TIMESTAMPTZ '2026-10-23T00:00:00+00:00', 'migration');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023104843_AddTicketIncidentCategories') THEN
    INSERT INTO sga.ticket_categories ("Id", "Name", "NameKey", "Description", "DepartmentId", "Active", "DisplayOrder", "CreatesIncident", "IncidentCategory", "IncidentSeverity", "IncidentOwnerUserId", "Revision", "CreatedAt", "CreatedBy")
    VALUES ('55551111-0000-4000-8000-000000000002', 'Acessos', 'ACESSOS', '', NULL, TRUE, 20, FALSE, 'Other', 'Medium', NULL, '55552222-0000-4000-8000-000000000002', TIMESTAMPTZ '2026-10-23T00:00:00+00:00', 'migration');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023104843_AddTicketIncidentCategories') THEN
    INSERT INTO sga.ticket_categories ("Id", "Name", "NameKey", "Description", "DepartmentId", "Active", "DisplayOrder", "CreatesIncident", "IncidentCategory", "IncidentSeverity", "IncidentOwnerUserId", "Revision", "CreatedAt", "CreatedBy")
    VALUES ('55551111-0000-4000-8000-000000000003', 'Equipamentos', 'EQUIPAMENTOS', '', NULL, TRUE, 30, FALSE, 'Other', 'Medium', NULL, '55552222-0000-4000-8000-000000000003', TIMESTAMPTZ '2026-10-23T00:00:00+00:00', 'migration');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023104843_AddTicketIncidentCategories') THEN
    INSERT INTO sga.ticket_categories ("Id", "Name", "NameKey", "Description", "DepartmentId", "Active", "DisplayOrder", "CreatesIncident", "IncidentCategory", "IncidentSeverity", "IncidentOwnerUserId", "Revision", "CreatedAt", "CreatedBy")
    VALUES ('55551111-0000-4000-8000-000000000004', 'Sistemas', 'SISTEMAS', '', NULL, TRUE, 40, FALSE, 'Other', 'Medium', NULL, '55552222-0000-4000-8000-000000000004', TIMESTAMPTZ '2026-10-23T00:00:00+00:00', 'migration');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023104843_AddTicketIncidentCategories') THEN
    INSERT INTO sga.ticket_categories ("Id", "Name", "NameKey", "Description", "DepartmentId", "Active", "DisplayOrder", "CreatesIncident", "IncidentCategory", "IncidentSeverity", "IncidentOwnerUserId", "Revision", "CreatedAt", "CreatedBy")
    VALUES ('55551111-0000-4000-8000-000000000005', 'Administrativo', 'ADMINISTRATIVO', '', NULL, TRUE, 50, FALSE, 'Other', 'Medium', NULL, '55552222-0000-4000-8000-000000000005', TIMESTAMPTZ '2026-10-23T00:00:00+00:00', 'migration');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023104843_AddTicketIncidentCategories') THEN
    INSERT INTO sga.ticket_categories ("Id", "Name", "NameKey", "Description", "DepartmentId", "Active", "DisplayOrder", "CreatesIncident", "IncidentCategory", "IncidentSeverity", "IncidentOwnerUserId", "Revision", "CreatedAt", "CreatedBy")
    VALUES ('55551111-0000-4000-8000-000000000006', 'Outros', 'OUTROS', '', NULL, TRUE, 60, FALSE, 'Other', 'Medium', NULL, '55552222-0000-4000-8000-000000000006', TIMESTAMPTZ '2026-10-23T00:00:00+00:00', 'migration');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023104843_AddTicketIncidentCategories') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261023104843_AddTicketIncidentCategories', '10.0.12');
    END IF;
END $EF$;
COMMIT;

