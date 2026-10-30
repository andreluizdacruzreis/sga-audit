CREATE TABLE IF NOT EXISTS public."__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'sga') THEN
            CREATE SCHEMA sga;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
    CREATE TABLE sga.access_approvals (
        "Id" uuid NOT NULL,
        "AccessRequestId" uuid NOT NULL,
        "ApproverUserId" uuid NOT NULL,
        "Stage" character varying(80) NOT NULL,
        "Decision" integer NOT NULL,
        "Comment" character varying(1000),
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_access_approvals" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
    CREATE TABLE sga.access_profiles (
        "Id" uuid NOT NULL,
        "AssetId" uuid NOT NULL,
        "Name" character varying(160) NOT NULL,
        "Kind" integer NOT NULL,
        "Criticality" integer NOT NULL,
        "ReviewPeriodDays" integer NOT NULL,
        "IsActive" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_access_profiles" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
    CREATE TABLE sga.access_requests (
        "Id" uuid NOT NULL,
        "RequesterUserId" uuid NOT NULL,
        "TargetUserId" uuid NOT NULL,
        "AssetId" uuid NOT NULL,
        "ProfileId" uuid NOT NULL,
        "Scope" character varying(300) NOT NULL,
        "Environment" character varying(30) NOT NULL,
        "Justification" character varying(1000) NOT NULL,
        "StartDate" date NOT NULL,
        "EndDate" date,
        "Status" integer NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_access_requests" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
    CREATE TABLE sga.access_reviews (
        "Id" uuid NOT NULL,
        "UserAccessId" uuid NOT NULL,
        "DueDate" date NOT NULL,
        "CompletedAt" date,
        "Decision" character varying(30),
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_access_reviews" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
    CREATE TABLE sga.assets (
        "Id" uuid NOT NULL,
        "Name" character varying(180) NOT NULL,
        "Description" text,
        "Kind" integer NOT NULL,
        "Origin" integer NOT NULL,
        "Criticality" integer NOT NULL,
        "Environment" character varying(30) NOT NULL,
        "OwnerUserId" uuid,
        "IsActive" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_assets" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
    CREATE TABLE sga.audit_events (
        "Id" uuid NOT NULL,
        "Actor" character varying(254) NOT NULL,
        "Action" character varying(100) NOT NULL,
        "EntityType" character varying(100) NOT NULL,
        "EntityId" character varying(100) NOT NULL,
        "BeforeJson" jsonb,
        "AfterJson" jsonb,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_audit_events" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
    CREATE TABLE sga.departments (
        "Id" uuid NOT NULL,
        "Name" character varying(160) NOT NULL,
        "Acronym" character varying(20) NOT NULL,
        "Directorate" text,
        "CostCenter" text,
        "Location" text,
        "ManagerUserId" uuid,
        "IsActive" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_departments" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
    CREATE TABLE sga.job_titles (
        "Id" uuid NOT NULL,
        "DepartmentId" uuid NOT NULL,
        "Name" character varying(160) NOT NULL,
        "Level" text NOT NULL,
        "Type" text NOT NULL,
        "CanApproveAccess" boolean NOT NULL,
        "IsAuditCritical" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_job_titles" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
    CREATE TABLE sga.permissions (
        "Id" uuid NOT NULL,
        "AssetId" uuid NOT NULL,
        "Code" character varying(50) NOT NULL,
        "Name" character varying(180) NOT NULL,
        "Category" character varying(80) NOT NULL,
        "Risk" integer NOT NULL,
        "IsActive" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_permissions" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
    CREATE TABLE sga.profile_permissions (
        "ProfileId" uuid NOT NULL,
        "PermissionId" uuid NOT NULL,
        CONSTRAINT "PK_profile_permissions" PRIMARY KEY ("ProfileId", "PermissionId")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
    CREATE TABLE sga.user_accesses (
        "Id" uuid NOT NULL,
        "UserId" uuid NOT NULL,
        "AssetId" uuid NOT NULL,
        "ProfileId" uuid NOT NULL,
        "Scope" character varying(300) NOT NULL,
        "Environment" character varying(30) NOT NULL,
        "StartDate" date NOT NULL,
        "EndDate" date,
        "IsActive" boolean NOT NULL,
        "LastReviewedAt" date,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_user_accesses" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
    CREATE TABLE sga.user_permission_exceptions (
        "Id" uuid NOT NULL,
        "UserAccessId" uuid NOT NULL,
        "PermissionId" uuid NOT NULL,
        "Effect" integer NOT NULL,
        "Justification" character varying(1000) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_user_permission_exceptions" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
    CREATE TABLE sga.users (
        "Id" uuid NOT NULL,
        "FullName" character varying(200) NOT NULL,
        "CorporateEmail" character varying(254) NOT NULL,
        "EmployeeNumber" character varying(50) NOT NULL,
        "EntraObjectId" character varying(80),
        "DepartmentId" uuid NOT NULL,
        "JobTitleId" uuid NOT NULL,
        "ManagerUserId" uuid,
        "EmploymentType" integer NOT NULL,
        "Status" integer NOT NULL,
        "StartDate" date,
        "ExpectedEndDate" date,
        "Source" character varying(30) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_users" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_access_profiles_AssetId_Name" ON sga.access_profiles ("AssetId", "Name");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
    CREATE INDEX "IX_audit_events_CreatedAt" ON sga.audit_events ("CreatedAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_departments_Acronym" ON sga.departments ("Acronym");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_job_titles_DepartmentId_Name" ON sga.job_titles ("DepartmentId", "Name");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_permissions_AssetId_Code" ON sga.permissions ("AssetId", "Code");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
    CREATE INDEX "IX_user_accesses_UserId_AssetId_ProfileId_Scope_Environment" ON sga.user_accesses ("UserId", "AssetId", "ProfileId", "Scope", "Environment");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_user_permission_exceptions_UserAccessId_PermissionId" ON sga.user_permission_exceptions ("UserAccessId", "PermissionId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_users_CorporateEmail" ON sga.users ("CorporateEmail");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_users_EmployeeNumber" ON sga.users ("EmployeeNumber");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261010182821_InitialCreate') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261010182821_InitialCreate', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012114405_AddLocalIdentity') THEN
    CREATE TABLE sga.auth_roles (
        "Id" uuid NOT NULL,
        "Name" character varying(256),
        "NormalizedName" character varying(256),
        "ConcurrencyStamp" text,
        CONSTRAINT "PK_auth_roles" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012114405_AddLocalIdentity') THEN
    CREATE TABLE sga.auth_users (
        "Id" uuid NOT NULL,
        "UserAccountId" uuid NOT NULL,
        "UserName" character varying(256),
        "NormalizedUserName" character varying(256),
        "Email" character varying(256),
        "NormalizedEmail" character varying(256),
        "EmailConfirmed" boolean NOT NULL,
        "PasswordHash" text,
        "SecurityStamp" text,
        "ConcurrencyStamp" text,
        "PhoneNumber" text,
        "PhoneNumberConfirmed" boolean NOT NULL,
        "TwoFactorEnabled" boolean NOT NULL,
        "LockoutEnd" timestamp with time zone,
        "LockoutEnabled" boolean NOT NULL,
        "AccessFailedCount" integer NOT NULL,
        CONSTRAINT "PK_auth_users" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_auth_users_users_UserAccountId" FOREIGN KEY ("UserAccountId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012114405_AddLocalIdentity') THEN
    CREATE TABLE sga.auth_role_claims (
        "Id" integer GENERATED BY DEFAULT AS IDENTITY,
        "RoleId" uuid NOT NULL,
        "ClaimType" text,
        "ClaimValue" text,
        CONSTRAINT "PK_auth_role_claims" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_auth_role_claims_auth_roles_RoleId" FOREIGN KEY ("RoleId") REFERENCES sga.auth_roles ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012114405_AddLocalIdentity') THEN
    CREATE TABLE sga.auth_user_claims (
        "Id" integer GENERATED BY DEFAULT AS IDENTITY,
        "UserId" uuid NOT NULL,
        "ClaimType" text,
        "ClaimValue" text,
        CONSTRAINT "PK_auth_user_claims" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_auth_user_claims_auth_users_UserId" FOREIGN KEY ("UserId") REFERENCES sga.auth_users ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012114405_AddLocalIdentity') THEN
    CREATE TABLE sga.auth_user_logins (
        "LoginProvider" text NOT NULL,
        "ProviderKey" text NOT NULL,
        "ProviderDisplayName" text,
        "UserId" uuid NOT NULL,
        CONSTRAINT "PK_auth_user_logins" PRIMARY KEY ("LoginProvider", "ProviderKey"),
        CONSTRAINT "FK_auth_user_logins_auth_users_UserId" FOREIGN KEY ("UserId") REFERENCES sga.auth_users ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012114405_AddLocalIdentity') THEN
    CREATE TABLE sga.auth_user_roles (
        "UserId" uuid NOT NULL,
        "RoleId" uuid NOT NULL,
        CONSTRAINT "PK_auth_user_roles" PRIMARY KEY ("UserId", "RoleId"),
        CONSTRAINT "FK_auth_user_roles_auth_roles_RoleId" FOREIGN KEY ("RoleId") REFERENCES sga.auth_roles ("Id") ON DELETE CASCADE,
        CONSTRAINT "FK_auth_user_roles_auth_users_UserId" FOREIGN KEY ("UserId") REFERENCES sga.auth_users ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012114405_AddLocalIdentity') THEN
    CREATE TABLE sga.auth_user_tokens (
        "UserId" uuid NOT NULL,
        "LoginProvider" text NOT NULL,
        "Name" text NOT NULL,
        "Value" text,
        CONSTRAINT "PK_auth_user_tokens" PRIMARY KEY ("UserId", "LoginProvider", "Name"),
        CONSTRAINT "FK_auth_user_tokens_auth_users_UserId" FOREIGN KEY ("UserId") REFERENCES sga.auth_users ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012114405_AddLocalIdentity') THEN
    CREATE INDEX "IX_auth_role_claims_RoleId" ON sga.auth_role_claims ("RoleId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012114405_AddLocalIdentity') THEN
    CREATE UNIQUE INDEX "RoleNameIndex" ON sga.auth_roles ("NormalizedName");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012114405_AddLocalIdentity') THEN
    CREATE INDEX "IX_auth_user_claims_UserId" ON sga.auth_user_claims ("UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012114405_AddLocalIdentity') THEN
    CREATE INDEX "IX_auth_user_logins_UserId" ON sga.auth_user_logins ("UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012114405_AddLocalIdentity') THEN
    CREATE INDEX "IX_auth_user_roles_RoleId" ON sga.auth_user_roles ("RoleId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012114405_AddLocalIdentity') THEN
    CREATE INDEX "EmailIndex" ON sga.auth_users ("NormalizedEmail");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012114405_AddLocalIdentity') THEN
    CREATE UNIQUE INDEX "IX_auth_users_UserAccountId" ON sga.auth_users ("UserAccountId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012114405_AddLocalIdentity') THEN
    CREATE UNIQUE INDEX "UserNameIndex" ON sga.auth_users ("NormalizedUserName");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012114405_AddLocalIdentity') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261012114405_AddLocalIdentity', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012170725_AddRefreshTokens') THEN
    CREATE TABLE sga.auth_refresh_tokens (
        "Id" uuid NOT NULL,
        "UserId" uuid NOT NULL,
        "TokenHash" character varying(128) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "ExpiresAt" timestamp with time zone NOT NULL,
        "RevokedAt" timestamp with time zone,
        CONSTRAINT "PK_auth_refresh_tokens" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_auth_refresh_tokens_auth_users_UserId" FOREIGN KEY ("UserId") REFERENCES sga.auth_users ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012170725_AddRefreshTokens') THEN
    CREATE UNIQUE INDEX "IX_auth_refresh_tokens_TokenHash" ON sga.auth_refresh_tokens ("TokenHash");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012170725_AddRefreshTokens') THEN
    CREATE INDEX "IX_auth_refresh_tokens_UserId" ON sga.auth_refresh_tokens ("UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012170725_AddRefreshTokens') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261012170725_AddRefreshTokens', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012203133_AddAuditMetadata') THEN
    ALTER TABLE sga.audit_events ADD "CorrelationId" character varying(100);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012203133_AddAuditMetadata') THEN
    ALTER TABLE sga.audit_events ADD "Description" character varying(1000);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012203133_AddAuditMetadata') THEN
    ALTER TABLE sga.audit_events ADD "IpAddress" character varying(64);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012203133_AddAuditMetadata') THEN
    ALTER TABLE sga.audit_events ADD "Result" character varying(20) NOT NULL DEFAULT 'SUCCESS';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012203133_AddAuditMetadata') THEN
    ALTER TABLE sga.audit_events ADD "UserAgent" character varying(1024);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012203133_AddAuditMetadata') THEN
    CREATE INDEX "IX_audit_events_Action" ON sga.audit_events ("Action");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012203133_AddAuditMetadata') THEN
    CREATE INDEX "IX_audit_events_Actor" ON sga.audit_events ("Actor");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012203133_AddAuditMetadata') THEN
    CREATE INDEX "IX_audit_events_CorrelationId" ON sga.audit_events ("CorrelationId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012203133_AddAuditMetadata') THEN
    CREATE INDEX "IX_audit_events_EntityType" ON sga.audit_events ("EntityType");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261012203133_AddAuditMetadata') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261012203133_AddAuditMetadata', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261013180644_AddAccessReviewCampaigns') THEN
    ALTER TABLE sga.access_reviews ADD "AssetName" character varying(180) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261013180644_AddAccessReviewCampaigns') THEN
    ALTER TABLE sga.access_reviews ADD "CampaignId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261013180644_AddAccessReviewCampaigns') THEN
    ALTER TABLE sga.access_reviews ADD "DecidedAt" timestamp with time zone;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261013180644_AddAccessReviewCampaigns') THEN
    ALTER TABLE sga.access_reviews ADD "DecidedBy" character varying(254);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261013180644_AddAccessReviewCampaigns') THEN
    ALTER TABLE sga.access_reviews ADD "Environment" character varying(30) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261013180644_AddAccessReviewCampaigns') THEN
    ALTER TABLE sga.access_reviews ADD "Justification" character varying(1000);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261013180644_AddAccessReviewCampaigns') THEN
    ALTER TABLE sga.access_reviews ADD "ProfileName" character varying(160) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261013180644_AddAccessReviewCampaigns') THEN
    ALTER TABLE sga.access_reviews ADD "Revision" uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261013180644_AddAccessReviewCampaigns') THEN
    ALTER TABLE sga.access_reviews ADD "RevocationExecutedAt" timestamp with time zone;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261013180644_AddAccessReviewCampaigns') THEN
    ALTER TABLE sga.access_reviews ADD "RevocationExecutedBy" character varying(254);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261013180644_AddAccessReviewCampaigns') THEN
    ALTER TABLE sga.access_reviews ADD "Scope" character varying(300) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261013180644_AddAccessReviewCampaigns') THEN
    ALTER TABLE sga.access_reviews ADD "UserName" character varying(200) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261013180644_AddAccessReviewCampaigns') THEN
    CREATE TABLE sga.access_review_campaigns (
        "Id" uuid NOT NULL,
        "Name" character varying(160) NOT NULL,
        "ReviewerUserId" uuid NOT NULL,
        "DepartmentId" uuid,
        "AssetId" uuid,
        "DueDate" date NOT NULL,
        "CompletedAt" timestamp with time zone,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_access_review_campaigns" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_access_review_campaigns_assets_AssetId" FOREIGN KEY ("AssetId") REFERENCES sga.assets ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_access_review_campaigns_departments_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES sga.departments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_access_review_campaigns_users_ReviewerUserId" FOREIGN KEY ("ReviewerUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261013180644_AddAccessReviewCampaigns') THEN
    CREATE UNIQUE INDEX "IX_access_reviews_CampaignId_UserAccessId" ON sga.access_reviews ("CampaignId", "UserAccessId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261013180644_AddAccessReviewCampaigns') THEN
    CREATE INDEX "IX_access_review_campaigns_AssetId" ON sga.access_review_campaigns ("AssetId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261013180644_AddAccessReviewCampaigns') THEN
    CREATE INDEX "IX_access_review_campaigns_DepartmentId" ON sga.access_review_campaigns ("DepartmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261013180644_AddAccessReviewCampaigns') THEN
    CREATE INDEX "IX_access_review_campaigns_ReviewerUserId_DueDate" ON sga.access_review_campaigns ("ReviewerUserId", "DueDate");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261013180644_AddAccessReviewCampaigns') THEN
    ALTER TABLE sga.access_reviews ADD CONSTRAINT "FK_access_reviews_access_review_campaigns_CampaignId" FOREIGN KEY ("CampaignId") REFERENCES sga.access_review_campaigns ("Id") ON DELETE RESTRICT;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261013180644_AddAccessReviewCampaigns') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261013180644_AddAccessReviewCampaigns', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261013201943_AddMustChangePassword') THEN
    ALTER TABLE sga.auth_users ADD "MustChangePassword" boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261013201943_AddMustChangePassword') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261013201943_AddMustChangePassword', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261014165550_AddTemporaryAccessRenewals') THEN
    ALTER TABLE sga.access_requests ADD "RenewalOfUserAccessId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261014165550_AddTemporaryAccessRenewals') THEN
    ALTER TABLE sga.access_requests ADD "RenewalPreviousEndDate" date;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261014165550_AddTemporaryAccessRenewals') THEN
    CREATE INDEX "IX_access_requests_RenewalOfUserAccessId" ON sga.access_requests ("RenewalOfUserAccessId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261014165550_AddTemporaryAccessRenewals') THEN
    ALTER TABLE sga.access_requests ADD CONSTRAINT "FK_access_requests_user_accesses_RenewalOfUserAccessId" FOREIGN KEY ("RenewalOfUserAccessId") REFERENCES sga.user_accesses ("Id") ON DELETE RESTRICT;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261014165550_AddTemporaryAccessRenewals') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261014165550_AddTemporaryAccessRenewals', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261015141112_AddNotebookCustody') THEN
    CREATE TABLE sga.notebooks (
        "Id" uuid NOT NULL,
        "AssetTag" character varying(80) NOT NULL,
        "SerialNumber" character varying(120) NOT NULL,
        "Manufacturer" character varying(120) NOT NULL,
        "Model" character varying(160) NOT NULL,
        "Hostname" character varying(160) NOT NULL,
        "Notes" character varying(2000) NOT NULL,
        "Status" character varying(30) NOT NULL,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_notebooks" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261015141112_AddNotebookCustody') THEN
    CREATE TABLE sga.notebook_custodies (
        "Id" uuid NOT NULL,
        "NotebookId" uuid NOT NULL,
        "UserId" uuid NOT NULL,
        "UserName" character varying(200) NOT NULL,
        "UserEmail" character varying(254) NOT NULL,
        "DeliveredOn" date NOT NULL,
        "ExpectedReturnOn" date,
        "ReturnedOn" date,
        "DeliveryCondition" character varying(1000) NOT NULL,
        "Accessories" character varying(1000) NOT NULL,
        "DeliveryNotes" character varying(2000) NOT NULL,
        "ReturnCondition" character varying(1000),
        "ReturnedAccessories" character varying(1000),
        "ReturnNotes" character varying(2000),
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_notebook_custodies" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_notebook_custody_expected_date" CHECK ("ExpectedReturnOn" IS NULL OR "ExpectedReturnOn" >= "DeliveredOn"),
        CONSTRAINT "CK_notebook_custody_return_date" CHECK ("ReturnedOn" IS NULL OR "ReturnedOn" >= "DeliveredOn"),
        CONSTRAINT "FK_notebook_custodies_notebooks_NotebookId" FOREIGN KEY ("NotebookId") REFERENCES sga.notebooks ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_notebook_custodies_users_UserId" FOREIGN KEY ("UserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261015141112_AddNotebookCustody') THEN
    CREATE UNIQUE INDEX "IX_notebook_custodies_NotebookId" ON sga.notebook_custodies ("NotebookId") WHERE "ReturnedOn" IS NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261015141112_AddNotebookCustody') THEN
    CREATE INDEX "IX_notebook_custodies_NotebookId_DeliveredOn" ON sga.notebook_custodies ("NotebookId", "DeliveredOn");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261015141112_AddNotebookCustody') THEN
    CREATE INDEX "IX_notebook_custodies_UserId_DeliveredOn" ON sga.notebook_custodies ("UserId", "DeliveredOn");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261015141112_AddNotebookCustody') THEN
    CREATE UNIQUE INDEX "IX_notebooks_AssetTag" ON sga.notebooks ("AssetTag");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261015141112_AddNotebookCustody') THEN
    CREATE UNIQUE INDEX "IX_notebooks_SerialNumber" ON sga.notebooks ("SerialNumber");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261015141112_AddNotebookCustody') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261015141112_AddNotebookCustody', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261015174543_AddLoginModuleAccess') THEN
    CREATE TABLE sga.auth_module_access (
        "LoginId" uuid NOT NULL,
        "Access" boolean NOT NULL,
        "Notebooks" boolean NOT NULL,
        "Audit" boolean NOT NULL,
        "Revision" uuid NOT NULL,
        "UpdatedAt" timestamp with time zone NOT NULL,
        "UpdatedBy" character varying(254) NOT NULL,
        CONSTRAINT "PK_auth_module_access" PRIMARY KEY ("LoginId"),
        CONSTRAINT "FK_auth_module_access_auth_users_LoginId" FOREIGN KEY ("LoginId") REFERENCES sga.auth_users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261015174543_AddLoginModuleAccess') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261015174543_AddLoginModuleAccess', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016110245_AddNotebookDocuments') THEN
    CREATE TABLE sga.notebook_documents (
        "Id" uuid NOT NULL,
        "CustodyId" uuid NOT NULL,
        "Kind" character varying(30) NOT NULL,
        "TermId" uuid,
        "FileName" character varying(180) NOT NULL,
        "Content" bytea NOT NULL,
        "Size" integer NOT NULL,
        "Sha256" character varying(64) NOT NULL,
        "SnapshotJson" text NOT NULL,
        "Reason" character varying(1000) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_notebook_documents" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_notebook_document_kind" CHECK ("Kind" IN ('Delivery', 'Return', 'SignedDelivery', 'SignedReturn')),
        CONSTRAINT "CK_notebook_document_size" CHECK ("Size" > 0 AND "Size" <= 10485760 AND octet_length("Content") = "Size"),
        CONSTRAINT "CK_notebook_document_term" CHECK (("Kind" IN ('Delivery','Return') AND "TermId" IS NULL) OR ("Kind" IN ('SignedDelivery','SignedReturn') AND "TermId" IS NOT NULL)),
        CONSTRAINT "FK_notebook_documents_notebook_custodies_CustodyId" FOREIGN KEY ("CustodyId") REFERENCES sga.notebook_custodies ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_notebook_documents_notebook_documents_TermId" FOREIGN KEY ("TermId") REFERENCES sga.notebook_documents ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016110245_AddNotebookDocuments') THEN
    CREATE UNIQUE INDEX "IX_notebook_documents_CustodyId_Kind" ON sga.notebook_documents ("CustodyId", "Kind") WHERE "TermId" IS NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016110245_AddNotebookDocuments') THEN
    CREATE UNIQUE INDEX "IX_notebook_documents_CustodyId_Sha256" ON sga.notebook_documents ("CustodyId", "Sha256");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016110245_AddNotebookDocuments') THEN
    CREATE INDEX "IX_notebook_documents_TermId" ON sga.notebook_documents ("TermId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016110245_AddNotebookDocuments') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261016110245_AddNotebookDocuments', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016141259_AddBackupManagement') THEN
    ALTER TABLE sga.auth_module_access ADD "Backups" boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016141259_AddBackupManagement') THEN
    CREATE TABLE sga.backup_targets (
        "Id" uuid NOT NULL,
        "Code" character varying(80) NOT NULL,
        "Name" character varying(180) NOT NULL,
        "Product" character varying(120) NOT NULL,
        "Customer" character varying(160) NOT NULL,
        "Environment" character varying(30) NOT NULL,
        "Kind" character varying(30) NOT NULL,
        "Criticality" character varying(30) NOT NULL,
        "Notes" character varying(2000) NOT NULL,
        "Active" boolean NOT NULL,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_backup_targets" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016141259_AddBackupManagement') THEN
    CREATE TABLE sga.backup_routines (
        "Id" uuid NOT NULL,
        "TargetId" uuid NOT NULL,
        "Name" character varying(160) NOT NULL,
        "OwnerUserId" uuid NOT NULL,
        "Frequency" character varying(30) NOT NULL,
        "RunAtMinutes" integer NOT NULL,
        "Weekday" integer NOT NULL,
        "DayOfMonth" integer NOT NULL,
        "MonthOfYear" integer NOT NULL,
        "StartOn" date NOT NULL,
        "GraceMinutes" integer NOT NULL,
        "RetentionDays" integer NOT NULL,
        "RpoMinutes" integer NOT NULL,
        "RtoMinutes" integer NOT NULL,
        "RestoreIntervalDays" integer NOT NULL,
        "StorageLocation" character varying(500) NOT NULL,
        "Encryption" character varying(30) NOT NULL,
        "Protection" character varying(30) NOT NULL,
        "ControlsEvidence" character varying(2000) NOT NULL,
        "PolicyReference" character varying(500) NOT NULL,
        "Active" boolean NOT NULL,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_backup_routines" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_backup_routine_frequency" CHECK ("Frequency" IN ('Daily','Weekly','Monthly','Yearly')),
        CONSTRAINT "CK_backup_routine_limits" CHECK ("RunAtMinutes" BETWEEN 0 AND 1439 AND "Weekday" BETWEEN 0 AND 6 AND "DayOfMonth" BETWEEN 1 AND 31 AND "MonthOfYear" BETWEEN 1 AND 12 AND "GraceMinutes" BETWEEN 0 AND 10080 AND "RetentionDays" BETWEEN 1 AND 36500 AND "RpoMinutes" BETWEEN 1 AND 525600 AND "RtoMinutes" BETWEEN 1 AND 525600 AND "RestoreIntervalDays" BETWEEN 1 AND 3660),
        CONSTRAINT "FK_backup_routines_backup_targets_TargetId" FOREIGN KEY ("TargetId") REFERENCES sga.backup_targets ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_backup_routines_users_OwnerUserId" FOREIGN KEY ("OwnerUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016141259_AddBackupManagement') THEN
    CREATE TABLE sga.backup_runs (
        "Id" uuid NOT NULL,
        "RoutineId" uuid NOT NULL,
        "ScheduledFor" timestamp with time zone NOT NULL,
        "StartedAt" timestamp with time zone NOT NULL,
        "EndedAt" timestamp with time zone NOT NULL,
        "RecoveryPointAt" timestamp with time zone,
        "Outcome" character varying(30) NOT NULL,
        "SizeBytes" bigint,
        "Evidence" character varying(2000) NOT NULL,
        "Notes" character varying(2000) NOT NULL,
        "Voided" boolean NOT NULL,
        "VoidReason" character varying(1000) NOT NULL,
        "FollowUp" character varying(2000) NOT NULL,
        "PolicySnapshotJson" text NOT NULL,
        "RetainUntil" timestamp with time zone NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_backup_runs" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_backup_run_dates" CHECK ("EndedAt" >= "StartedAt" AND "RetainUntil" >= "EndedAt" AND ("RecoveryPointAt" IS NULL OR "RecoveryPointAt" <= "EndedAt")),
        CONSTRAINT "CK_backup_run_outcome" CHECK ("Outcome" IN ('Success','Warning','Failed') AND ("SizeBytes" IS NULL OR "SizeBytes" >= 0)),
        CONSTRAINT "CK_backup_run_success" CHECK ("Outcome" <> 'Success' OR ("RecoveryPointAt" IS NOT NULL AND "SizeBytes" IS NOT NULL AND "SizeBytes" > 0)),
        CONSTRAINT "FK_backup_runs_backup_routines_RoutineId" FOREIGN KEY ("RoutineId") REFERENCES sga.backup_routines ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016141259_AddBackupManagement') THEN
    CREATE TABLE sga.backup_restore_tests (
        "Id" uuid NOT NULL,
        "RoutineId" uuid NOT NULL,
        "RunId" uuid NOT NULL,
        "StartedAt" timestamp with time zone NOT NULL,
        "EndedAt" timestamp with time zone NOT NULL,
        "Outcome" character varying(30) NOT NULL,
        "IntegrityVerified" boolean NOT NULL,
        "RtoMinutesSnapshot" integer NOT NULL,
        "Evidence" character varying(2000) NOT NULL,
        "Notes" character varying(2000) NOT NULL,
        "Voided" boolean NOT NULL,
        "VoidReason" character varying(1000) NOT NULL,
        "FollowUp" character varying(2000) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_backup_restore_tests" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_backup_restore_dates" CHECK ("EndedAt" >= "StartedAt" AND "RtoMinutesSnapshot" > 0),
        CONSTRAINT "CK_backup_restore_outcome" CHECK ("Outcome" IN ('Success','Failed') AND ("Outcome" <> 'Success' OR "IntegrityVerified")),
        CONSTRAINT "FK_backup_restore_tests_backup_routines_RoutineId" FOREIGN KEY ("RoutineId") REFERENCES sga.backup_routines ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_backup_restore_tests_backup_runs_RunId" FOREIGN KEY ("RunId") REFERENCES sga.backup_runs ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016141259_AddBackupManagement') THEN
    CREATE INDEX "IX_backup_restore_tests_RoutineId_EndedAt" ON sga.backup_restore_tests ("RoutineId", "EndedAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016141259_AddBackupManagement') THEN
    CREATE UNIQUE INDEX "IX_backup_restore_tests_RunId_StartedAt_EndedAt" ON sga.backup_restore_tests ("RunId", "StartedAt", "EndedAt") WHERE "Voided" = false;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016141259_AddBackupManagement') THEN
    CREATE INDEX "IX_backup_routines_OwnerUserId" ON sga.backup_routines ("OwnerUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016141259_AddBackupManagement') THEN
    CREATE INDEX "IX_backup_routines_TargetId_Active" ON sga.backup_routines ("TargetId", "Active");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016141259_AddBackupManagement') THEN
    CREATE UNIQUE INDEX "IX_backup_routines_TargetId_Name" ON sga.backup_routines ("TargetId", "Name");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016141259_AddBackupManagement') THEN
    CREATE INDEX "IX_backup_runs_EndedAt" ON sga.backup_runs ("EndedAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016141259_AddBackupManagement') THEN
    CREATE UNIQUE INDEX "IX_backup_runs_RoutineId_ScheduledFor_StartedAt_EndedAt" ON sga.backup_runs ("RoutineId", "ScheduledFor", "StartedAt", "EndedAt") WHERE "Voided" = false;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016141259_AddBackupManagement') THEN
    CREATE UNIQUE INDEX "IX_backup_targets_Code" ON sga.backup_targets ("Code");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016141259_AddBackupManagement') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261016141259_AddBackupManagement', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016163938_AddBackupEvidence') THEN
    CREATE TABLE sga.backup_evidence (
        "Id" uuid NOT NULL,
        "RunId" uuid,
        "RestoreTestId" uuid,
        "OriginalFileName" character varying(160) NOT NULL,
        "FileName" character varying(100) NOT NULL,
        "MediaType" character varying(80) NOT NULL,
        "Content" bytea NOT NULL,
        "Size" integer NOT NULL,
        "Sha256" character varying(64) NOT NULL,
        "Description" character varying(1000) NOT NULL,
        "Voided" boolean NOT NULL,
        "VoidReason" character varying(1000) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_backup_evidence" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_backup_evidence_media" CHECK ("MediaType" IN ('application/pdf','image/png','image/jpeg','text/plain','text/csv')),
        CONSTRAINT "CK_backup_evidence_parent" CHECK (("RunId" IS NOT NULL AND "RestoreTestId" IS NULL) OR ("RunId" IS NULL AND "RestoreTestId" IS NOT NULL)),
        CONSTRAINT "CK_backup_evidence_size" CHECK ("Size" > 0 AND "Size" <= 10485760 AND octet_length("Content") = "Size"),
        CONSTRAINT "FK_backup_evidence_backup_restore_tests_RestoreTestId" FOREIGN KEY ("RestoreTestId") REFERENCES sga.backup_restore_tests ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_backup_evidence_backup_runs_RunId" FOREIGN KEY ("RunId") REFERENCES sga.backup_runs ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016163938_AddBackupEvidence') THEN
    CREATE UNIQUE INDEX "IX_backup_evidence_RestoreTestId_Sha256" ON sga.backup_evidence ("RestoreTestId", "Sha256") WHERE "RestoreTestId" IS NOT NULL AND "Voided" = false;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016163938_AddBackupEvidence') THEN
    CREATE UNIQUE INDEX "IX_backup_evidence_RunId_Sha256" ON sga.backup_evidence ("RunId", "Sha256") WHERE "RunId" IS NOT NULL AND "Voided" = false;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016163938_AddBackupEvidence') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261016163938_AddBackupEvidence', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016171206_AddGovernanceDocuments') THEN
    ALTER TABLE sga.auth_module_access ADD "Documents" boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016171206_AddGovernanceDocuments') THEN
    CREATE TABLE sga.governance_documents (
        "Id" uuid NOT NULL,
        "Code" character varying(80) NOT NULL,
        "Kind" character varying(30) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_governance_documents" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_governance_documents_kind" CHECK ("Kind" IN ('Policy','POP','Standard','Plan','Manual','WorkInstruction'))
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016171206_AddGovernanceDocuments') THEN
    CREATE TABLE sga.governance_document_versions (
        "Id" uuid NOT NULL,
        "DocumentId" uuid NOT NULL,
        "Number" integer NOT NULL,
        "Title" character varying(200) NOT NULL,
        "Category" character varying(120) NOT NULL,
        "Summary" character varying(3000) NOT NULL,
        "Classification" character varying(30) NOT NULL,
        "OwnerUserId" uuid NOT NULL,
        "ApproverUserId" uuid NOT NULL,
        "PolicyDocumentId" uuid,
        "OfficialUrl" character varying(1500) NOT NULL,
        "EffectiveOn" date NOT NULL,
        "ReviewOn" date NOT NULL,
        "ChangeNotes" character varying(2000) NOT NULL,
        "State" character varying(20) NOT NULL,
        "Revision" uuid NOT NULL,
        "SubmittedByUserId" uuid,
        "SubmittedAt" timestamp with time zone,
        "PublishedAt" timestamp with time zone,
        "PublishedBy" character varying(254) NOT NULL,
        "LastDecisionReason" character varying(1000) NOT NULL,
        "ObsoleteAt" timestamp with time zone,
        "ObsoleteReason" character varying(1000) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_governance_document_versions" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_gov_versions_approval" CHECK ("OwnerUserId" <> "ApproverUserId"),
        CONSTRAINT "CK_gov_versions_classification" CHECK ("Classification" IN ('Public','Internal','Confidential','Restricted')),
        CONSTRAINT "CK_gov_versions_dates" CHECK ("ReviewOn" >= "EffectiveOn" AND "Number" > 0),
        CONSTRAINT "CK_gov_versions_state" CHECK ("State" IN ('Draft','InReview','Published','Obsolete')),
        CONSTRAINT "FK_governance_document_versions_governance_documents_DocumentId" FOREIGN KEY ("DocumentId") REFERENCES sga.governance_documents ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_governance_document_versions_governance_documents_PolicyDoc~" FOREIGN KEY ("PolicyDocumentId") REFERENCES sga.governance_documents ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_governance_document_versions_users_ApproverUserId" FOREIGN KEY ("ApproverUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_governance_document_versions_users_OwnerUserId" FOREIGN KEY ("OwnerUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_governance_document_versions_users_SubmittedByUserId" FOREIGN KEY ("SubmittedByUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016171206_AddGovernanceDocuments') THEN
    CREATE TABLE sga.governance_document_files (
        "Id" uuid NOT NULL,
        "VersionId" uuid NOT NULL,
        "OriginalFileName" character varying(160) NOT NULL,
        "Content" bytea NOT NULL,
        "Sha256" character varying(64) NOT NULL,
        "Size" integer NOT NULL,
        "IsCurrent" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_governance_document_files" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_gov_files_size" CHECK ("Size" > 0 AND "Size" <= 10485760 AND octet_length("Content") = "Size"),
        CONSTRAINT "FK_governance_document_files_governance_document_versions_Vers~" FOREIGN KEY ("VersionId") REFERENCES sga.governance_document_versions ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016171206_AddGovernanceDocuments') THEN
    CREATE UNIQUE INDEX "IX_governance_document_files_VersionId" ON sga.governance_document_files ("VersionId") WHERE "IsCurrent" = true;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016171206_AddGovernanceDocuments') THEN
    CREATE UNIQUE INDEX "IX_gov_versions_one_draft" ON sga.governance_document_versions ("DocumentId") WHERE "State" IN ('Draft','InReview');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016171206_AddGovernanceDocuments') THEN
    CREATE UNIQUE INDEX "IX_gov_versions_one_published" ON sga.governance_document_versions ("DocumentId") WHERE "State" = 'Published';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016171206_AddGovernanceDocuments') THEN
    CREATE INDEX "IX_governance_document_versions_ApproverUserId" ON sga.governance_document_versions ("ApproverUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016171206_AddGovernanceDocuments') THEN
    CREATE UNIQUE INDEX "IX_governance_document_versions_DocumentId_Number" ON sga.governance_document_versions ("DocumentId", "Number");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016171206_AddGovernanceDocuments') THEN
    CREATE INDEX "IX_governance_document_versions_OwnerUserId" ON sga.governance_document_versions ("OwnerUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016171206_AddGovernanceDocuments') THEN
    CREATE INDEX "IX_governance_document_versions_PolicyDocumentId" ON sga.governance_document_versions ("PolicyDocumentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016171206_AddGovernanceDocuments') THEN
    CREATE INDEX "IX_governance_document_versions_State_ReviewOn" ON sga.governance_document_versions ("State", "ReviewOn");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016171206_AddGovernanceDocuments') THEN
    CREATE INDEX "IX_governance_document_versions_SubmittedByUserId" ON sga.governance_document_versions ("SubmittedByUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016171206_AddGovernanceDocuments') THEN
    CREATE UNIQUE INDEX "IX_governance_documents_Code" ON sga.governance_documents ("Code");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016171206_AddGovernanceDocuments') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261016171206_AddGovernanceDocuments', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016175440_AddIncidentManagement') THEN
    ALTER TABLE sga.auth_module_access ADD "Incidents" boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016175440_AddIncidentManagement') THEN
    CREATE TABLE sga.security_incidents (
        "Id" uuid NOT NULL,
        "Code" character varying(50) NOT NULL,
        "Title" character varying(200) NOT NULL,
        "Category" character varying(40) NOT NULL,
        "Severity" character varying(20) NOT NULL,
        "Description" character varying(4000) NOT NULL,
        "AffectedScope" character varying(2000) NOT NULL,
        "OwnerUserId" uuid NOT NULL,
        "AssetId" uuid,
        "AffectedUserId" uuid,
        "DocumentVersionId" uuid,
        "OccurredAt" timestamp with time zone NOT NULL,
        "ReportedAt" timestamp with time zone NOT NULL,
        "ResponseDueAt" timestamp with time zone NOT NULL,
        "ResolutionDueAt" timestamp with time zone NOT NULL,
        "ConfidentialityAffected" boolean NOT NULL,
        "IntegrityAffected" boolean NOT NULL,
        "AvailabilityAffected" boolean NOT NULL,
        "PersonalDataInvolved" boolean NOT NULL,
        "NotificationAssessment" character varying(3000) NOT NULL,
        "State" character varying(20) NOT NULL,
        "Revision" uuid NOT NULL,
        "FirstResponseAt" timestamp with time zone,
        "ResolvedAt" timestamp with time zone,
        "ClosedAt" timestamp with time zone,
        "RootCause" character varying(3000) NOT NULL,
        "CorrectiveActions" character varying(3000) NOT NULL,
        "LessonsLearned" character varying(3000) NOT NULL,
        "ResolutionEvidence" character varying(2000) NOT NULL,
        "ReopenCount" integer NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_security_incidents" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_incidents_category" CHECK ("Category" IN ('UnauthorizedAccess','Malware','DataLeak','ServiceOutage','Phishing','LostDevice','BackupFailure','Other')),
        CONSTRAINT "CK_incidents_dates" CHECK ("OccurredAt" <= "ReportedAt" AND "ResponseDueAt" >= "ReportedAt" AND "ResolutionDueAt" >= "ResponseDueAt" AND "ReopenCount" >= 0),
        CONSTRAINT "CK_incidents_severity" CHECK ("Severity" IN ('Low','Medium','High','Critical')),
        CONSTRAINT "CK_incidents_state" CHECK ("State" IN ('New','Triage','Contained','Recovering','Resolved','Closed')),
        CONSTRAINT "FK_security_incidents_assets_AssetId" FOREIGN KEY ("AssetId") REFERENCES sga.assets ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_security_incidents_governance_document_versions_DocumentVer~" FOREIGN KEY ("DocumentVersionId") REFERENCES sga.governance_document_versions ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_security_incidents_users_AffectedUserId" FOREIGN KEY ("AffectedUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_security_incidents_users_OwnerUserId" FOREIGN KEY ("OwnerUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016175440_AddIncidentManagement') THEN
    CREATE TABLE sga.incident_evidence (
        "Id" uuid NOT NULL,
        "IncidentId" uuid NOT NULL,
        "FileName" character varying(100) NOT NULL,
        "OriginalFileName" character varying(160) NOT NULL,
        "MediaType" character varying(80) NOT NULL,
        "Content" bytea NOT NULL,
        "Size" integer NOT NULL,
        "Sha256" character varying(64) NOT NULL,
        "Description" character varying(1000) NOT NULL,
        "Voided" boolean NOT NULL,
        "VoidReason" character varying(1000) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_incident_evidence" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_incident_evidence_media" CHECK ("MediaType" IN ('application/pdf','image/png','image/jpeg','text/plain','text/csv')),
        CONSTRAINT "CK_incident_evidence_size" CHECK ("Size" > 0 AND "Size" <= 10485760 AND octet_length("Content") = "Size"),
        CONSTRAINT "FK_incident_evidence_security_incidents_IncidentId" FOREIGN KEY ("IncidentId") REFERENCES sga.security_incidents ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016175440_AddIncidentManagement') THEN
    CREATE TABLE sga.incident_timeline (
        "Id" uuid NOT NULL,
        "IncidentId" uuid NOT NULL,
        "Kind" character varying(50) NOT NULL,
        "FromState" character varying(20) NOT NULL,
        "ToState" character varying(20) NOT NULL,
        "Description" character varying(4000) NOT NULL,
        "SnapshotJson" jsonb NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_incident_timeline" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_incident_timeline_security_incidents_IncidentId" FOREIGN KEY ("IncidentId") REFERENCES sga.security_incidents ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016175440_AddIncidentManagement') THEN
    CREATE UNIQUE INDEX "IX_incident_evidence_IncidentId_Sha256" ON sga.incident_evidence ("IncidentId", "Sha256") WHERE "Voided" = false;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016175440_AddIncidentManagement') THEN
    CREATE INDEX "IX_incident_timeline_IncidentId_CreatedAt" ON sga.incident_timeline ("IncidentId", "CreatedAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016175440_AddIncidentManagement') THEN
    CREATE INDEX "IX_security_incidents_AffectedUserId" ON sga.security_incidents ("AffectedUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016175440_AddIncidentManagement') THEN
    CREATE INDEX "IX_security_incidents_AssetId" ON sga.security_incidents ("AssetId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016175440_AddIncidentManagement') THEN
    CREATE UNIQUE INDEX "IX_security_incidents_Code" ON sga.security_incidents ("Code");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016175440_AddIncidentManagement') THEN
    CREATE INDEX "IX_security_incidents_DocumentVersionId" ON sga.security_incidents ("DocumentVersionId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016175440_AddIncidentManagement') THEN
    CREATE INDEX "IX_security_incidents_OwnerUserId" ON sga.security_incidents ("OwnerUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016175440_AddIncidentManagement') THEN
    CREATE INDEX "IX_security_incidents_ReportedAt" ON sga.security_incidents ("ReportedAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016175440_AddIncidentManagement') THEN
    CREATE INDEX "IX_security_incidents_State_ResolutionDueAt" ON sga.security_incidents ("State", "ResolutionDueAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261016175440_AddIncidentManagement') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261016175440_AddIncidentManagement', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261019163041_AddDocumentAcknowledgements') THEN
    CREATE TABLE sga.document_audiences (
        "Id" uuid NOT NULL,
        "DocumentId" uuid NOT NULL,
        "UserId" uuid NOT NULL,
        "DueDays" integer NOT NULL,
        "Active" boolean NOT NULL,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_document_audiences" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_document_audience_days" CHECK ("DueDays" BETWEEN 1 AND 365),
        CONSTRAINT "FK_document_audiences_governance_documents_DocumentId" FOREIGN KEY ("DocumentId") REFERENCES sga.governance_documents ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_document_audiences_users_UserId" FOREIGN KEY ("UserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261019163041_AddDocumentAcknowledgements') THEN
    CREATE TABLE sga.document_acknowledgements (
        "Id" uuid NOT NULL,
        "AudienceId" uuid NOT NULL,
        "VersionId" uuid NOT NULL,
        "UserId" uuid NOT NULL,
        "UserName" character varying(200) NOT NULL,
        "UserEmail" character varying(254) NOT NULL,
        "DueOn" date NOT NULL,
        "State" character varying(20) NOT NULL,
        "Revision" uuid NOT NULL,
        "ViewedAt" timestamp with time zone,
        "AcknowledgedAt" timestamp with time zone,
        "Statement" character varying(1000) NOT NULL,
        "ClosureReason" character varying(1000) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_document_acknowledgements" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_document_ack_confirmation" CHECK (("State" = 'Acknowledged' AND "AcknowledgedAt" IS NOT NULL AND "ViewedAt" IS NOT NULL AND length("Statement") > 0) OR ("State" <> 'Acknowledged' AND "AcknowledgedAt" IS NULL)),
        CONSTRAINT "CK_document_ack_state" CHECK ("State" IN ('Pending','Acknowledged','Cancelled','Superseded')),
        CONSTRAINT "FK_document_acknowledgements_document_audiences_AudienceId" FOREIGN KEY ("AudienceId") REFERENCES sga.document_audiences ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_document_acknowledgements_governance_document_versions_Vers~" FOREIGN KEY ("VersionId") REFERENCES sga.governance_document_versions ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_document_acknowledgements_users_UserId" FOREIGN KEY ("UserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261019163041_AddDocumentAcknowledgements') THEN
    CREATE INDEX "IX_document_acknowledgements_AudienceId" ON sga.document_acknowledgements ("AudienceId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261019163041_AddDocumentAcknowledgements') THEN
    CREATE INDEX "IX_document_acknowledgements_UserId_State_DueOn" ON sga.document_acknowledgements ("UserId", "State", "DueOn");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261019163041_AddDocumentAcknowledgements') THEN
    CREATE UNIQUE INDEX "IX_document_acknowledgements_VersionId_UserId" ON sga.document_acknowledgements ("VersionId", "UserId") WHERE "State" IN ('Pending','Acknowledged');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261019163041_AddDocumentAcknowledgements') THEN
    CREATE UNIQUE INDEX "IX_document_audiences_DocumentId_UserId" ON sga.document_audiences ("DocumentId", "UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261019163041_AddDocumentAcknowledgements') THEN
    CREATE INDEX "IX_document_audiences_UserId" ON sga.document_audiences ("UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261019163041_AddDocumentAcknowledgements') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261019163041_AddDocumentAcknowledgements', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021130450_AddSoftwareCatalog') THEN
    CREATE TABLE sga.software_catalog (
        "Id" uuid NOT NULL,
        "Name" character varying(180) NOT NULL,
        "Publisher" character varying(180) NOT NULL,
        "NormalizedName" character varying(360) NOT NULL,
        "NormalizedPublisher" character varying(360) NOT NULL,
        "Versions" character varying(500) NOT NULL,
        "Purpose" character varying(2000) NOT NULL,
        "Licensing" character varying(500) NOT NULL,
        "OfficialUrl" character varying(1000) NOT NULL,
        "Conditions" character varying(2000) NOT NULL,
        "EvidenceUrl" character varying(1000) NOT NULL,
        "ResponsibleUserId" uuid NOT NULL,
        "ReviewOn" date NOT NULL,
        "State" character varying(20) NOT NULL,
        "DecisionReason" character varying(2000) NOT NULL,
        "EvaluatedByUserId" uuid,
        "EvaluatorName" character varying(200) NOT NULL,
        "EvaluatedAt" timestamp with time zone,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_software_catalog" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_software_catalog_decision" CHECK ("State" = 'UnderReview' OR ("EvaluatedAt" IS NOT NULL AND "EvaluatedByUserId" IS NOT NULL AND length("DecisionReason") > 0)),
        CONSTRAINT "CK_software_catalog_state" CHECK ("State" IN ('Approved','UnderReview','Prohibited')),
        CONSTRAINT "FK_software_catalog_users_EvaluatedByUserId" FOREIGN KEY ("EvaluatedByUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_software_catalog_users_ResponsibleUserId" FOREIGN KEY ("ResponsibleUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021130450_AddSoftwareCatalog') THEN
    CREATE TABLE sga.software_catalog_history (
        "Id" uuid NOT NULL,
        "SoftwareId" uuid NOT NULL,
        "Action" character varying(40) NOT NULL,
        "Reason" character varying(2000) NOT NULL,
        "BeforeJson" text NOT NULL,
        "AfterJson" text NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_software_catalog_history" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_software_catalog_history_software_catalog_SoftwareId" FOREIGN KEY ("SoftwareId") REFERENCES sga.software_catalog ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021130450_AddSoftwareCatalog') THEN
    CREATE INDEX "IX_software_catalog_EvaluatedByUserId" ON sga.software_catalog ("EvaluatedByUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021130450_AddSoftwareCatalog') THEN
    CREATE UNIQUE INDEX "IX_software_catalog_NormalizedName_NormalizedPublisher" ON sga.software_catalog ("NormalizedName", "NormalizedPublisher");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021130450_AddSoftwareCatalog') THEN
    CREATE INDEX "IX_software_catalog_ResponsibleUserId" ON sga.software_catalog ("ResponsibleUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021130450_AddSoftwareCatalog') THEN
    CREATE INDEX "IX_software_catalog_State_ReviewOn" ON sga.software_catalog ("State", "ReviewOn");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021130450_AddSoftwareCatalog') THEN
    CREATE INDEX "IX_software_catalog_history_SoftwareId_CreatedAt" ON sga.software_catalog_history ("SoftwareId", "CreatedAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021130450_AddSoftwareCatalog') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261021130450_AddSoftwareCatalog', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021142848_AddServiceTickets') THEN
    ALTER TABLE sga.auth_module_access ADD "Tickets" boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021142848_AddServiceTickets') THEN
    CREATE TABLE sga.service_tickets (
        "Id" uuid NOT NULL,
        "Code" character varying(40) NOT NULL,
        "RequesterUserId" uuid NOT NULL,
        "DepartmentId" uuid NOT NULL,
        "AssignedUserId" uuid,
        "Title" character varying(180) NOT NULL,
        "Description" character varying(10000) NOT NULL,
        "Category" character varying(100) NOT NULL,
        "Priority" character varying(20) NOT NULL,
        "State" character varying(20) NOT NULL,
        "DueAt" timestamp with time zone NOT NULL,
        "ResolvedAt" timestamp with time zone,
        "ClosedAt" timestamp with time zone,
        "Resolution" character varying(4000) NOT NULL,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_service_tickets" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_ticket_priority" CHECK ("Priority" IN ('Low','Normal','High','Critical')),
        CONSTRAINT "CK_ticket_state" CHECK ("State" IN ('New','InProgress','Pending','Resolved','Closed')),
        CONSTRAINT "FK_service_tickets_departments_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES sga.departments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_service_tickets_users_AssignedUserId" FOREIGN KEY ("AssignedUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_service_tickets_users_RequesterUserId" FOREIGN KEY ("RequesterUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021142848_AddServiceTickets') THEN
    CREATE TABLE sga.ticket_attachments (
        "Id" uuid NOT NULL,
        "TicketId" uuid NOT NULL,
        "Name" character varying(160) NOT NULL,
        "MediaType" character varying(100) NOT NULL,
        "Content" bytea NOT NULL,
        "Sha256" character varying(64) NOT NULL,
        "Size" integer NOT NULL,
        "InternalOnly" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_ticket_attachments" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_ticket_attachment_size" CHECK ("Size" > 0 AND "Size" <= 10485760),
        CONSTRAINT "FK_ticket_attachments_service_tickets_TicketId" FOREIGN KEY ("TicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021142848_AddServiceTickets') THEN
    CREATE TABLE sga.ticket_entries (
        "Id" uuid NOT NULL,
        "TicketId" uuid NOT NULL,
        "Kind" character varying(40) NOT NULL,
        "Text" character varying(10000) NOT NULL,
        "InternalOnly" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_ticket_entries" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_ticket_entries_service_tickets_TicketId" FOREIGN KEY ("TicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021142848_AddServiceTickets') THEN
    CREATE TABLE sga.ticket_participants (
        "Id" uuid NOT NULL,
        "TicketId" uuid NOT NULL,
        "UserId" uuid NOT NULL,
        "Active" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_ticket_participants" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_ticket_participants_service_tickets_TicketId" FOREIGN KEY ("TicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_participants_users_UserId" FOREIGN KEY ("UserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021142848_AddServiceTickets') THEN
    CREATE INDEX "IX_service_tickets_AssignedUserId" ON sga.service_tickets ("AssignedUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021142848_AddServiceTickets') THEN
    CREATE UNIQUE INDEX "IX_service_tickets_Code" ON sga.service_tickets ("Code");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021142848_AddServiceTickets') THEN
    CREATE INDEX "IX_service_tickets_DepartmentId_State_DueAt" ON sga.service_tickets ("DepartmentId", "State", "DueAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021142848_AddServiceTickets') THEN
    CREATE INDEX "IX_service_tickets_RequesterUserId" ON sga.service_tickets ("RequesterUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021142848_AddServiceTickets') THEN
    CREATE INDEX "IX_ticket_attachments_TicketId_CreatedAt" ON sga.ticket_attachments ("TicketId", "CreatedAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021142848_AddServiceTickets') THEN
    CREATE INDEX "IX_ticket_entries_TicketId_CreatedAt" ON sga.ticket_entries ("TicketId", "CreatedAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021142848_AddServiceTickets') THEN
    CREATE UNIQUE INDEX "IX_ticket_participants_TicketId_UserId" ON sga.ticket_participants ("TicketId", "UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021142848_AddServiceTickets') THEN
    CREATE INDEX "IX_ticket_participants_UserId_Active" ON sga.ticket_participants ("UserId", "Active");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021142848_AddServiceTickets') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261021142848_AddServiceTickets', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021191656_AddDatabaseBackupDownloads') THEN
    CREATE TABLE sga.database_backup_sources (
        "Id" uuid NOT NULL,
        "Name" character varying(180) NOT NULL,
        "Environment" character varying(30) NOT NULL,
        "ConnectionKey" character varying(64) NOT NULL,
        "Active" boolean NOT NULL,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_database_backup_sources" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021191656_AddDatabaseBackupDownloads') THEN
    CREATE TABLE sga.database_backup_grants (
        "SourceId" uuid NOT NULL,
        "UserId" uuid NOT NULL,
        "CanRequest" boolean NOT NULL,
        "CanDownload" boolean NOT NULL,
        CONSTRAINT "PK_database_backup_grants" PRIMARY KEY ("SourceId", "UserId"),
        CONSTRAINT "FK_database_backup_grants_database_backup_sources_SourceId" FOREIGN KEY ("SourceId") REFERENCES sga.database_backup_sources ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_database_backup_grants_users_UserId" FOREIGN KEY ("UserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021191656_AddDatabaseBackupDownloads') THEN
    CREATE TABLE sga.database_backup_jobs (
        "Id" uuid NOT NULL,
        "SourceId" uuid NOT NULL,
        "RequestedByUserId" uuid NOT NULL,
        "SourceName" character varying(180) NOT NULL,
        "Environment" character varying(30) NOT NULL,
        "Reason" character varying(1000) NOT NULL,
        "State" character varying(20) NOT NULL,
        "StartedAt" timestamp with time zone,
        "FinishedAt" timestamp with time zone,
        "ExpiresAt" timestamp with time zone,
        "SizeBytes" bigint NOT NULL,
        "Sha256" character varying(64) NOT NULL,
        "ResultCode" character varying(40) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_database_backup_jobs" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_database_backup_jobs_State" CHECK ("State" IN ('Queued','Running','Ready','Failed','Expired')),
        CONSTRAINT "FK_database_backup_jobs_database_backup_sources_SourceId" FOREIGN KEY ("SourceId") REFERENCES sga.database_backup_sources ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_database_backup_jobs_users_RequestedByUserId" FOREIGN KEY ("RequestedByUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021191656_AddDatabaseBackupDownloads') THEN
    CREATE INDEX "IX_database_backup_grants_UserId" ON sga.database_backup_grants ("UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021191656_AddDatabaseBackupDownloads') THEN
    CREATE INDEX "IX_database_backup_jobs_RequestedByUserId" ON sga.database_backup_jobs ("RequestedByUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021191656_AddDatabaseBackupDownloads') THEN
    CREATE UNIQUE INDEX "IX_database_backup_jobs_SourceId" ON sga.database_backup_jobs ("SourceId") WHERE "State" IN ('Queued','Running');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021191656_AddDatabaseBackupDownloads') THEN
    CREATE INDEX "IX_database_backup_jobs_SourceId_CreatedAt" ON sga.database_backup_jobs ("SourceId", "CreatedAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021191656_AddDatabaseBackupDownloads') THEN
    CREATE INDEX "IX_database_backup_jobs_State_CreatedAt" ON sga.database_backup_jobs ("State", "CreatedAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021191656_AddDatabaseBackupDownloads') THEN
    CREATE UNIQUE INDEX "IX_database_backup_sources_Name" ON sga.database_backup_sources ("Name");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021191656_AddDatabaseBackupDownloads') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261021191656_AddDatabaseBackupDownloads', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021195425_AddDatabaseBackupCredentials') THEN
    ALTER TABLE sga.database_backup_sources ADD "DatabaseName" character varying(63) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021195425_AddDatabaseBackupCredentials') THEN
    ALTER TABLE sga.database_backup_sources ADD "EncryptedConnection" character varying(30000) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021195425_AddDatabaseBackupCredentials') THEN
    ALTER TABLE sga.database_backup_sources ADD "Port" integer NOT NULL DEFAULT 5432;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021195425_AddDatabaseBackupCredentials') THEN
    ALTER TABLE sga.database_backup_sources ADD "Server" character varying(253) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021195425_AddDatabaseBackupCredentials') THEN
    ALTER TABLE sga.database_backup_sources ADD "Username" character varying(254) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261021195425_AddDatabaseBackupCredentials') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261021195425_AddDatabaseBackupCredentials', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261022125705_AddCompanyApplications') THEN
    CREATE TABLE sga.company_applications (
        "Id" uuid NOT NULL,
        "Name" character varying(160) NOT NULL,
        "NameKey" character varying(160) NOT NULL,
        "Description" character varying(500) NOT NULL,
        "Category" character varying(60) NOT NULL,
        "Url" character varying(2000) NOT NULL,
        "Responsible" character varying(160) NOT NULL,
        "Featured" boolean NOT NULL,
        "Active" boolean NOT NULL,
        "DisplayOrder" integer NOT NULL,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_company_applications" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261022125705_AddCompanyApplications') THEN
    CREATE INDEX "IX_company_applications_Active_DisplayOrder" ON sga.company_applications ("Active", "DisplayOrder");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261022125705_AddCompanyApplications') THEN
    CREATE UNIQUE INDEX "IX_company_applications_NameKey" ON sga.company_applications ("NameKey");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261022125705_AddCompanyApplications') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261022125705_AddCompanyApplications', '10.0.12');
    END IF;
END $EF$;
COMMIT;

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

START TRANSACTION;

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

START TRANSACTION;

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

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023171546_AddTicketSlaAlerts') THEN
    ALTER TABLE sga.ticket_sla_policies ADD "AlertsEnabled" boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023171546_AddTicketSlaAlerts') THEN
    ALTER TABLE sga.ticket_sla_policies ADD "EscalationMinutes" integer NOT NULL DEFAULT 0;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023171546_AddTicketSlaAlerts') THEN
    ALTER TABLE sga.ticket_sla_policies ADD "WarningMinutes" integer NOT NULL DEFAULT 0;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023171546_AddTicketSlaAlerts') THEN
    ALTER TABLE sga.service_tickets ADD "SlaAlertCycleId" uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023171546_AddTicketSlaAlerts') THEN
    ALTER TABLE sga.service_tickets ADD "SlaAlertsCheckedAt" timestamp with time zone;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023171546_AddTicketSlaAlerts') THEN
    ALTER TABLE sga.service_tickets ADD "SlaAlertsEnabled" boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023171546_AddTicketSlaAlerts') THEN
    ALTER TABLE sga.service_tickets ADD "SlaEscalationMinutes" integer NOT NULL DEFAULT 0;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023171546_AddTicketSlaAlerts') THEN
    ALTER TABLE sga.service_tickets ADD "SlaWarningMinutes" integer NOT NULL DEFAULT 0;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023171546_AddTicketSlaAlerts') THEN
    CREATE TABLE sga.ticket_sla_alerts (
        "Id" uuid NOT NULL,
        "TicketId" uuid NOT NULL,
        "CycleId" uuid NOT NULL,
        "Target" character varying(20) NOT NULL,
        "Stage" character varying(20) NOT NULL,
        "DueAt" timestamp with time zone NOT NULL,
        "RaisedAt" timestamp with time zone NOT NULL,
        "StageReachedAt" timestamp with time zone NOT NULL,
        "Active" boolean NOT NULL,
        "ClosedAt" timestamp with time zone,
        "CloseReason" character varying(40) NOT NULL,
        "RecipientIssues" character varying(500) NOT NULL,
        "CurrentRecipients" integer NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_ticket_sla_alerts" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_ticket_alert_stage" CHECK ("Stage" IN ('Risk','Overdue','Escalated')),
        CONSTRAINT "CK_ticket_alert_target" CHECK ("Target" IN ('Response','Resolution')),
        CONSTRAINT "FK_ticket_sla_alerts_service_tickets_TicketId" FOREIGN KEY ("TicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023171546_AddTicketSlaAlerts') THEN
    CREATE TABLE sga.ticket_sla_monitor (
        "Id" integer GENERATED BY DEFAULT AS IDENTITY,
        "LastRunAt" timestamp with time zone NOT NULL,
        "LastSuccessAt" timestamp with time zone,
        "ResultCode" character varying(40) NOT NULL,
        "Scanned" integer NOT NULL,
        "Failed" integer NOT NULL,
        CONSTRAINT "PK_ticket_sla_monitor" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_ticket_monitor_single" CHECK ("Id" = 1)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023171546_AddTicketSlaAlerts') THEN
    CREATE TABLE sga.ticket_sla_deliveries (
        "Id" uuid NOT NULL,
        "AlertId" uuid NOT NULL,
        "UserId" uuid NOT NULL,
        "Stage" character varying(20) NOT NULL,
        "RecipientRole" character varying(40) NOT NULL,
        "ReadAt" timestamp with time zone,
        "WithdrawnAt" timestamp with time zone,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_ticket_sla_deliveries" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_ticket_sla_deliveries_ticket_sla_alerts_AlertId" FOREIGN KEY ("AlertId") REFERENCES sga.ticket_sla_alerts ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_sla_deliveries_users_UserId" FOREIGN KEY ("UserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023171546_AddTicketSlaAlerts') THEN
    ALTER TABLE sga.ticket_sla_policies ADD CONSTRAINT "CK_sla_alert_intervals" CHECK (NOT "AlertsEnabled" OR ("WarningMinutes" BETWEEN 1 AND 525600 AND "EscalationMinutes" BETWEEN 1 AND 525600));
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023171546_AddTicketSlaAlerts') THEN
    CREATE INDEX "IX_ticket_sla_alerts_Active_Stage" ON sga.ticket_sla_alerts ("Active", "Stage");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023171546_AddTicketSlaAlerts') THEN
    CREATE UNIQUE INDEX "IX_ticket_sla_alerts_TicketId_CycleId_Target" ON sga.ticket_sla_alerts ("TicketId", "CycleId", "Target");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023171546_AddTicketSlaAlerts') THEN
    CREATE UNIQUE INDEX "IX_ticket_sla_deliveries_AlertId_UserId_Stage" ON sga.ticket_sla_deliveries ("AlertId", "UserId", "Stage");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023171546_AddTicketSlaAlerts') THEN
    CREATE INDEX "IX_ticket_sla_deliveries_UserId_ReadAt" ON sga.ticket_sla_deliveries ("UserId", "ReadAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261023171546_AddTicketSlaAlerts') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261023171546_AddTicketSlaAlerts', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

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

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE TABLE sga.knowledge_articles (
        "Id" uuid NOT NULL,
        "Code" character varying(40) NOT NULL,
        "Kind" character varying(20) NOT NULL,
        "DepartmentId" uuid NOT NULL,
        "SourceTicketId" uuid,
        "SourceIncidentId" uuid,
        "State" character varying(20) NOT NULL,
        "CurrentVersion" integer NOT NULL,
        "PublishedVersion" integer,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_knowledge_articles" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_knowledge_kind" CHECK ("Kind" IN ('Article','Lesson')),
        CONSTRAINT "CK_knowledge_state" CHECK ("State" IN ('Draft','Review','Published','Archived')),
        CONSTRAINT "CK_knowledge_versions" CHECK ("CurrentVersion" >= 1 AND ("PublishedVersion" IS NULL OR "PublishedVersion" BETWEEN 1 AND "CurrentVersion")),
        CONSTRAINT "FK_knowledge_articles_departments_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES sga.departments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_knowledge_articles_security_incidents_SourceIncidentId" FOREIGN KEY ("SourceIncidentId") REFERENCES sga.security_incidents ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_knowledge_articles_service_tickets_SourceTicketId" FOREIGN KEY ("SourceTicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE TABLE sga.knowledge_versions (
        "Id" uuid NOT NULL,
        "ArticleId" uuid NOT NULL,
        "Number" integer NOT NULL,
        "Title" character varying(180) NOT NULL,
        "Problem" character varying(8000) NOT NULL,
        "Cause" character varying(4000) NOT NULL,
        "Solution" character varying(12000) NOT NULL,
        "Keywords" character varying(300) NOT NULL,
        "CategoryId" uuid,
        "Audience" character varying(20) NOT NULL,
        "ActionPlan" character varying(6000) NOT NULL,
        "VerificationPlan" character varying(3000) NOT NULL,
        "PrivacyStatus" character varying(20) NOT NULL,
        "PrivacyAssessment" character varying(3000) NOT NULL,
        "ActionOwnerId" uuid,
        "ActionDueDate" date,
        "ActionStatus" character varying(20) NOT NULL,
        "VerificationEvidence" character varying(3000) NOT NULL,
        "PublishedAt" timestamp with time zone,
        "PublishedBy" text,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_knowledge_versions" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_knowledge_action" CHECK ("ActionStatus" IN ('Pending','InProgress','Completed')),
        CONSTRAINT "CK_knowledge_audience" CHECK ("Audience" IN ('Internal','Department','Company')),
        CONSTRAINT "CK_knowledge_privacy" CHECK ("PrivacyStatus" IN ('NotAssessed','No','Yes')),
        CONSTRAINT "FK_knowledge_versions_knowledge_articles_ArticleId" FOREIGN KEY ("ArticleId") REFERENCES sga.knowledge_articles ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_knowledge_versions_ticket_categories_CategoryId" FOREIGN KEY ("CategoryId") REFERENCES sga.ticket_categories ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_knowledge_versions_users_ActionOwnerId" FOREIGN KEY ("ActionOwnerId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE TABLE sga.ticket_knowledge_links (
        "Id" uuid NOT NULL,
        "TicketId" uuid NOT NULL,
        "VersionId" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_ticket_knowledge_links" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_ticket_knowledge_links_knowledge_versions_VersionId" FOREIGN KEY ("VersionId") REFERENCES sga.knowledge_versions ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_knowledge_links_service_tickets_TicketId" FOREIGN KEY ("TicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE UNIQUE INDEX "IX_knowledge_articles_Code" ON sga.knowledge_articles ("Code");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE INDEX "IX_knowledge_articles_DepartmentId" ON sga.knowledge_articles ("DepartmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE UNIQUE INDEX "IX_knowledge_articles_SourceIncidentId" ON sga.knowledge_articles ("SourceIncidentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE UNIQUE INDEX "IX_knowledge_articles_SourceTicketId" ON sga.knowledge_articles ("SourceTicketId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE INDEX "IX_knowledge_versions_ActionOwnerId" ON sga.knowledge_versions ("ActionOwnerId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE UNIQUE INDEX "IX_knowledge_versions_ArticleId_Number" ON sga.knowledge_versions ("ArticleId", "Number");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE INDEX "IX_knowledge_versions_CategoryId" ON sga.knowledge_versions ("CategoryId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE UNIQUE INDEX "IX_ticket_knowledge_links_TicketId_VersionId" ON sga.ticket_knowledge_links ("TicketId", "VersionId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE INDEX "IX_ticket_knowledge_links_VersionId" ON sga.ticket_knowledge_links ("VersionId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261024151709_AddKnowledgeAndLessons', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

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

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    ALTER TABLE sga.ticket_categories ADD "AccessOnboarding" boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    ALTER TABLE sga.assets ADD "LicenseCapacity" integer;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    CREATE TABLE sga.ticket_access_plans (
        "Id" uuid NOT NULL,
        "TicketId" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "DepartmentId" uuid NOT NULL,
        "State" character varying(30) NOT NULL,
        "ApprovedBy" uuid,
        "ApprovedAt" timestamp with time zone,
        "ProvisionedAt" timestamp with time zone,
        "DecisionReason" character varying(1000) NOT NULL,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_ticket_access_plans" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_access_plan_state" CHECK ("State" IN ('PendingApproval','Approved','Rejected','Cancelled','Provisioned')),
        CONSTRAINT "FK_ticket_access_plans_departments_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES sga.departments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_access_plans_service_tickets_TicketId" FOREIGN KEY ("TicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_access_plans_users_ApprovedBy" FOREIGN KEY ("ApprovedBy") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_access_plans_users_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    CREATE TABLE sga.ticket_access_items (
        "Id" uuid NOT NULL,
        "PlanId" uuid NOT NULL,
        "AccessRequestId" uuid NOT NULL,
        "UserAccessId" uuid,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_ticket_access_items" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_ticket_access_items_access_requests_AccessRequestId" FOREIGN KEY ("AccessRequestId") REFERENCES sga.access_requests ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_access_items_ticket_access_plans_PlanId" FOREIGN KEY ("PlanId") REFERENCES sga.ticket_access_plans ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_access_items_user_accesses_UserAccessId" FOREIGN KEY ("UserAccessId") REFERENCES sga.user_accesses ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    ALTER TABLE sga.ticket_categories ADD CONSTRAINT "CK_ticket_category_access" CHECK (NOT "AccessOnboarding" OR ("DepartmentId" IS NOT NULL AND "HrAction" = 'None' AND NOT "CreatesIncident"));
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    ALTER TABLE sga.assets ADD CONSTRAINT "CK_asset_license_capacity" CHECK ("LicenseCapacity" IS NULL OR "LicenseCapacity" >= 0);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    CREATE UNIQUE INDEX "IX_ticket_access_items_AccessRequestId" ON sga.ticket_access_items ("AccessRequestId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    CREATE INDEX "IX_ticket_access_items_PlanId" ON sga.ticket_access_items ("PlanId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    CREATE INDEX "IX_ticket_access_items_UserAccessId" ON sga.ticket_access_items ("UserAccessId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    CREATE INDEX "IX_ticket_access_plans_ApprovedBy" ON sga.ticket_access_plans ("ApprovedBy");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    CREATE INDEX "IX_ticket_access_plans_DepartmentId_State" ON sga.ticket_access_plans ("DepartmentId", "State");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    CREATE INDEX "IX_ticket_access_plans_EmployeeId" ON sga.ticket_access_plans ("EmployeeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    CREATE UNIQUE INDEX "IX_ticket_access_plans_TicketId" ON sga.ticket_access_plans ("TicketId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024182710_AddTicketAccessOnboarding') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261024182710_AddTicketAccessOnboarding', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    ALTER TABLE sga.auth_module_access ADD "Changes" boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE TABLE sga.change_requests (
        "Id" uuid NOT NULL,
        "DepartmentId" uuid NOT NULL,
        "RequesterUserId" uuid NOT NULL,
        "SourceTicketId" uuid,
        "Code" character varying(40) NOT NULL,
        "Title" character varying(180) NOT NULL,
        "Category" character varying(40) NOT NULL,
        "Type" character varying(40) NOT NULL,
        "Description" character varying(4000) NOT NULL,
        "BusinessReason" character varying(2000) NOT NULL,
        "AffectedScope" character varying(2000) NOT NULL,
        "Environment" character varying(40) NOT NULL,
        "AssetId" uuid NOT NULL,
        "OwnerUserId" uuid NOT NULL,
        "ApproverUserId" uuid NOT NULL,
        "ValidatorUserId" uuid NOT NULL,
        "WindowStart" timestamp with time zone NOT NULL,
        "WindowEnd" timestamp with time zone NOT NULL,
        "Impact" integer NOT NULL,
        "Likelihood" integer NOT NULL,
        "Risk" character varying(40) NOT NULL,
        "RiskAssessment" character varying(2000) NOT NULL,
        "BackupRequired" boolean NOT NULL,
        "BackupPlan" character varying(2000) NOT NULL,
        "ExecutionPlan" character varying(4000) NOT NULL,
        "ValidationPlan" character varying(2000) NOT NULL,
        "RollbackPlan" character varying(4000) NOT NULL,
        "CommunicationPlan" character varying(2000) NOT NULL,
        "EmergencyReason" character varying(2000) NOT NULL,
        "State" character varying(40) NOT NULL,
        "PlanVersion" integer NOT NULL,
        "Revision" uuid NOT NULL,
        "SubmittedAt" timestamp with time zone,
        "ApprovedAt" timestamp with time zone,
        "ApprovedBy" uuid,
        "RiskApprovedAt" timestamp with time zone,
        "RiskApprovedBy" uuid,
        "StartedAt" timestamp with time zone,
        "FinishedAt" timestamp with time zone,
        "ClosedAt" timestamp with time zone,
        "Outcome" character varying(40) NOT NULL,
        "CompletionEvidence" character varying(4000) NOT NULL,
        "ValidationEvidence" character varying(4000) NOT NULL,
        "BackupEvidence" character varying(4000) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_change_requests" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_change_risk" CHECK ("Impact" BETWEEN 1 AND 3 AND "Likelihood" BETWEEN 1 AND 3),
        CONSTRAINT "CK_change_separation" CHECK ("ApproverUserId" <> "RequesterUserId" AND "ApproverUserId" <> "OwnerUserId" AND "ValidatorUserId" <> "OwnerUserId"),
        CONSTRAINT "CK_change_state" CHECK ("State" IN ('Draft','PendingApproval','Approved','Scheduled','Executing','PendingValidation','Closed','Rejected','Cancelled')),
        CONSTRAINT "CK_change_window" CHECK ("WindowEnd" > "WindowStart"),
        CONSTRAINT "FK_change_requests_assets_AssetId" FOREIGN KEY ("AssetId") REFERENCES sga.assets ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_change_requests_departments_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES sga.departments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_change_requests_service_tickets_SourceTicketId" FOREIGN KEY ("SourceTicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_change_requests_users_ApprovedBy" FOREIGN KEY ("ApprovedBy") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_change_requests_users_ApproverUserId" FOREIGN KEY ("ApproverUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_change_requests_users_OwnerUserId" FOREIGN KEY ("OwnerUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_change_requests_users_RequesterUserId" FOREIGN KEY ("RequesterUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_change_requests_users_RiskApprovedBy" FOREIGN KEY ("RiskApprovedBy") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_change_requests_users_ValidatorUserId" FOREIGN KEY ("ValidatorUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE TABLE sga.change_entries (
        "Id" uuid NOT NULL,
        "ChangeId" uuid NOT NULL,
        "Kind" character varying(40) NOT NULL,
        "Description" character varying(9000) NOT NULL,
        "SnapshotJson" text NOT NULL,
        "EvidenceUrl" character varying(2000) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_change_entries" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_change_entries_change_requests_ChangeId" FOREIGN KEY ("ChangeId") REFERENCES sga.change_requests ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE INDEX "IX_change_entries_ChangeId_CreatedAt" ON sga.change_entries ("ChangeId", "CreatedAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE INDEX "IX_change_requests_ApprovedBy" ON sga.change_requests ("ApprovedBy");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE INDEX "IX_change_requests_ApproverUserId" ON sga.change_requests ("ApproverUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE INDEX "IX_change_requests_AssetId_Environment_WindowStart" ON sga.change_requests ("AssetId", "Environment", "WindowStart");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE UNIQUE INDEX "IX_change_requests_Code" ON sga.change_requests ("Code");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE INDEX "IX_change_requests_DepartmentId_State_WindowStart" ON sga.change_requests ("DepartmentId", "State", "WindowStart");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE INDEX "IX_change_requests_OwnerUserId" ON sga.change_requests ("OwnerUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE INDEX "IX_change_requests_RequesterUserId" ON sga.change_requests ("RequesterUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE INDEX "IX_change_requests_RiskApprovedBy" ON sga.change_requests ("RiskApprovedBy");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE INDEX "IX_change_requests_SourceTicketId" ON sga.change_requests ("SourceTicketId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    CREATE INDEX "IX_change_requests_ValidatorUserId" ON sga.change_requests ("ValidatorUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024195859_AddChangeManagement') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261024195859_AddChangeManagement', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    ALTER TABLE sga.auth_module_access ADD "Problems" boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE TABLE sga.problem_records (
        "Id" uuid NOT NULL,
        "DepartmentId" uuid NOT NULL,
        "OwnerUserId" uuid NOT NULL,
        "VerifierUserId" uuid NOT NULL,
        "Code" character varying(40) NOT NULL,
        "Title" character varying(180) NOT NULL,
        "Description" character varying(4000) NOT NULL,
        "Impact" character varying(2000) NOT NULL,
        "State" character varying(30) NOT NULL,
        "Cycle" integer NOT NULL,
        "RootCause" character varying(4000) NOT NULL,
        "AnalysisEvidence" character varying(4000) NOT NULL,
        "Workaround" character varying(4000) NOT NULL,
        "LessonsLearned" character varying(4000) NOT NULL,
        "VerificationDue" date,
        "MonitoringStartedAt" timestamp with time zone,
        "ClosedAt" timestamp with time zone,
        "ClosureEvidence" character varying(4000) NOT NULL,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_problem_records" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_problem_cycle" CHECK ("Cycle" > 0),
        CONSTRAINT "CK_problem_people" CHECK ("OwnerUserId" <> "VerifierUserId"),
        CONSTRAINT "CK_problem_state" CHECK ("State" IN ('New','Investigating','ActionPlan','Monitoring','Closed','Cancelled')),
        CONSTRAINT "FK_problem_records_departments_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES sga.departments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_problem_records_users_OwnerUserId" FOREIGN KEY ("OwnerUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_problem_records_users_VerifierUserId" FOREIGN KEY ("VerifierUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE TABLE sga.corrective_actions (
        "Id" uuid NOT NULL,
        "ProblemId" uuid NOT NULL,
        "Cycle" integer NOT NULL,
        "OwnerUserId" uuid NOT NULL,
        "VerifierUserId" uuid NOT NULL,
        "Title" character varying(180) NOT NULL,
        "Plan" character varying(4000) NOT NULL,
        "DueDate" date NOT NULL,
        "State" character varying(30) NOT NULL,
        "ExecutionEvidence" character varying(4000) NOT NULL,
        "VerificationEvidence" character varying(4000) NOT NULL,
        "SubmittedAt" timestamp with time zone,
        "VerifiedAt" timestamp with time zone,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_corrective_actions" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_corrective_cycle" CHECK ("Cycle" > 0),
        CONSTRAINT "CK_corrective_people" CHECK ("OwnerUserId" <> "VerifierUserId"),
        CONSTRAINT "CK_corrective_state" CHECK ("State" IN ('Open','InProgress','PendingVerification','Effective','Ineffective')),
        CONSTRAINT "FK_corrective_actions_problem_records_ProblemId" FOREIGN KEY ("ProblemId") REFERENCES sga.problem_records ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_corrective_actions_users_OwnerUserId" FOREIGN KEY ("OwnerUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_corrective_actions_users_VerifierUserId" FOREIGN KEY ("VerifierUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE TABLE sga.problem_entries (
        "Id" uuid NOT NULL,
        "ProblemId" uuid NOT NULL,
        "Kind" character varying(40) NOT NULL,
        "Text" character varying(9000) NOT NULL,
        "SnapshotJson" text NOT NULL,
        "EvidenceUrl" character varying(2000) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_problem_entries" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_problem_entries_problem_records_ProblemId" FOREIGN KEY ("ProblemId") REFERENCES sga.problem_records ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE TABLE sga.problem_links (
        "Id" uuid NOT NULL,
        "ProblemId" uuid NOT NULL,
        "Kind" character varying(20) NOT NULL,
        "TargetId" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_problem_links" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_problem_link_kind" CHECK ("Kind" IN ('Ticket','Incident','Change')),
        CONSTRAINT "FK_problem_links_problem_records_ProblemId" FOREIGN KEY ("ProblemId") REFERENCES sga.problem_records ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE INDEX "IX_corrective_actions_OwnerUserId" ON sga.corrective_actions ("OwnerUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE INDEX "IX_corrective_actions_ProblemId_Cycle_State_DueDate" ON sga.corrective_actions ("ProblemId", "Cycle", "State", "DueDate");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE INDEX "IX_corrective_actions_VerifierUserId" ON sga.corrective_actions ("VerifierUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE INDEX "IX_problem_entries_ProblemId_CreatedAt" ON sga.problem_entries ("ProblemId", "CreatedAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE UNIQUE INDEX "IX_problem_links_ProblemId_Kind_TargetId" ON sga.problem_links ("ProblemId", "Kind", "TargetId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE UNIQUE INDEX "IX_problem_records_Code" ON sga.problem_records ("Code");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE INDEX "IX_problem_records_DepartmentId_State" ON sga.problem_records ("DepartmentId", "State");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE INDEX "IX_problem_records_OwnerUserId" ON sga.problem_records ("OwnerUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    CREATE INDEX "IX_problem_records_VerifierUserId" ON sga.problem_records ("VerifierUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024202004_AddProblemManagement') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261024202004_AddProblemManagement', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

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

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    CREATE TABLE sga.admission_checklists (
        "Id" uuid NOT NULL,
        "TicketId" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "DepartmentId" uuid NOT NULL,
        "Title" character varying(160) NOT NULL,
        "TemplateVersion" integer NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_admission_checklists" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_admission_checklists_departments_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES sga.departments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_admission_checklists_service_tickets_TicketId" FOREIGN KEY ("TicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_admission_checklists_users_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    CREATE TABLE sga.admission_templates (
        "Id" uuid NOT NULL,
        "DepartmentId" uuid NOT NULL,
        "Title" character varying(160) NOT NULL,
        "StepsJson" text NOT NULL,
        "Active" boolean NOT NULL,
        "Version" integer NOT NULL,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_admission_templates" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_admission_templates_departments_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES sga.departments ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    CREATE TABLE sga.admission_checklist_steps (
        "Id" uuid NOT NULL,
        "ChecklistId" uuid NOT NULL,
        "Kind" character varying(30) NOT NULL,
        "Title" character varying(160) NOT NULL,
        "Instructions" character varying(2000) NOT NULL,
        "Required" boolean NOT NULL,
        "OwnerRole" character varying(30) NOT NULL,
        "OwnerUserId" uuid,
        "DueOn" date NOT NULL,
        "Position" integer NOT NULL,
        "DocumentId" uuid,
        "State" character varying(30) NOT NULL,
        "Evidence" character varying(4000) NOT NULL,
        "EvidenceAttachmentId" uuid,
        "CompletedBy" uuid,
        "CompletedAt" timestamp with time zone,
        "ExceptionRequestedBy" uuid,
        "ExceptionRequestedAt" timestamp with time zone,
        "ExceptionReason" character varying(1000) NOT NULL,
        "ExceptionDecidedBy" uuid,
        "ExceptionDecidedAt" timestamp with time zone,
        "ExceptionDecision" character varying(1000) NOT NULL,
        "FinalState" character varying(30) NOT NULL,
        "FinalEvidence" character varying(4000) NOT NULL,
        "SealedAt" timestamp with time zone,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_admission_checklist_steps" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_admission_exception_separation" CHECK ("ExceptionDecidedBy" IS NULL OR "ExceptionRequestedBy" <> "ExceptionDecidedBy"),
        CONSTRAINT "CK_admission_step_kind" CHECK ("Kind" IN ('Approval','Provision','Equipment','Terms','Acknowledgements','Manual')),
        CONSTRAINT "CK_admission_step_state" CHECK ("State" IN ('Pending','Completed','ExceptionRequested','ExceptionRejected','Waived')),
        CONSTRAINT "FK_admission_checklist_steps_admission_checklists_ChecklistId" FOREIGN KEY ("ChecklistId") REFERENCES sga.admission_checklists ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_admission_checklist_steps_governance_documents_DocumentId" FOREIGN KEY ("DocumentId") REFERENCES sga.governance_documents ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_admission_checklist_steps_ticket_attachments_EvidenceAttach~" FOREIGN KEY ("EvidenceAttachmentId") REFERENCES sga.ticket_attachments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_admission_checklist_steps_users_OwnerUserId" FOREIGN KEY ("OwnerUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    CREATE UNIQUE INDEX "IX_admission_checklist_steps_ChecklistId_Position" ON sga.admission_checklist_steps ("ChecklistId", "Position");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    CREATE INDEX "IX_admission_checklist_steps_DocumentId" ON sga.admission_checklist_steps ("DocumentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    CREATE INDEX "IX_admission_checklist_steps_EvidenceAttachmentId" ON sga.admission_checklist_steps ("EvidenceAttachmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    CREATE INDEX "IX_admission_checklist_steps_OwnerUserId_State_DueOn" ON sga.admission_checklist_steps ("OwnerUserId", "State", "DueOn");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    CREATE INDEX "IX_admission_checklists_DepartmentId" ON sga.admission_checklists ("DepartmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    CREATE INDEX "IX_admission_checklists_EmployeeId" ON sga.admission_checklists ("EmployeeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    CREATE UNIQUE INDEX "IX_admission_checklists_TicketId" ON sga.admission_checklists ("TicketId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    CREATE UNIQUE INDEX "IX_admission_templates_DepartmentId" ON sga.admission_templates ("DepartmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024222527_AddAdmissionChecklists') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261024222527_AddAdmissionChecklists', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    ALTER TABLE sga.notebook_custodies ADD "ReturnSourceTicketId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE TABLE sga.offboarding_checklists (
        "Id" uuid NOT NULL,
        "TicketId" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "EmployeeDepartmentId" uuid NOT NULL,
        "Reference" character varying(30) NOT NULL,
        "EffectiveDate" date NOT NULL,
        "State" character varying(30) NOT NULL,
        "Revision" uuid NOT NULL,
        "PrivacyPolicyVersionId" uuid,
        "PrivacyOwnerId" uuid,
        "PrivacyReviewOn" date,
        "PrivacyReviewedAt" timestamp with time zone,
        "PrivacyReviewedBy" uuid,
        "LegalHold" boolean NOT NULL,
        "HoldReason" character varying(1000) NOT NULL,
        "HoldEstablishedBy" uuid,
        "HoldEstablishedAt" timestamp with time zone,
        "PrivacyEvidence" character varying(4000) NOT NULL,
        "CompletedAt" timestamp with time zone,
        "FinalProofJson" text NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_offboarding_checklists" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_offboarding_state" CHECK ("State" IN ('Open','Completed','Cancelled')),
        CONSTRAINT "FK_offboarding_checklists_departments_EmployeeDepartmentId" FOREIGN KEY ("EmployeeDepartmentId") REFERENCES sga.departments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_offboarding_checklists_governance_document_versions_Privacy~" FOREIGN KEY ("PrivacyPolicyVersionId") REFERENCES sga.governance_document_versions ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_offboarding_checklists_service_tickets_TicketId" FOREIGN KEY ("TicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_offboarding_checklists_users_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_offboarding_checklists_users_PrivacyOwnerId" FOREIGN KEY ("PrivacyOwnerId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE TABLE sga.offboarding_equipment (
        "Id" uuid NOT NULL,
        "ChecklistId" uuid NOT NULL,
        "CustodyId" uuid NOT NULL,
        "NotebookId" uuid NOT NULL,
        "AssetTag" character varying(80) NOT NULL,
        "SerialNumber" character varying(120) NOT NULL,
        "EquipmentType" character varying(30) NOT NULL,
        "Model" character varying(300) NOT NULL,
        "OwnerUserId" uuid,
        "DueOn" date NOT NULL,
        "DataTreatment" character varying(30) NOT NULL,
        "ProcedureReference" character varying(300) NOT NULL,
        "DataEvidence" character varying(4000) NOT NULL,
        "DataReviewedBy" uuid,
        "DataReviewedAt" timestamp with time zone,
        "ReleasedAt" timestamp with time zone,
        "ReleasedBy" uuid,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_offboarding_equipment" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_offboarding_data_treatment" CHECK ("DataTreatment" IN ('Pending','Sanitized','RestrictedStorage','NoDataMedia')),
        CONSTRAINT "FK_offboarding_equipment_notebook_custodies_CustodyId" FOREIGN KEY ("CustodyId") REFERENCES sga.notebook_custodies ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_offboarding_equipment_notebooks_NotebookId" FOREIGN KEY ("NotebookId") REFERENCES sga.notebooks ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_offboarding_equipment_offboarding_checklists_ChecklistId" FOREIGN KEY ("ChecklistId") REFERENCES sga.offboarding_checklists ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_offboarding_equipment_users_OwnerUserId" FOREIGN KEY ("OwnerUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE TABLE sga.offboarding_exceptions (
        "Id" uuid NOT NULL,
        "EquipmentId" uuid NOT NULL,
        "Kind" character varying(30) NOT NULL,
        "RequestedBy" uuid NOT NULL,
        "Reason" character varying(1000) NOT NULL,
        "State" character varying(30) NOT NULL,
        "DecidedBy" uuid,
        "DecidedAt" timestamp with time zone,
        "Decision" character varying(1000) NOT NULL,
        "FollowUpOn" date,
        "FollowUpOwnerId" uuid,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_offboarding_exceptions" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_offboarding_exception_followup" CHECK ("State" <> 'Approved' OR ("FollowUpOn" IS NOT NULL AND "FollowUpOwnerId" IS NOT NULL)),
        CONSTRAINT "CK_offboarding_exception_kind" CHECK ("Kind" IN ('Return','SignedReturn')),
        CONSTRAINT "CK_offboarding_exception_separation" CHECK ("DecidedBy" IS NULL OR "DecidedBy" <> "RequestedBy"),
        CONSTRAINT "CK_offboarding_exception_state" CHECK ("State" IN ('Requested','Approved','Rejected','Withdrawn')),
        CONSTRAINT "FK_offboarding_exceptions_offboarding_equipment_EquipmentId" FOREIGN KEY ("EquipmentId") REFERENCES sga.offboarding_equipment ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_offboarding_exceptions_users_FollowUpOwnerId" FOREIGN KEY ("FollowUpOwnerId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE INDEX "IX_notebook_custodies_ReturnSourceTicketId" ON sga.notebook_custodies ("ReturnSourceTicketId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE INDEX "IX_offboarding_checklists_EmployeeDepartmentId" ON sga.offboarding_checklists ("EmployeeDepartmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE UNIQUE INDEX "IX_offboarding_checklists_EmployeeId" ON sga.offboarding_checklists ("EmployeeId") WHERE "State" = 'Open';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE INDEX "IX_offboarding_checklists_PrivacyOwnerId_PrivacyReviewOn" ON sga.offboarding_checklists ("PrivacyOwnerId", "PrivacyReviewOn");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE INDEX "IX_offboarding_checklists_PrivacyPolicyVersionId" ON sga.offboarding_checklists ("PrivacyPolicyVersionId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE UNIQUE INDEX "IX_offboarding_checklists_Reference" ON sga.offboarding_checklists ("Reference");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE UNIQUE INDEX "IX_offboarding_checklists_TicketId" ON sga.offboarding_checklists ("TicketId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE UNIQUE INDEX "IX_offboarding_equipment_ChecklistId_CustodyId" ON sga.offboarding_equipment ("ChecklistId", "CustodyId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE INDEX "IX_offboarding_equipment_CustodyId" ON sga.offboarding_equipment ("CustodyId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE INDEX "IX_offboarding_equipment_NotebookId" ON sga.offboarding_equipment ("NotebookId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE INDEX "IX_offboarding_equipment_OwnerUserId_DueOn" ON sga.offboarding_equipment ("OwnerUserId", "DueOn");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE UNIQUE INDEX "IX_offboarding_exceptions_EquipmentId_Kind" ON sga.offboarding_exceptions ("EquipmentId", "Kind") WHERE "State" = 'Requested';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    CREATE INDEX "IX_offboarding_exceptions_FollowUpOwnerId" ON sga.offboarding_exceptions ("FollowUpOwnerId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    ALTER TABLE sga.notebook_custodies ADD CONSTRAINT "FK_notebook_custodies_service_tickets_ReturnSourceTicketId" FOREIGN KEY ("ReturnSourceTicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261024235729_AddOffboardingChecklists', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE TABLE sga.compliance_controls (
        "Id" uuid NOT NULL,
        "DepartmentId" uuid NOT NULL,
        "OwnerUserId" uuid NOT NULL,
        "ReviewerUserId" uuid NOT NULL,
        "Code" character varying(30) NOT NULL,
        "Title" character varying(180) NOT NULL,
        "Objective" character varying(4000) NOT NULL,
        "Category" character varying(20) NOT NULL,
        "Frequency" character varying(20) NOT NULL,
        "Archived" boolean NOT NULL,
        "Cycle" integer NOT NULL,
        "NextReviewOn" date,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_compliance_controls" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_control_category" CHECK ("Category" IN ('Access','People','Assets','Policies')),
        CONSTRAINT "CK_control_cycle" CHECK ("Cycle" > 0),
        CONSTRAINT "CK_control_frequency" CHECK ("Frequency" IN ('Monthly','Quarterly','Semiannual','Annual','AdHoc')),
        CONSTRAINT "CK_control_people" CHECK ("OwnerUserId" <> "ReviewerUserId"),
        CONSTRAINT "FK_compliance_controls_departments_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES sga.departments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_compliance_controls_users_OwnerUserId" FOREIGN KEY ("OwnerUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_compliance_controls_users_ReviewerUserId" FOREIGN KEY ("ReviewerUserId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE TABLE sga.control_assessments (
        "Id" uuid NOT NULL,
        "ControlId" uuid NOT NULL,
        "Cycle" integer NOT NULL,
        "DueOn" date NOT NULL,
        "State" character varying(30) NOT NULL,
        "Result" character varying(30) NOT NULL,
        "Rationale" character varying(4000) NOT NULL,
        "ReviewReason" character varying(4000) NOT NULL,
        "ProofJson" text NOT NULL,
        "SubmittedBy" uuid,
        "SubmittedAt" timestamp with time zone,
        "ReviewedBy" uuid,
        "ReviewedAt" timestamp with time zone,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_control_assessments" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_assessment_result" CHECK ("Result" IN ('Pending','Met','Partial','NotMet','NotApplicable')),
        CONSTRAINT "CK_assessment_separation" CHECK ("ReviewedBy" IS NULL OR "SubmittedBy" <> "ReviewedBy"),
        CONSTRAINT "CK_assessment_state" CHECK ("State" IN ('Draft','PendingReview','Approved')),
        CONSTRAINT "FK_control_assessments_compliance_controls_ControlId" FOREIGN KEY ("ControlId") REFERENCES sga.compliance_controls ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_control_assessments_users_ReviewedBy" FOREIGN KEY ("ReviewedBy") REFERENCES sga.users ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_control_assessments_users_SubmittedBy" FOREIGN KEY ("SubmittedBy") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE TABLE sga.control_entries (
        "Id" uuid NOT NULL,
        "ControlId" uuid NOT NULL,
        "AssessmentId" uuid NOT NULL,
        "Action" character varying(40) NOT NULL,
        "Reason" character varying(4000) NOT NULL,
        "ProofJson" text NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_control_entries" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_control_entries_compliance_controls_ControlId" FOREIGN KEY ("ControlId") REFERENCES sga.compliance_controls ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_control_entries_control_assessments_AssessmentId" FOREIGN KEY ("AssessmentId") REFERENCES sga.control_assessments ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE TABLE sga.control_evidence (
        "Id" uuid NOT NULL,
        "Removed" boolean NOT NULL,
        "AssessmentId" uuid NOT NULL,
        "Kind" character varying(30) NOT NULL,
        "TargetId" uuid NOT NULL,
        "Reason" character varying(2000) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_control_evidence" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_control_evidence_kind" CHECK ("Kind" IN ('Ticket','ReviewCampaign','NotebookTerm','PolicyVersion')),
        CONSTRAINT "FK_control_evidence_control_assessments_AssessmentId" FOREIGN KEY ("AssessmentId") REFERENCES sga.control_assessments ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE UNIQUE INDEX "IX_compliance_controls_Code" ON sga.compliance_controls ("Code");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE INDEX "IX_compliance_controls_DepartmentId_Archived" ON sga.compliance_controls ("DepartmentId", "Archived");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE INDEX "IX_compliance_controls_OwnerUserId" ON sga.compliance_controls ("OwnerUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE INDEX "IX_compliance_controls_ReviewerUserId" ON sga.compliance_controls ("ReviewerUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE UNIQUE INDEX "IX_control_assessments_ControlId_Cycle" ON sga.control_assessments ("ControlId", "Cycle");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE INDEX "IX_control_assessments_ReviewedBy" ON sga.control_assessments ("ReviewedBy");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE INDEX "IX_control_assessments_SubmittedBy" ON sga.control_assessments ("SubmittedBy");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE INDEX "IX_control_entries_AssessmentId" ON sga.control_entries ("AssessmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE INDEX "IX_control_entries_ControlId_CreatedAt" ON sga.control_entries ("ControlId", "CreatedAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    CREATE UNIQUE INDEX "IX_control_evidence_AssessmentId_Kind_TargetId" ON sga.control_evidence ("AssessmentId", "Kind", "TargetId") WHERE "Removed" = FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261025010354_AddComplianceControlMatrix', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025111733_AddControlFindings') THEN
    CREATE TABLE sga.control_findings (
        "Id" uuid NOT NULL,
        "ControlId" uuid NOT NULL,
        "AssessmentId" uuid NOT NULL,
        "ProblemId" uuid NOT NULL,
        "SourceResult" character varying(30) NOT NULL,
        "SourceProofHash" character varying(64) NOT NULL,
        "Expected" character varying(1800) NOT NULL,
        "Observed" character varying(1800) NOT NULL,
        "DueOn" date NOT NULL,
        "ReassessmentId" uuid,
        "ReassessmentProblemCycle" integer,
        "LinkedBy" uuid,
        "LinkedAt" timestamp with time zone,
        "FollowUpReason" character varying(4000) NOT NULL,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_control_findings" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_finding_followup" CHECK (("ReassessmentId" IS NULL AND "ReassessmentProblemCycle" IS NULL AND "LinkedBy" IS NULL AND "LinkedAt" IS NULL) OR ("ReassessmentId" IS NOT NULL AND "ReassessmentProblemCycle" IS NOT NULL AND "ReassessmentProblemCycle" > 0 AND "LinkedBy" IS NOT NULL AND "LinkedAt" IS NOT NULL)),
        CONSTRAINT "CK_finding_source" CHECK ("SourceResult" IN ('Partial','NotMet')),
        CONSTRAINT "FK_control_findings_compliance_controls_ControlId" FOREIGN KEY ("ControlId") REFERENCES sga.compliance_controls ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_control_findings_control_assessments_AssessmentId" FOREIGN KEY ("AssessmentId") REFERENCES sga.control_assessments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_control_findings_control_assessments_ReassessmentId" FOREIGN KEY ("ReassessmentId") REFERENCES sga.control_assessments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_control_findings_problem_records_ProblemId" FOREIGN KEY ("ProblemId") REFERENCES sga.problem_records ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_control_findings_users_LinkedBy" FOREIGN KEY ("LinkedBy") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025111733_AddControlFindings') THEN
    CREATE UNIQUE INDEX "IX_control_findings_AssessmentId" ON sga.control_findings ("AssessmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025111733_AddControlFindings') THEN
    CREATE INDEX "IX_control_findings_ControlId_DueOn" ON sga.control_findings ("ControlId", "DueOn");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025111733_AddControlFindings') THEN
    CREATE INDEX "IX_control_findings_LinkedBy" ON sga.control_findings ("LinkedBy");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025111733_AddControlFindings') THEN
    CREATE UNIQUE INDEX "IX_control_findings_ProblemId" ON sga.control_findings ("ProblemId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025111733_AddControlFindings') THEN
    CREATE INDEX "IX_control_findings_ReassessmentId" ON sga.control_findings ("ReassessmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025111733_AddControlFindings') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261025111733_AddControlFindings', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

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

START TRANSACTION;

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

START TRANSACTION;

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

