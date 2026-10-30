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

