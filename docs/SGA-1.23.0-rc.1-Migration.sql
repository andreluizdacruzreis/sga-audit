-- SGA 1.23.0-rc.1 — Patrimônio na admissão
-- Execute integralmente no banco do SLOT HOMOLOG antes de publicar a API 1.23.
-- Reaplicar não recria objetos nem apaga dados. Não insira o histórico manualmente.
START TRANSACTION;
DO $SGA$
BEGIN
 IF to_regclass('public."__EFMigrationsHistory"') IS NULL THEN
  RAISE EXCEPTION 'Banco sem histórico SGA. Aplique as migrations anteriores.';
 END IF;
 IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId"='20261024202004_AddProblemManagement') THEN
  RAISE EXCEPTION 'Pré-requisito ausente: AddProblemManagement (1.21). Aplique as versões anteriores.';
 END IF;
END $SGA$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024215750_AddTicketEquipmentCustody') THEN
    ALTER TABLE sga.notebooks ADD "EquipmentType" character varying(30) NOT NULL DEFAULT 'Notebook';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024215750_AddTicketEquipmentCustody') THEN
    ALTER TABLE sga.notebooks ADD "Location" character varying(180) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024215750_AddTicketEquipmentCustody') THEN
    ALTER TABLE sga.notebook_custodies ADD "EquipmentLocation" character varying(180) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024215750_AddTicketEquipmentCustody') THEN
    ALTER TABLE sga.notebook_custodies ADD "EquipmentType" character varying(30) NOT NULL DEFAULT 'Notebook';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024215750_AddTicketEquipmentCustody') THEN
    ALTER TABLE sga.notebook_custodies ADD "SourceTicketId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024215750_AddTicketEquipmentCustody') THEN
    CREATE TABLE sga.ticket_equipment_allocations (
        "Id" uuid NOT NULL,
        "TicketId" uuid NOT NULL,
        "NotebookId" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "EmployeeName" character varying(200) NOT NULL,
        "EmployeeEmail" character varying(254) NOT NULL,
        "AssetTag" character varying(80) NOT NULL,
        "SerialNumber" character varying(120) NOT NULL,
        "EquipmentType" character varying(30) NOT NULL,
        "Model" character varying(300) NOT NULL,
        "State" character varying(30) NOT NULL,
        "Revision" uuid NOT NULL,
        "CustodyId" uuid,
        "DeliveredAt" timestamp with time zone,
        "DecisionReason" character varying(1000),
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_ticket_equipment_allocations" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_ticket_equipment_delivery" CHECK (("State" = 'Delivered' AND "CustodyId" IS NOT NULL AND "DeliveredAt" IS NOT NULL) OR ("State" <> 'Delivered' AND "CustodyId" IS NULL AND "DeliveredAt" IS NULL)),
        CONSTRAINT "CK_ticket_equipment_state" CHECK ("State" IN ('Reserved','Delivered','Cancelled')),
        CONSTRAINT "FK_ticket_equipment_allocations_notebook_custodies_CustodyId" FOREIGN KEY ("CustodyId") REFERENCES sga.notebook_custodies ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_equipment_allocations_notebooks_NotebookId" FOREIGN KEY ("NotebookId") REFERENCES sga.notebooks ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_equipment_allocations_service_tickets_TicketId" FOREIGN KEY ("TicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_equipment_allocations_users_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024215750_AddTicketEquipmentCustody') THEN
    CREATE INDEX "IX_notebook_custodies_SourceTicketId" ON sga.notebook_custodies ("SourceTicketId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024215750_AddTicketEquipmentCustody') THEN
    CREATE UNIQUE INDEX "IX_ticket_equipment_allocations_CustodyId" ON sga.ticket_equipment_allocations ("CustodyId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024215750_AddTicketEquipmentCustody') THEN
    CREATE INDEX "IX_ticket_equipment_allocations_EmployeeId_CreatedAt" ON sga.ticket_equipment_allocations ("EmployeeId", "CreatedAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024215750_AddTicketEquipmentCustody') THEN
    CREATE UNIQUE INDEX "IX_ticket_equipment_allocations_NotebookId" ON sga.ticket_equipment_allocations ("NotebookId") WHERE "State" = 'Reserved';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024215750_AddTicketEquipmentCustody') THEN
    CREATE INDEX "IX_ticket_equipment_allocations_TicketId_State" ON sga.ticket_equipment_allocations ("TicketId", "State");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024215750_AddTicketEquipmentCustody') THEN
    ALTER TABLE sga.notebook_custodies ADD CONSTRAINT "FK_notebook_custodies_service_tickets_SourceTicketId" FOREIGN KEY ("SourceTicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024215750_AddTicketEquipmentCustody') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261024215750_AddTicketEquipmentCustody', '10.0.12');
    END IF;
END $EF$;

COMMIT;
