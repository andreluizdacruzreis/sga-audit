using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SGA.Infrastructure.Persistence.Migrations;

/// <summary>
/// Migração incremental: executar exclusivamente em banco de HOMOLOGAÇÃO após revisão/backup.
/// Nenhum SQL é executado durante build, restore ou deploy do pacote.
/// </summary>
[DbContext(typeof(SgaDbContext))]
[Migration("20261031150000_AddRopaPrivacy")]
public sealed class AddRopaPrivacy : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("CREATE SEQUENCE sga.ropa_code_sequence START WITH 1 INCREMENT BY 1;");
        migrationBuilder.AddColumn<bool>(
            name: "Privacy", schema: "sga", table: "auth_module_access",
            type: "boolean", nullable: false, defaultValue: false);
        migrationBuilder.Sql("""
            CREATE TABLE sga.ropa_activities (
                "Id" uuid NOT NULL PRIMARY KEY,
                "Code" varchar(30) NOT NULL UNIQUE,
                "Name" varchar(240) NOT NULL,
                "BusinessProcess" varchar(240) NOT NULL,
                "Purpose" varchar(3000) NOT NULL,
                "AgentRole" varchar(30) NOT NULL,
                "DepartmentId" uuid NULL REFERENCES sga.departments("Id") ON DELETE RESTRICT,
                "OwnerUserId" uuid NOT NULL REFERENCES sga.users("Id") ON DELETE RESTRICT,
                "ReviewerUserId" uuid NULL REFERENCES sga.users("Id") ON DELETE RESTRICT,
                "CompanyApplicationId" uuid NULL REFERENCES sga.company_applications("Id") ON DELETE RESTRICT,
                "ControllerName" varchar(240) NOT NULL,
                "NecessityJustification" varchar(3000) NOT NULL,
                "LegalBasis" varchar(40) NOT NULL,
                "LegalBasisJustification" varchar(3000) NOT NULL,
                "DataCategoriesJson" jsonb NOT NULL DEFAULT '[]'::jsonb,
                "SubjectCategoriesJson" jsonb NOT NULL DEFAULT '[]'::jsonb,
                "SecurityMeasuresJson" jsonb NOT NULL DEFAULT '[]'::jsonb,
                "SharingDescription" varchar(2000) NOT NULL,
                "InternationalTransfer" boolean NOT NULL,
                "TransferCountry" varchar(120) NOT NULL,
                "TransferMechanism" varchar(1000) NOT NULL,
                "IncludesMinors" boolean NOT NULL,
                "MinorsSafeguards" varchar(2000) NOT NULL,
                "RetentionRule" varchar(1000) NOT NULL,
                "DisposalMethod" varchar(1000) NOT NULL,
                "NonDigitalJustification" varchar(1000) NOT NULL,
                "Status" varchar(20) NOT NULL,
                "ApprovedVersion" integer NOT NULL,
                "Revision" uuid NOT NULL,
                "ApprovedAt" timestamptz NULL,
                "ApprovedBy" varchar(254) NULL,
                "NextReviewDueAt" timestamptz NULL,
                "RetiredAt" timestamptz NULL,
                "CreatedAt" timestamptz NOT NULL,
                "CreatedBy" varchar(254) NOT NULL,
                "UpdatedAt" timestamptz NULL,
                "UpdatedBy" varchar(254) NULL
            );
            CREATE INDEX "IX_ropa_activities_Status_DepartmentId" ON sga.ropa_activities("Status", "DepartmentId");
            CREATE INDEX "IX_ropa_activities_OwnerUserId" ON sga.ropa_activities("OwnerUserId");
            CREATE INDEX "IX_ropa_activities_ReviewerUserId" ON sga.ropa_activities("ReviewerUserId");
            CREATE INDEX "IX_ropa_activities_CompanyApplicationId" ON sga.ropa_activities("CompanyApplicationId");
            CREATE TABLE sga.ropa_history (
                "Id" uuid NOT NULL PRIMARY KEY,
                "ActivityId" uuid NOT NULL REFERENCES sga.ropa_activities("Id") ON DELETE RESTRICT,
                "ApprovedVersion" integer NOT NULL,
                "Action" varchar(30) NOT NULL,
                "Actor" varchar(254) NOT NULL,
                "Reason" varchar(1000) NOT NULL,
                "SnapshotJson" jsonb NOT NULL,
                "SnapshotSha256" varchar(64) NOT NULL,
                "CreatedAt" timestamptz NOT NULL
            );
            CREATE INDEX "IX_ropa_history_ActivityId_CreatedAt" ON sga.ropa_history("ActivityId", "CreatedAt");
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP TABLE sga.ropa_history; DROP TABLE sga.ropa_activities; DROP SEQUENCE sga.ropa_code_sequence;");
        migrationBuilder.DropColumn(name: "Privacy", schema: "sga", table: "auth_module_access");
    }
}
