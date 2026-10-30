START TRANSACTION;

-- Incremental para banco de homologação atualizado até AddTicketSlaPolicies.
DO $SGA$
BEGIN
 IF to_regclass('public."__EFMigrationsHistory"') IS NULL THEN
  RAISE EXCEPTION 'Banco sem histórico EF: este script é incremental.';
 END IF;
 IF NOT EXISTS (SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023144002_AddTicketSlaPolicies') THEN
  RAISE EXCEPTION 'Aplique AddTicketSlaPolicies antes deste script.';
 END IF;
END $SGA$;


DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023152830_AddTicketBusinessCalendars') THEN
    ALTER TABLE sga.ticket_sla_policies ADD "AllowPause" boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023152830_AddTicketBusinessCalendars') THEN
    ALTER TABLE sga.ticket_sla_policies ADD "CalendarId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023152830_AddTicketBusinessCalendars') THEN
    ALTER TABLE sga.service_tickets ADD "CalendarId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023152830_AddTicketBusinessCalendars') THEN
    ALTER TABLE sga.service_tickets ADD "CalendarName" character varying(120) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023152830_AddTicketBusinessCalendars') THEN
    ALTER TABLE sga.service_tickets ADD "CalendarRevision" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023152830_AddTicketBusinessCalendars') THEN
    ALTER TABLE sga.service_tickets ADD "CalendarSnapshotJson" character varying(20000) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023152830_AddTicketBusinessCalendars') THEN
    ALTER TABLE sga.service_tickets ADD "SlaAllowsPause" boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023152830_AddTicketBusinessCalendars') THEN
    ALTER TABLE sga.service_tickets ADD "SlaPauseReason" character varying(40) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023152830_AddTicketBusinessCalendars') THEN
    ALTER TABLE sga.service_tickets ADD "SlaPausedAt" timestamp with time zone;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023152830_AddTicketBusinessCalendars') THEN
    ALTER TABLE sga.service_tickets ADD "SlaPausedTicks" bigint NOT NULL DEFAULT 0;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023152830_AddTicketBusinessCalendars') THEN
    CREATE TABLE sga.ticket_business_calendars (
        "Id" uuid NOT NULL,
        "Name" character varying(120) NOT NULL,
        "WeekDaysMask" integer NOT NULL,
        "StartMinute" integer NOT NULL,
        "EndMinute" integer NOT NULL,
        "HolidaysJson" character varying(16000) NOT NULL,
        "Active" boolean NOT NULL,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_ticket_business_calendars" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_ticket_calendar_window" CHECK ("WeekDaysMask" BETWEEN 1 AND 127 AND "StartMinute" BETWEEN 0 AND 1439 AND "EndMinute" > "StartMinute" AND "EndMinute" <= 1440)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023152830_AddTicketBusinessCalendars') THEN
    CREATE INDEX "IX_ticket_sla_policies_CalendarId" ON sga.ticket_sla_policies ("CalendarId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023152830_AddTicketBusinessCalendars') THEN
    CREATE INDEX "IX_service_tickets_CalendarId" ON sga.service_tickets ("CalendarId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023152830_AddTicketBusinessCalendars') THEN
    ALTER TABLE sga.service_tickets ADD CONSTRAINT "CK_ticket_pause" CHECK ("SlaPausedTicks" >= 0 AND ("SlaPausedAt" IS NULL OR ("State" = 'Pending' AND "SlaAllowsPause" AND "FirstRespondedAt" IS NOT NULL)));
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023152830_AddTicketBusinessCalendars') THEN
    ALTER TABLE sga.service_tickets ADD CONSTRAINT "FK_service_tickets_ticket_business_calendars_CalendarId" FOREIGN KEY ("CalendarId") REFERENCES sga.ticket_business_calendars ("Id") ON DELETE RESTRICT;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023152830_AddTicketBusinessCalendars') THEN
    ALTER TABLE sga.ticket_sla_policies ADD CONSTRAINT "FK_ticket_sla_policies_ticket_business_calendars_CalendarId" FOREIGN KEY ("CalendarId") REFERENCES sga.ticket_business_calendars ("Id") ON DELETE RESTRICT;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023152830_AddTicketBusinessCalendars') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261023152830_AddTicketBusinessCalendars', '10.0.12');
    END IF;
END $EF$;
COMMIT;

