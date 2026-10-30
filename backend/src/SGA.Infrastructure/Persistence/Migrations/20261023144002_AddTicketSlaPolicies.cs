using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTicketSlaPolicies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "FirstRespondedAt",
                schema: "sga",
                table: "service_tickets",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "FirstResponseDueAt",
                schema: "sga",
                table: "service_tickets",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "FirstResponseTracked",
                schema: "sga",
                table: "service_tickets",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Impact",
                schema: "sga",
                table: "service_tickets",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "SlaAppliedAt",
                schema: "sga",
                table: "service_tickets",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SlaPolicyId",
                schema: "sga",
                table: "service_tickets",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SlaPolicyName",
                schema: "sga",
                table: "service_tickets",
                type: "character varying(120)",
                maxLength: 120,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "SlaPolicyRevision",
                schema: "sga",
                table: "service_tickets",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SlaResolutionMinutes",
                schema: "sga",
                table: "service_tickets",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SlaResponseMinutes",
                schema: "sga",
                table: "service_tickets",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Urgency",
                schema: "sga",
                table: "service_tickets",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "ticket_sla_policies",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ScopeKey = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    CategoryId = table.Column<Guid>(type: "uuid", nullable: true),
                    Priority = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ResponseMinutes = table.Column<int>(type: "integer", nullable: false),
                    ResolutionMinutes = table.Column<int>(type: "integer", nullable: false),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticket_sla_policies", x => x.Id);
                    table.CheckConstraint("CK_sla_minutes", "\"ResponseMinutes\" BETWEEN 1 AND 525600 AND \"ResolutionMinutes\" BETWEEN \"ResponseMinutes\" AND 525600");
                    table.CheckConstraint("CK_sla_priority", "\"Priority\" IN ('Low','Normal','High','Critical')");
                    table.CheckConstraint("CK_sla_scope", "NOT (\"DepartmentId\" IS NOT NULL AND \"CategoryId\" IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_ticket_sla_policies_departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "sga",
                        principalTable: "departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ticket_sla_policies_ticket_categories_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "sga",
                        principalTable: "ticket_categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            // Valores iniciais configuráveis. Nenhuma alteração nos prazos dos chamados existentes.
            migrationBuilder.InsertData(schema: "sga", table: "ticket_sla_policies",
                columns: new[] { "Id", "Name", "ScopeKey", "Priority", "ResponseMinutes", "ResolutionMinutes", "Active", "Revision", "CreatedAt", "CreatedBy" },
                values: new object[] { new Guid("66661111-0000-4000-8000-000000000001"), "SGA geral · Baixa", "global", "Low", 1440, 7200, true, new Guid("66662222-0000-4000-8000-000000000001"), new DateTimeOffset(2026,10,23,0,0,0,TimeSpan.Zero), "migration" });
            migrationBuilder.InsertData(schema: "sga", table: "ticket_sla_policies",
                columns: new[] { "Id", "Name", "ScopeKey", "Priority", "ResponseMinutes", "ResolutionMinutes", "Active", "Revision", "CreatedAt", "CreatedBy" },
                values: new object[] { new Guid("66661111-0000-4000-8000-000000000002"), "SGA geral · Normal", "global", "Normal", 480, 4320, true, new Guid("66662222-0000-4000-8000-000000000002"), new DateTimeOffset(2026,10,23,0,0,0,TimeSpan.Zero), "migration" });
            migrationBuilder.InsertData(schema: "sga", table: "ticket_sla_policies",
                columns: new[] { "Id", "Name", "ScopeKey", "Priority", "ResponseMinutes", "ResolutionMinutes", "Active", "Revision", "CreatedAt", "CreatedBy" },
                values: new object[] { new Guid("66661111-0000-4000-8000-000000000003"), "SGA geral · Alta", "global", "High", 120, 1440, true, new Guid("66662222-0000-4000-8000-000000000003"), new DateTimeOffset(2026,10,23,0,0,0,TimeSpan.Zero), "migration" });
            migrationBuilder.InsertData(schema: "sga", table: "ticket_sla_policies",
                columns: new[] { "Id", "Name", "ScopeKey", "Priority", "ResponseMinutes", "ResolutionMinutes", "Active", "Revision", "CreatedAt", "CreatedBy" },
                values: new object[] { new Guid("66661111-0000-4000-8000-000000000004"), "SGA geral · Crítica", "global", "Critical", 30, 240, true, new Guid("66662222-0000-4000-8000-000000000004"), new DateTimeOffset(2026,10,23,0,0,0,TimeSpan.Zero), "migration" });

            migrationBuilder.CreateIndex(
                name: "IX_service_tickets_SlaPolicyId",
                schema: "sga",
                table: "service_tickets",
                column: "SlaPolicyId");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_sla_policies_CategoryId",
                schema: "sga",
                table: "ticket_sla_policies",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_sla_policies_DepartmentId",
                schema: "sga",
                table: "ticket_sla_policies",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_sla_policies_ScopeKey_Priority",
                schema: "sga",
                table: "ticket_sla_policies",
                columns: new[] { "ScopeKey", "Priority" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_service_tickets_ticket_sla_policies_SlaPolicyId",
                schema: "sga",
                table: "service_tickets",
                column: "SlaPolicyId",
                principalSchema: "sga",
                principalTable: "ticket_sla_policies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_service_tickets_ticket_sla_policies_SlaPolicyId",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropTable(
                name: "ticket_sla_policies",
                schema: "sga");

            migrationBuilder.DropIndex(
                name: "IX_service_tickets_SlaPolicyId",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "FirstRespondedAt",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "FirstResponseDueAt",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "FirstResponseTracked",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "Impact",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "SlaAppliedAt",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "SlaPolicyId",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "SlaPolicyName",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "SlaPolicyRevision",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "SlaResolutionMinutes",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "SlaResponseMinutes",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "Urgency",
                schema: "sga",
                table: "service_tickets");
        }
    }
}
