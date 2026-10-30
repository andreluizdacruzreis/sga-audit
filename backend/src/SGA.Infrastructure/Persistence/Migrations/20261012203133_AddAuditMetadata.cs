using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditMetadata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CorrelationId",
                schema: "sga",
                table: "audit_events",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "sga",
                table: "audit_events",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IpAddress",
                schema: "sga",
                table: "audit_events",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Result",
                schema: "sga",
                table: "audit_events",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "SUCCESS");

            migrationBuilder.AddColumn<string>(
                name: "UserAgent",
                schema: "sga",
                table: "audit_events",
                type: "character varying(1024)",
                maxLength: 1024,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_audit_events_Action",
                schema: "sga",
                table: "audit_events",
                column: "Action");

            migrationBuilder.CreateIndex(
                name: "IX_audit_events_Actor",
                schema: "sga",
                table: "audit_events",
                column: "Actor");

            migrationBuilder.CreateIndex(
                name: "IX_audit_events_CorrelationId",
                schema: "sga",
                table: "audit_events",
                column: "CorrelationId");

            migrationBuilder.CreateIndex(
                name: "IX_audit_events_EntityType",
                schema: "sga",
                table: "audit_events",
                column: "EntityType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_audit_events_Action",
                schema: "sga",
                table: "audit_events");

            migrationBuilder.DropIndex(
                name: "IX_audit_events_Actor",
                schema: "sga",
                table: "audit_events");

            migrationBuilder.DropIndex(
                name: "IX_audit_events_CorrelationId",
                schema: "sga",
                table: "audit_events");

            migrationBuilder.DropIndex(
                name: "IX_audit_events_EntityType",
                schema: "sga",
                table: "audit_events");

            migrationBuilder.DropColumn(
                name: "CorrelationId",
                schema: "sga",
                table: "audit_events");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "sga",
                table: "audit_events");

            migrationBuilder.DropColumn(
                name: "IpAddress",
                schema: "sga",
                table: "audit_events");

            migrationBuilder.DropColumn(
                name: "Result",
                schema: "sga",
                table: "audit_events");

            migrationBuilder.DropColumn(
                name: "UserAgent",
                schema: "sga",
                table: "audit_events");
        }
    }
}
