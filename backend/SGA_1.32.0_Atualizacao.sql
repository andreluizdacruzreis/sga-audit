START TRANSACTION;
CREATE TABLE sga.asset_lifecycle_events (
    "Id" uuid NOT NULL,
    "AssetId" uuid NOT NULL,
    "FromStage" character varying(30) NOT NULL,
    "ToStage" character varying(30) NOT NULL,
    "Reason" character varying(2000) NOT NULL,
    "EvidenceReference" character varying(1000) NOT NULL,
    "ActorUserId" uuid NOT NULL,
    "OccurredAt" timestamp with time zone NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "CreatedBy" text NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "UpdatedBy" text,
    CONSTRAINT "PK_asset_lifecycle_events" PRIMARY KEY ("Id"),
    CONSTRAINT "CK_asset_lifecycle_not_equal" CHECK ("FromStage" <> "ToStage"),
    CONSTRAINT "FK_asset_lifecycle_events_notebooks_AssetId" FOREIGN KEY ("AssetId") REFERENCES sga.notebooks ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_asset_lifecycle_events_users_ActorUserId" FOREIGN KEY ("ActorUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
);

CREATE TABLE sga.asset_lifecycle_states (
    "Id" uuid NOT NULL,
    "AssetId" uuid NOT NULL,
    "Stage" character varying(30) NOT NULL,
    "Revision" uuid NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "CreatedBy" text NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "UpdatedBy" text,
    CONSTRAINT "PK_asset_lifecycle_states" PRIMARY KEY ("Id"),
    CONSTRAINT "CK_asset_lifecycle_stage" CHECK ("Stage" IN ('Registered','Available','InUse','Maintenance','Retired','Disposed')),
    CONSTRAINT "FK_asset_lifecycle_states_notebooks_AssetId" FOREIGN KEY ("AssetId") REFERENCES sga.notebooks ("Id") ON DELETE RESTRICT
);

CREATE INDEX "IX_asset_lifecycle_events_ActorUserId" ON sga.asset_lifecycle_events ("ActorUserId");

CREATE INDEX "IX_asset_lifecycle_events_AssetId_CreatedAt" ON sga.asset_lifecycle_events ("AssetId", "CreatedAt");

CREATE UNIQUE INDEX "IX_asset_lifecycle_states_AssetId" ON sga.asset_lifecycle_states ("AssetId");

INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261028005904_AddAssetLifecycle', '10.0.12');

COMMIT;

