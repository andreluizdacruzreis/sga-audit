using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDatabaseBackupCredentials : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DatabaseName",
                schema: "sga",
                table: "database_backup_sources",
                type: "character varying(63)",
                maxLength: 63,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EncryptedConnection",
                schema: "sga",
                table: "database_backup_sources",
                type: "character varying(30000)",
                maxLength: 30000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Port",
                schema: "sga",
                table: "database_backup_sources",
                type: "integer",
                nullable: false,
                defaultValue: 5432);

            migrationBuilder.AddColumn<string>(
                name: "Server",
                schema: "sga",
                table: "database_backup_sources",
                type: "character varying(253)",
                maxLength: 253,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Username",
                schema: "sga",
                table: "database_backup_sources",
                type: "character varying(254)",
                maxLength: 254,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DatabaseName",
                schema: "sga",
                table: "database_backup_sources");

            migrationBuilder.DropColumn(
                name: "EncryptedConnection",
                schema: "sga",
                table: "database_backup_sources");

            migrationBuilder.DropColumn(
                name: "Port",
                schema: "sga",
                table: "database_backup_sources");

            migrationBuilder.DropColumn(
                name: "Server",
                schema: "sga",
                table: "database_backup_sources");

            migrationBuilder.DropColumn(
                name: "Username",
                schema: "sga",
                table: "database_backup_sources");
        }
    }
}
