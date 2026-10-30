-- SGA 1.30.0-rc.1 — Garantia e manutenção de ativos
-- Execute o arquivo INTEIRO no banco de HOMOLOGAÇÃO após cópia de segurança.
-- Se houver erro: execute ROLLBACK; separadamente e investigue o PRIMEIRO erro.
-- Não preencha __EFMigrationsHistory manualmente. UTF-8 sem BOM.
START TRANSACTION;
SELECT pg_advisory_xact_lock(734719056);
DO $SGA$
BEGIN
 IF to_regclass('public."__EFMigrationsHistory"') IS NULL THEN
  RAISE EXCEPTION 'Banco sem histórico: utilize o SQL acumulado desta versão.';
 END IF;
 IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId"='20261025122827_AddAssetInventoryGovernance') THEN
  RAISE EXCEPTION 'Pré-requisito ausente: AddAssetInventoryGovernance (1.29). Utilize a atualização acumulada.';
 END IF;
END $SGA$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025125335_AddAssetMaintenance') THEN
    ALTER TABLE sga.notebooks ADD "PurchaseCost" numeric(18,2);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025125335_AddAssetMaintenance') THEN
    ALTER TABLE sga.notebooks ADD "PurchaseReference" character varying(300) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025125335_AddAssetMaintenance') THEN
    ALTER TABLE sga.notebooks ADD "PurchasedOn" date;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025125335_AddAssetMaintenance') THEN
    ALTER TABLE sga.notebooks ADD "Supplier" character varying(180) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025125335_AddAssetMaintenance') THEN
    ALTER TABLE sga.notebooks ADD "WarrantyUntil" date;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025125335_AddAssetMaintenance') THEN
    CREATE TABLE sga.asset_maintenances (
        "Id" uuid NOT NULL,
        "NotebookId" uuid NOT NULL,
        "TicketId" uuid NOT NULL,
        "OwnerUserId" uuid NOT NULL,
        "StartedOn" date NOT NULL,
        "ExpectedOn" date NOT NULL,
        "Defect" character varying(2000) NOT NULL,
        "State" character varying(30) NOT NULL,
        "Diagnosis" character varying(4000) NOT NULL,
        "Provider" character varying(180) NOT NULL,
        "WorkPerformed" character varying(4000) NOT NULL,
        "Evidence" character varying(2000) NOT NULL,
        "Cost" numeric(18,2) NOT NULL,
        "ServicedOn" date,
        "SubmittedBy" uuid,
        "ReviewedBy" uuid,
        "ReviewedAt" timestamp with time zone,
        "Inspection" character varying(4000) NOT NULL,
        "LastReason" character varying(1000) NOT NULL,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_asset_maintenances" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_asset_maintenance_cost" CHECK ("Cost" >= 0),
        CONSTRAINT "CK_asset_maintenance_dates" CHECK ("ExpectedOn" >= "StartedOn" AND ("ServicedOn" IS NULL OR "ServicedOn" >= "StartedOn")),
        CONSTRAINT "CK_asset_maintenance_reviewer" CHECK ("State" <> 'Completed' OR ("ReviewedBy" IS NOT NULL AND "SubmittedBy" IS NOT NULL AND "ReviewedBy" <> "OwnerUserId" AND "ReviewedBy" <> "SubmittedBy" AND "ReviewedAt" IS NOT NULL)),
        CONSTRAINT "CK_asset_maintenance_state" CHECK ("State" IN ('InProgress','AwaitingInspection','Completed','Cancelled')),
        CONSTRAINT "FK_asset_maintenances_notebooks_NotebookId" FOREIGN KEY ("NotebookId") REFERENCES sga.notebooks ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_asset_maintenances_service_tickets_TicketId" FOREIGN KEY ("TicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_asset_maintenances_users_OwnerUserId" FOREIGN KEY ("OwnerUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_asset_maintenances_users_ReviewedBy" FOREIGN KEY ("ReviewedBy") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_asset_maintenances_users_SubmittedBy" FOREIGN KEY ("SubmittedBy") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025125335_AddAssetMaintenance') THEN
    ALTER TABLE sga.notebooks ADD CONSTRAINT "CK_notebook_acquisition" CHECK (("PurchaseCost" IS NULL OR "PurchaseCost" >= 0) AND ("PurchasedOn" IS NULL OR "WarrantyUntil" IS NULL OR "WarrantyUntil" >= "PurchasedOn"));
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025125335_AddAssetMaintenance') THEN
    CREATE UNIQUE INDEX "IX_asset_maintenances_NotebookId" ON sga.asset_maintenances ("NotebookId") WHERE "State" IN ('InProgress','AwaitingInspection');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025125335_AddAssetMaintenance') THEN
    CREATE INDEX "IX_asset_maintenances_OwnerUserId" ON sga.asset_maintenances ("OwnerUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025125335_AddAssetMaintenance') THEN
    CREATE INDEX "IX_asset_maintenances_ReviewedBy" ON sga.asset_maintenances ("ReviewedBy");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025125335_AddAssetMaintenance') THEN
    CREATE INDEX "IX_asset_maintenances_State_ExpectedOn" ON sga.asset_maintenances ("State", "ExpectedOn");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025125335_AddAssetMaintenance') THEN
    CREATE INDEX "IX_asset_maintenances_SubmittedBy" ON sga.asset_maintenances ("SubmittedBy");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025125335_AddAssetMaintenance') THEN
    CREATE INDEX "IX_asset_maintenances_TicketId" ON sga.asset_maintenances ("TicketId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025125335_AddAssetMaintenance') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261025125335_AddAssetMaintenance', '10.0.12');
    END IF;
END $EF$;

COMMIT;
