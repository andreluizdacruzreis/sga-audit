using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTicketBusinessCalendars : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AllowPause",
                schema: "sga",
                table: "ticket_sla_policies",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "CalendarId",
                schema: "sga",
                table: "ticket_sla_policies",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CalendarId",
                schema: "sga",
                table: "service_tickets",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CalendarName",
                schema: "sga",
                table: "service_tickets",
                type: "character varying(120)",
                maxLength: 120,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "CalendarRevision",
                schema: "sga",
                table: "service_tickets",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CalendarSnapshotJson",
                schema: "sga",
                table: "service_tickets",
                type: "character varying(20000)",
                maxLength: 20000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "SlaAllowsPause",
                schema: "sga",
                table: "service_tickets",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "SlaPauseReason",
                schema: "sga",
                table: "service_tickets",
                type: "character varying(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "SlaPausedAt",
                schema: "sga",
                table: "service_tickets",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "SlaPausedTicks",
                schema: "sga",
                table: "service_tickets",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateTable(
                name: "ticket_business_calendars",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    WeekDaysMask = table.Column<int>(type: "integer", nullable: false),
                    StartMinute = table.Column<int>(type: "integer", nullable: false),
                    EndMinute = table.Column<int>(type: "integer", nullable: false),
                    HolidaysJson = table.Column<string>(type: "character varying(16000)", maxLength: 16000, nullable: false),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticket_business_calendars", x => x.Id);
                    table.CheckConstraint("CK_ticket_calendar_window", "\"WeekDaysMask\" BETWEEN 1 AND 127 AND \"StartMinute\" BETWEEN 0 AND 1439 AND \"EndMinute\" > \"StartMinute\" AND \"EndMinute\" <= 1440");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ticket_sla_policies_CalendarId",
                schema: "sga",
                table: "ticket_sla_policies",
                column: "CalendarId");

            migrationBuilder.CreateIndex(
                name: "IX_service_tickets_CalendarId",
                schema: "sga",
                table: "service_tickets",
                column: "CalendarId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_ticket_pause",
                schema: "sga",
                table: "service_tickets",
                sql: "\"SlaPausedTicks\" >= 0 AND (\"SlaPausedAt\" IS NULL OR (\"State\" = 'Pending' AND \"SlaAllowsPause\" AND \"FirstRespondedAt\" IS NOT NULL))");

            migrationBuilder.AddForeignKey(
                name: "FK_service_tickets_ticket_business_calendars_CalendarId",
                schema: "sga",
                table: "service_tickets",
                column: "CalendarId",
                principalSchema: "sga",
                principalTable: "ticket_business_calendars",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ticket_sla_policies_ticket_business_calendars_CalendarId",
                schema: "sga",
                table: "ticket_sla_policies",
                column: "CalendarId",
                principalSchema: "sga",
                principalTable: "ticket_business_calendars",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_service_tickets_ticket_business_calendars_CalendarId",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_ticket_sla_policies_ticket_business_calendars_CalendarId",
                schema: "sga",
                table: "ticket_sla_policies");

            migrationBuilder.DropTable(
                name: "ticket_business_calendars",
                schema: "sga");

            migrationBuilder.DropIndex(
                name: "IX_ticket_sla_policies_CalendarId",
                schema: "sga",
                table: "ticket_sla_policies");

            migrationBuilder.DropIndex(
                name: "IX_service_tickets_CalendarId",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropCheckConstraint(
                name: "CK_ticket_pause",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "AllowPause",
                schema: "sga",
                table: "ticket_sla_policies");

            migrationBuilder.DropColumn(
                name: "CalendarId",
                schema: "sga",
                table: "ticket_sla_policies");

            migrationBuilder.DropColumn(
                name: "CalendarId",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "CalendarName",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "CalendarRevision",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "CalendarSnapshotJson",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "SlaAllowsPause",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "SlaPauseReason",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "SlaPausedAt",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "SlaPausedTicks",
                schema: "sga",
                table: "service_tickets");
        }
    }
}
