-- SGA 1.29.0-rc.1 — Inventário de ativos e governança
-- Execute o arquivo INTEIRO no banco de HOMOLOGAÇÃO após cópia de segurança.
-- Em caso de erro execute ROLLBACK; separadamente e investigue o PRIMEIRO erro.
-- Não preencha o histórico do EF manualmente. UTF-8 sem BOM.
START TRANSACTION;
SELECT pg_advisory_xact_lock(734719056);
DO $SGA$
BEGIN
 IF to_regclass('public."__EFMigrationsHistory"') IS NULL THEN
  RAISE EXCEPTION 'Banco sem histórico: utilize o SQL acumulado desta versão.';
 END IF;
 IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId"='20261025111733_AddControlFindings') THEN
  RAISE EXCEPTION 'Pré-requisito ausente: AddControlFindings (1.28). Use a atualização acumulada.';
 END IF;
END $SGA$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025122827_AddAssetInventoryGovernance') THEN
    ALTER TABLE sga.notebooks ADD "AssetOwnerUserId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025122827_AddAssetInventoryGovernance') THEN
    ALTER TABLE sga.notebooks ADD "Criticality" character varying(30) NOT NULL DEFAULT 'Unclassified';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025122827_AddAssetInventoryGovernance') THEN
    ALTER TABLE sga.notebooks ADD "InformationClassification" character varying(30) NOT NULL DEFAULT 'Unclassified';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025122827_AddAssetInventoryGovernance') THEN
    ALTER TABLE sga.notebooks ADD "ManagingDepartmentId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025122827_AddAssetInventoryGovernance') THEN
    CREATE INDEX "IX_notebooks_AssetOwnerUserId" ON sga.notebooks ("AssetOwnerUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025122827_AddAssetInventoryGovernance') THEN
    CREATE INDEX "IX_notebooks_ManagingDepartmentId" ON sga.notebooks ("ManagingDepartmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025122827_AddAssetInventoryGovernance') THEN
    ALTER TABLE sga.notebooks ADD CONSTRAINT "CK_notebook_classification" CHECK ("InformationClassification" IN ('Unclassified','Public','Internal','Confidential','Restricted'));
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025122827_AddAssetInventoryGovernance') THEN
    ALTER TABLE sga.notebooks ADD CONSTRAINT "CK_notebook_criticality" CHECK ("Criticality" IN ('Unclassified','Low','Medium','High','Critical'));
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025122827_AddAssetInventoryGovernance') THEN
    ALTER TABLE sga.notebooks ADD CONSTRAINT "FK_notebooks_departments_ManagingDepartmentId" FOREIGN KEY ("ManagingDepartmentId") REFERENCES sga.departments ("Id") ON DELETE RESTRICT;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025122827_AddAssetInventoryGovernance') THEN
    ALTER TABLE sga.notebooks ADD CONSTRAINT "FK_notebooks_users_AssetOwnerUserId" FOREIGN KEY ("AssetOwnerUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025122827_AddAssetInventoryGovernance') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261025122827_AddAssetInventoryGovernance', '10.0.12');
    END IF;
END $EF$;

COMMIT;
