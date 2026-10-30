using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class LinkRestoreAuditToBackupTargets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "BackupTargetId",
                schema: "sga",
                table: "backup_restore_audit_tests",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_backup_restore_audit_tests_BackupTargetId",
                schema: "sga",
                table: "backup_restore_audit_tests",
                column: "BackupTargetId");

            migrationBuilder.AddForeignKey(
                name: "FK_backup_restore_audit_tests_backup_targets_BackupTargetId",
                schema: "sga",
                table: "backup_restore_audit_tests",
                column: "BackupTargetId",
                principalSchema: "sga",
                principalTable: "backup_targets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_backup_restore_audit_tests_backup_targets_BackupTargetId",
                schema: "sga",
                table: "backup_restore_audit_tests");

            migrationBuilder.DropIndex(
                name: "IX_backup_restore_audit_tests_BackupTargetId",
                schema: "sga",
                table: "backup_restore_audit_tests");

            migrationBuilder.DropColumn(
                name: "BackupTargetId",
                schema: "sga",
                table: "backup_restore_audit_tests");
        }
    }
}
