using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBackupManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Backups",
                schema: "sga",
                table: "auth_module_access",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "backup_targets",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Name = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Product = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Customer = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Environment = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Kind = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Criticality = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_backup_targets", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "backup_routines",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TargetId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Frequency = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    RunAtMinutes = table.Column<int>(type: "integer", nullable: false),
                    Weekday = table.Column<int>(type: "integer", nullable: false),
                    DayOfMonth = table.Column<int>(type: "integer", nullable: false),
                    MonthOfYear = table.Column<int>(type: "integer", nullable: false),
                    StartOn = table.Column<DateOnly>(type: "date", nullable: false),
                    GraceMinutes = table.Column<int>(type: "integer", nullable: false),
                    RetentionDays = table.Column<int>(type: "integer", nullable: false),
                    RpoMinutes = table.Column<int>(type: "integer", nullable: false),
                    RtoMinutes = table.Column<int>(type: "integer", nullable: false),
                    RestoreIntervalDays = table.Column<int>(type: "integer", nullable: false),
                    StorageLocation = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Encryption = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Protection = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ControlsEvidence = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    PolicyReference = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_backup_routines", x => x.Id);
                    table.CheckConstraint("CK_backup_routine_frequency", "\"Frequency\" IN ('Daily','Weekly','Monthly','Yearly')");
                    table.CheckConstraint("CK_backup_routine_limits", "\"RunAtMinutes\" BETWEEN 0 AND 1439 AND \"Weekday\" BETWEEN 0 AND 6 AND \"DayOfMonth\" BETWEEN 1 AND 31 AND \"MonthOfYear\" BETWEEN 1 AND 12 AND \"GraceMinutes\" BETWEEN 0 AND 10080 AND \"RetentionDays\" BETWEEN 1 AND 36500 AND \"RpoMinutes\" BETWEEN 1 AND 525600 AND \"RtoMinutes\" BETWEEN 1 AND 525600 AND \"RestoreIntervalDays\" BETWEEN 1 AND 3660");
                    table.ForeignKey(
                        name: "FK_backup_routines_backup_targets_TargetId",
                        column: x => x.TargetId,
                        principalSchema: "sga",
                        principalTable: "backup_targets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_backup_routines_users_OwnerUserId",
                        column: x => x.OwnerUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "backup_runs",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RoutineId = table.Column<Guid>(type: "uuid", nullable: false),
                    ScheduledFor = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    StartedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EndedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    RecoveryPointAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Outcome = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    SizeBytes = table.Column<long>(type: "bigint", nullable: true),
                    Evidence = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Voided = table.Column<bool>(type: "boolean", nullable: false),
                    VoidReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    FollowUp = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    PolicySnapshotJson = table.Column<string>(type: "text", nullable: false),
                    RetainUntil = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_backup_runs", x => x.Id);
                    table.CheckConstraint("CK_backup_run_dates", "\"EndedAt\" >= \"StartedAt\" AND \"RetainUntil\" >= \"EndedAt\" AND (\"RecoveryPointAt\" IS NULL OR \"RecoveryPointAt\" <= \"EndedAt\")");
                    table.CheckConstraint("CK_backup_run_outcome", "\"Outcome\" IN ('Success','Warning','Failed') AND (\"SizeBytes\" IS NULL OR \"SizeBytes\" >= 0)");
                    table.CheckConstraint("CK_backup_run_success", "\"Outcome\" <> 'Success' OR (\"RecoveryPointAt\" IS NOT NULL AND \"SizeBytes\" IS NOT NULL AND \"SizeBytes\" > 0)");
                    table.ForeignKey(
                        name: "FK_backup_runs_backup_routines_RoutineId",
                        column: x => x.RoutineId,
                        principalSchema: "sga",
                        principalTable: "backup_routines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "backup_restore_tests",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RoutineId = table.Column<Guid>(type: "uuid", nullable: false),
                    RunId = table.Column<Guid>(type: "uuid", nullable: false),
                    StartedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EndedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Outcome = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    IntegrityVerified = table.Column<bool>(type: "boolean", nullable: false),
                    RtoMinutesSnapshot = table.Column<int>(type: "integer", nullable: false),
                    Evidence = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Voided = table.Column<bool>(type: "boolean", nullable: false),
                    VoidReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    FollowUp = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_backup_restore_tests", x => x.Id);
                    table.CheckConstraint("CK_backup_restore_dates", "\"EndedAt\" >= \"StartedAt\" AND \"RtoMinutesSnapshot\" > 0");
                    table.CheckConstraint("CK_backup_restore_outcome", "\"Outcome\" IN ('Success','Failed') AND (\"Outcome\" <> 'Success' OR \"IntegrityVerified\")");
                    table.ForeignKey(
                        name: "FK_backup_restore_tests_backup_routines_RoutineId",
                        column: x => x.RoutineId,
                        principalSchema: "sga",
                        principalTable: "backup_routines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_backup_restore_tests_backup_runs_RunId",
                        column: x => x.RunId,
                        principalSchema: "sga",
                        principalTable: "backup_runs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_backup_restore_tests_RoutineId_EndedAt",
                schema: "sga",
                table: "backup_restore_tests",
                columns: new[] { "RoutineId", "EndedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_backup_restore_tests_RunId_StartedAt_EndedAt",
                schema: "sga",
                table: "backup_restore_tests",
                columns: new[] { "RunId", "StartedAt", "EndedAt" },
                unique: true,
                filter: "\"Voided\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_backup_routines_OwnerUserId",
                schema: "sga",
                table: "backup_routines",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_backup_routines_TargetId_Active",
                schema: "sga",
                table: "backup_routines",
                columns: new[] { "TargetId", "Active" });

            migrationBuilder.CreateIndex(
                name: "IX_backup_routines_TargetId_Name",
                schema: "sga",
                table: "backup_routines",
                columns: new[] { "TargetId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_backup_runs_EndedAt",
                schema: "sga",
                table: "backup_runs",
                column: "EndedAt");

            migrationBuilder.CreateIndex(
                name: "IX_backup_runs_RoutineId_ScheduledFor_StartedAt_EndedAt",
                schema: "sga",
                table: "backup_runs",
                columns: new[] { "RoutineId", "ScheduledFor", "StartedAt", "EndedAt" },
                unique: true,
                filter: "\"Voided\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_backup_targets_Code",
                schema: "sga",
                table: "backup_targets",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "backup_restore_tests",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "backup_runs",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "backup_routines",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "backup_targets",
                schema: "sga");

            migrationBuilder.DropColumn(
                name: "Backups",
                schema: "sga",
                table: "auth_module_access");
        }
    }
}
