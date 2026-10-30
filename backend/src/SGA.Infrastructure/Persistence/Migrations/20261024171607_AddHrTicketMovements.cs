using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddHrTicketMovements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSuspended",
                schema: "sga",
                table: "user_accesses",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "HrAction",
                schema: "sga",
                table: "ticket_categories",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "None");

            migrationBuilder.CreateTable(
                name: "ticket_hr_movements",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TicketId = table.Column<Guid>(type: "uuid", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uuid", nullable: false),
                    EmployeeName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    EmployeeEmail = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    Action = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    EffectiveDate = table.Column<DateOnly>(type: "date", nullable: false),
                    LeaveEndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    State = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    AppliedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    AppliedBy = table.Column<string>(type: "text", nullable: true),
                    AffectedAccessCount = table.Column<int>(type: "integer", nullable: false),
                    CancelledRequestCount = table.Column<int>(type: "integer", nullable: false),
                    CancellationReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticket_hr_movements", x => x.Id);
                    table.CheckConstraint("CK_hr_action", "\"Action\" IN ('Offboarding','Leave')");
                    table.CheckConstraint("CK_hr_period", "\"LeaveEndDate\" IS NULL OR (\"Action\"='Leave' AND \"LeaveEndDate\" >= \"EffectiveDate\")");
                    table.CheckConstraint("CK_hr_state", "\"State\" IN ('Pending','Applied','Cancelled')");
                    table.ForeignKey(
                        name: "FK_ticket_hr_movements_service_tickets_TicketId",
                        column: x => x.TicketId,
                        principalSchema: "sga",
                        principalTable: "service_tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ticket_hr_movements_users_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_ticket_category_hr",
                schema: "sga",
                table: "ticket_categories",
                sql: "\"HrAction\" IN ('None','Offboarding','Leave') AND (\"HrAction\" = 'None' OR (\"DepartmentId\" IS NOT NULL AND NOT \"CreatesIncident\"))");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_hr_movements_EmployeeId",
                schema: "sga",
                table: "ticket_hr_movements",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_hr_movements_State_EffectiveDate",
                schema: "sga",
                table: "ticket_hr_movements",
                columns: new[] { "State", "EffectiveDate" });

            migrationBuilder.CreateIndex(
                name: "IX_ticket_hr_movements_TicketId",
                schema: "sga",
                table: "ticket_hr_movements",
                column: "TicketId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ticket_hr_movements",
                schema: "sga");

            migrationBuilder.DropCheckConstraint(
                name: "CK_ticket_category_hr",
                schema: "sga",
                table: "ticket_categories");

            migrationBuilder.DropColumn(
                name: "IsSuspended",
                schema: "sga",
                table: "user_accesses");

            migrationBuilder.DropColumn(
                name: "HrAction",
                schema: "sga",
                table: "ticket_categories");
        }
    }
}
