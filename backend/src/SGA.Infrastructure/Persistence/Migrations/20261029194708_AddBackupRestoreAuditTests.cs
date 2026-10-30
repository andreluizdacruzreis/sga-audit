using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBackupRestoreAuditTests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "backup_restore_audit_tests",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SystemName = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    CustomerName = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    DatabaseName = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Engine = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Criticality = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    SourceServer = table.Column<string>(type: "character varying(253)", maxLength: 253, nullable: false),
                    TargetEnvironment = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    TargetServer = table.Column<string>(type: "character varying(253)", maxLength: 253, nullable: false),
                    BackupReference = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    BackupTakenAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    StartedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    FinishedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    RpoTargetMinutes = table.Column<int>(type: "integer", nullable: true),
                    RtoTargetMinutes = table.Column<int>(type: "integer", nullable: true),
                    ActualRecoveryMinutes = table.Column<int>(type: "integer", nullable: true),
                    Executor = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    Validator = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    AccessCheck = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    SchemaCheck = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DataCheck = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ApplicationCheck = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Result = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    FailureDescription = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    CorrectiveAction = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    CorrectionOwner = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    CorrectionDueAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    TicketReference = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    EvidenceReference = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    RetestOfId = table.Column<Guid>(type: "uuid", nullable: true),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_backup_restore_audit_tests", x => x.Id);
                    table.CheckConstraint("CK_restore_audit_AccessCheck", "\"AccessCheck\" IN ('Pending','Passed','Failed','NotApplicable')");
                    table.CheckConstraint("CK_restore_audit_ApplicationCheck", "\"ApplicationCheck\" IN ('Pending','Passed','Failed','NotApplicable')");
                    table.CheckConstraint("CK_restore_audit_DataCheck", "\"DataCheck\" IN ('Pending','Passed','Failed','NotApplicable')");
                    table.CheckConstraint("CK_restore_audit_result", "\"Result\" IN ('Scheduled','Running','Passed','PassedWithRemarks','Failed','Inconclusive')");
                    table.CheckConstraint("CK_restore_audit_SchemaCheck", "\"SchemaCheck\" IN ('Pending','Passed','Failed','NotApplicable')");
                });

            migrationBuilder.CreateIndex(
                name: "IX_backup_restore_audit_tests_Result_CreatedAt",
                schema: "sga",
                table: "backup_restore_audit_tests",
                columns: new[] { "Result", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_backup_restore_audit_tests_RetestOfId",
                schema: "sga",
                table: "backup_restore_audit_tests",
                column: "RetestOfId");

            migrationBuilder.CreateIndex(
                name: "IX_backup_restore_audit_tests_SystemName_DatabaseName",
                schema: "sga",
                table: "backup_restore_audit_tests",
                columns: new[] { "SystemName", "DatabaseName" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "backup_restore_audit_tests",
                schema: "sga");
        }
    }
}
