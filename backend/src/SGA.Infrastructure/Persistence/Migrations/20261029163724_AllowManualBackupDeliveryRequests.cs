using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AllowManualBackupDeliveryRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "SourceId",
                schema: "sga",
                table: "database_backup_deliveries",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<string>(
                name: "DatabaseName",
                schema: "sga",
                table: "database_backup_deliveries",
                type: "character varying(180)",
                maxLength: 180,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ServerName",
                schema: "sga",
                table: "database_backup_deliveries",
                type: "character varying(253)",
                maxLength: 253,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SystemName",
                schema: "sga",
                table: "database_backup_deliveries",
                type: "character varying(180)",
                maxLength: 180,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DatabaseName",
                schema: "sga",
                table: "database_backup_deliveries");

            migrationBuilder.DropColumn(
                name: "ServerName",
                schema: "sga",
                table: "database_backup_deliveries");

            migrationBuilder.DropColumn(
                name: "SystemName",
                schema: "sga",
                table: "database_backup_deliveries");

            migrationBuilder.AlterColumn<Guid>(
                name: "SourceId",
                schema: "sga",
                table: "database_backup_deliveries",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);
        }
    }
}
