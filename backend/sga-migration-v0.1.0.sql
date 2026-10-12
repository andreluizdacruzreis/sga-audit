CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;
DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'sga') THEN
        CREATE SCHEMA sga;
    END IF;
END $EF$;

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

CREATE TABLE sga.profile_permissions (
    "ProfileId" uuid NOT NULL,
    "PermissionId" uuid NOT NULL,
    CONSTRAINT "PK_profile_permissions" PRIMARY KEY ("ProfileId", "PermissionId")
);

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

CREATE UNIQUE INDEX "IX_access_profiles_AssetId_Name" ON sga.access_profiles ("AssetId", "Name");

CREATE INDEX "IX_audit_events_CreatedAt" ON sga.audit_events ("CreatedAt");

CREATE UNIQUE INDEX "IX_departments_Acronym" ON sga.departments ("Acronym");

CREATE UNIQUE INDEX "IX_job_titles_DepartmentId_Name" ON sga.job_titles ("DepartmentId", "Name");

CREATE UNIQUE INDEX "IX_permissions_AssetId_Code" ON sga.permissions ("AssetId", "Code");

CREATE INDEX "IX_user_accesses_UserId_AssetId_ProfileId_Scope_Environment" ON sga.user_accesses ("UserId", "AssetId", "ProfileId", "Scope", "Environment");

CREATE UNIQUE INDEX "IX_user_permission_exceptions_UserAccessId_PermissionId" ON sga.user_permission_exceptions ("UserAccessId", "PermissionId");

CREATE UNIQUE INDEX "IX_users_CorporateEmail" ON sga.users ("CorporateEmail");

CREATE UNIQUE INDEX "IX_users_EmployeeNumber" ON sga.users ("EmployeeNumber");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261010182821_InitialCreate', '10.0.12');

COMMIT;

