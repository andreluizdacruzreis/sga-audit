using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTicketSlaAlerts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AlertsEnabled",
                schema: "sga",
                table: "ticket_sla_policies",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "EscalationMinutes",
                schema: "sga",
                table: "ticket_sla_policies",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "WarningMinutes",
                schema: "sga",
                table: "ticket_sla_policies",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "SlaAlertCycleId",
                schema: "sga",
                table: "service_tickets",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "SlaAlertsCheckedAt",
                schema: "sga",
                table: "service_tickets",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SlaAlertsEnabled",
                schema: "sga",
                table: "service_tickets",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "SlaEscalationMinutes",
                schema: "sga",
                table: "service_tickets",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SlaWarningMinutes",
                schema: "sga",
                table: "service_tickets",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ticket_sla_alerts",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TicketId = table.Column<Guid>(type: "uuid", nullable: false),
                    CycleId = table.Column<Guid>(type: "uuid", nullable: false),
                    Target = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Stage = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DueAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    RaisedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    StageReachedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    ClosedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CloseReason = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    RecipientIssues = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    CurrentRecipients = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticket_sla_alerts", x => x.Id);
                    table.CheckConstraint("CK_ticket_alert_stage", "\"Stage\" IN ('Risk','Overdue','Escalated')");
                    table.CheckConstraint("CK_ticket_alert_target", "\"Target\" IN ('Response','Resolution')");
                    table.ForeignKey(
                        name: "FK_ticket_sla_alerts_service_tickets_TicketId",
                        column: x => x.TicketId,
                        principalSchema: "sga",
                        principalTable: "service_tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ticket_sla_monitor",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LastRunAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    LastSuccessAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ResultCode = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Scanned = table.Column<int>(type: "integer", nullable: false),
                    Failed = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticket_sla_monitor", x => x.Id);
                    table.CheckConstraint("CK_ticket_monitor_single", "\"Id\" = 1");
                });

            migrationBuilder.CreateTable(
                name: "ticket_sla_deliveries",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AlertId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Stage = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    RecipientRole = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ReadAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    WithdrawnAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticket_sla_deliveries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ticket_sla_deliveries_ticket_sla_alerts_AlertId",
                        column: x => x.AlertId,
                        principalSchema: "sga",
                        principalTable: "ticket_sla_alerts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ticket_sla_deliveries_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_sla_alert_intervals",
                schema: "sga",
                table: "ticket_sla_policies",
                sql: "NOT \"AlertsEnabled\" OR (\"WarningMinutes\" BETWEEN 1 AND 525600 AND \"EscalationMinutes\" BETWEEN 1 AND 525600)");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_sla_alerts_Active_Stage",
                schema: "sga",
                table: "ticket_sla_alerts",
                columns: new[] { "Active", "Stage" });

            migrationBuilder.CreateIndex(
                name: "IX_ticket_sla_alerts_TicketId_CycleId_Target",
                schema: "sga",
                table: "ticket_sla_alerts",
                columns: new[] { "TicketId", "CycleId", "Target" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ticket_sla_deliveries_AlertId_UserId_Stage",
                schema: "sga",
                table: "ticket_sla_deliveries",
                columns: new[] { "AlertId", "UserId", "Stage" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ticket_sla_deliveries_UserId_ReadAt",
                schema: "sga",
                table: "ticket_sla_deliveries",
                columns: new[] { "UserId", "ReadAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ticket_sla_deliveries",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "ticket_sla_monitor",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "ticket_sla_alerts",
                schema: "sga");

            migrationBuilder.DropCheckConstraint(
                name: "CK_sla_alert_intervals",
                schema: "sga",
                table: "ticket_sla_policies");

            migrationBuilder.DropColumn(
                name: "AlertsEnabled",
                schema: "sga",
                table: "ticket_sla_policies");

            migrationBuilder.DropColumn(
                name: "EscalationMinutes",
                schema: "sga",
                table: "ticket_sla_policies");

            migrationBuilder.DropColumn(
                name: "WarningMinutes",
                schema: "sga",
                table: "ticket_sla_policies");

            migrationBuilder.DropColumn(
                name: "SlaAlertCycleId",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "SlaAlertsCheckedAt",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "SlaAlertsEnabled",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "SlaEscalationMinutes",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "SlaWarningMinutes",
                schema: "sga",
                table: "service_tickets");
        }
    }
}
