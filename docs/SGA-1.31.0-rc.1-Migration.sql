-- SGA 1.31.0-rc.1 — Inventário físico e conciliação
-- Execute o arquivo INTEIRO em HOMOLOGAÇÃO após cópia de segurança.
-- Em caso de erro execute ROLLBACK; separadamente e investigue o PRIMEIRO erro.
-- Não preencha o histórico do EF manualmente. UTF-8 sem BOM.
START TRANSACTION;
SELECT pg_advisory_xact_lock(734719056);
DO $SGA$
BEGIN
 IF to_regclass('public."__EFMigrationsHistory"') IS NULL THEN
  RAISE EXCEPTION 'Banco sem histórico: utilize o SQL acumulado desta versão.';
 END IF;
 IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId"='20261025125335_AddAssetMaintenance') THEN
  RAISE EXCEPTION 'Pré-requisito ausente: AddAssetMaintenance (1.30). Utilize a atualização acumulada.';
 END IF;
END $SGA$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025150914_AddPhysicalAssetInventory') THEN
    CREATE TABLE sga.asset_inventory_campaigns (
        "Id" uuid NOT NULL,
        "Name" character varying(160) NOT NULL,
        "OwnerUserId" uuid NOT NULL,
        "ReviewerUserId" uuid NOT NULL,
        "DepartmentId" uuid,
        "Location" character varying(180) NOT NULL,
        "DueOn" date NOT NULL,
        "State" character varying(30) NOT NULL,
        "Conclusion" character varying(2000) NOT NULL,
        "ClosedAt" timestamp with time zone,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_asset_inventory_campaigns" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_inventory_campaign_people" CHECK ("OwnerUserId" <> "ReviewerUserId"),
        CONSTRAINT "CK_inventory_campaign_state" CHECK ("State" IN ('Open','Completed','Cancelled')),
        CONSTRAINT "FK_asset_inventory_campaigns_departments_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES sga.departments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_asset_inventory_campaigns_users_OwnerUserId" FOREIGN KEY ("OwnerUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_asset_inventory_campaigns_users_ReviewerUserId" FOREIGN KEY ("ReviewerUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025150914_AddPhysicalAssetInventory') THEN
    CREATE TABLE sga.asset_inventory_items (
        "Id" uuid NOT NULL,
        "CampaignId" uuid NOT NULL,
        "NotebookId" uuid,
        "ReferenceRevision" uuid,
        "ReferenceAssetTag" character varying(80) NOT NULL,
        "ReferenceSerial" character varying(120) NOT NULL,
        "ReferenceType" character varying(40) NOT NULL,
        "ReferenceLocation" character varying(180) NOT NULL,
        "ReferenceHolderId" uuid,
        "ReferenceHolderName" character varying(200) NOT NULL,
        "ReferenceStatus" character varying(40) NOT NULL,
        "ReferenceCustodyId" uuid,
        "State" character varying(40) NOT NULL,
        "Finding" character varying(40) NOT NULL,
        "Found" boolean,
        "ObservedLocation" character varying(180) NOT NULL,
        "ObservedHolderId" uuid,
        "ObservedHolderName" character varying(200) NOT NULL,
        "Condition" character varying(40) NOT NULL,
        "Observation" character varying(2000) NOT NULL,
        "CheckedOn" date,
        "CapturedBy" uuid,
        "CapturedAt" timestamp with time zone,
        "CaptureAssetRevision" uuid,
        "Plan" character varying(2000) NOT NULL,
        "Action" character varying(40) NOT NULL,
        "ExecutionEvidence" character varying(2000) NOT NULL,
        "ExecutedBy" uuid,
        "RegisteredAssetId" uuid,
        "ReviewedBy" uuid,
        "ReviewedAt" timestamp with time zone,
        "ReviewedAssetRevision" uuid,
        "Decision" character varying(2000) NOT NULL,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_asset_inventory_items" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_inventory_item_independent" CHECK ("State" <> 'Completed' OR ("ReviewedBy" IS NOT NULL AND "CapturedBy" IS NOT NULL AND "ReviewedBy" <> "CapturedBy" AND ("ExecutedBy" IS NULL OR "ReviewedBy" <> "ExecutedBy"))),
        CONSTRAINT "CK_inventory_item_state" CHECK ("State" IN ('AwaitingCapture','PendingReview','TreatmentApproved','PendingValidation','Completed')),
        CONSTRAINT "FK_asset_inventory_items_asset_inventory_campaigns_CampaignId" FOREIGN KEY ("CampaignId") REFERENCES sga.asset_inventory_campaigns ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_asset_inventory_items_notebook_custodies_ReferenceCustodyId" FOREIGN KEY ("ReferenceCustodyId") REFERENCES sga.notebook_custodies ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_asset_inventory_items_notebooks_NotebookId" FOREIGN KEY ("NotebookId") REFERENCES sga.notebooks ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_asset_inventory_items_notebooks_RegisteredAssetId" FOREIGN KEY ("RegisteredAssetId") REFERENCES sga.notebooks ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_asset_inventory_items_users_CapturedBy" FOREIGN KEY ("CapturedBy") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_asset_inventory_items_users_ExecutedBy" FOREIGN KEY ("ExecutedBy") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_asset_inventory_items_users_ObservedHolderId" FOREIGN KEY ("ObservedHolderId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_asset_inventory_items_users_ReferenceHolderId" FOREIGN KEY ("ReferenceHolderId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_asset_inventory_items_users_ReviewedBy" FOREIGN KEY ("ReviewedBy") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025150914_AddPhysicalAssetInventory') THEN
    CREATE TABLE sga.asset_inventory_photos (
        "Id" uuid NOT NULL,
        "ItemId" uuid NOT NULL,
        "MediaType" character varying(40) NOT NULL,
        "Content" bytea NOT NULL,
        "Sha256" character varying(64) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_asset_inventory_photos" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_asset_inventory_photos_asset_inventory_items_ItemId" FOREIGN KEY ("ItemId") REFERENCES sga.asset_inventory_items ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025150914_AddPhysicalAssetInventory') THEN
    CREATE INDEX "IX_asset_inventory_campaigns_DepartmentId" ON sga.asset_inventory_campaigns ("DepartmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025150914_AddPhysicalAssetInventory') THEN
    CREATE INDEX "IX_asset_inventory_campaigns_OwnerUserId" ON sga.asset_inventory_campaigns ("OwnerUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025150914_AddPhysicalAssetInventory') THEN
    CREATE INDEX "IX_asset_inventory_campaigns_ReviewerUserId" ON sga.asset_inventory_campaigns ("ReviewerUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025150914_AddPhysicalAssetInventory') THEN
    CREATE INDEX "IX_asset_inventory_campaigns_State_DueOn" ON sga.asset_inventory_campaigns ("State", "DueOn");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025150914_AddPhysicalAssetInventory') THEN
    CREATE UNIQUE INDEX "IX_asset_inventory_items_CampaignId_NotebookId" ON sga.asset_inventory_items ("CampaignId", "NotebookId") WHERE "NotebookId" IS NOT NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025150914_AddPhysicalAssetInventory') THEN
    CREATE UNIQUE INDEX "IX_asset_inventory_items_CampaignId_ReferenceAssetTag" ON sga.asset_inventory_items ("CampaignId", "ReferenceAssetTag") WHERE "ReferenceAssetTag" <> '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025150914_AddPhysicalAssetInventory') THEN
    CREATE UNIQUE INDEX "IX_asset_inventory_items_CampaignId_ReferenceSerial" ON sga.asset_inventory_items ("CampaignId", "ReferenceSerial") WHERE "ReferenceSerial" <> '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025150914_AddPhysicalAssetInventory') THEN
    CREATE INDEX "IX_asset_inventory_items_CampaignId_State" ON sga.asset_inventory_items ("CampaignId", "State");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025150914_AddPhysicalAssetInventory') THEN
    CREATE INDEX "IX_asset_inventory_items_CapturedBy" ON sga.asset_inventory_items ("CapturedBy");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025150914_AddPhysicalAssetInventory') THEN
    CREATE INDEX "IX_asset_inventory_items_ExecutedBy" ON sga.asset_inventory_items ("ExecutedBy");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025150914_AddPhysicalAssetInventory') THEN
    CREATE INDEX "IX_asset_inventory_items_NotebookId" ON sga.asset_inventory_items ("NotebookId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025150914_AddPhysicalAssetInventory') THEN
    CREATE INDEX "IX_asset_inventory_items_ObservedHolderId" ON sga.asset_inventory_items ("ObservedHolderId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025150914_AddPhysicalAssetInventory') THEN
    CREATE INDEX "IX_asset_inventory_items_ReferenceCustodyId" ON sga.asset_inventory_items ("ReferenceCustodyId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025150914_AddPhysicalAssetInventory') THEN
    CREATE INDEX "IX_asset_inventory_items_ReferenceHolderId" ON sga.asset_inventory_items ("ReferenceHolderId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025150914_AddPhysicalAssetInventory') THEN
    CREATE INDEX "IX_asset_inventory_items_RegisteredAssetId" ON sga.asset_inventory_items ("RegisteredAssetId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025150914_AddPhysicalAssetInventory') THEN
    CREATE INDEX "IX_asset_inventory_items_ReviewedBy" ON sga.asset_inventory_items ("ReviewedBy");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025150914_AddPhysicalAssetInventory') THEN
    CREATE INDEX "IX_asset_inventory_photos_ItemId" ON sga.asset_inventory_photos ("ItemId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025150914_AddPhysicalAssetInventory') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261025150914_AddPhysicalAssetInventory', '10.0.12');
    END IF;
END $EF$;

COMMIT;
