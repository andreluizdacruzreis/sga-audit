using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBackupManagedAssetLink : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ManagedAssetId",
                schema: "sga",
                table: "backup_targets",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_backup_targets_ManagedAssetId",
                schema: "sga",
                table: "backup_targets",
                column: "ManagedAssetId");

            migrationBuilder.AddForeignKey(
                name: "FK_backup_targets_assets_ManagedAssetId",
                schema: "sga",
                table: "backup_targets",
                column: "ManagedAssetId",
                principalSchema: "sga",
                principalTable: "assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_backup_targets_assets_ManagedAssetId",
                schema: "sga",
                table: "backup_targets");

            migrationBuilder.DropIndex(
                name: "IX_backup_targets_ManagedAssetId",
                schema: "sga",
                table: "backup_targets");

            migrationBuilder.DropColumn(
                name: "ManagedAssetId",
                schema: "sga",
                table: "backup_targets");
        }
    }
}
