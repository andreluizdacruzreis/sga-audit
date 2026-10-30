using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTicketAccessOnboarding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AccessOnboarding",
                schema: "sga",
                table: "ticket_categories",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "LicenseCapacity",
                schema: "sga",
                table: "assets",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ticket_access_plans",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TicketId = table.Column<Guid>(type: "uuid", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uuid", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    State = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ApprovedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ApprovedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ProvisionedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    DecisionReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticket_access_plans", x => x.Id);
                    table.CheckConstraint("CK_access_plan_state", "\"State\" IN ('PendingApproval','Approved','Rejected','Cancelled','Provisioned')");
                    table.ForeignKey(
                        name: "FK_ticket_access_plans_departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "sga",
                        principalTable: "departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ticket_access_plans_service_tickets_TicketId",
                        column: x => x.TicketId,
                        principalSchema: "sga",
                        principalTable: "service_tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ticket_access_plans_users_ApprovedBy",
                        column: x => x.ApprovedBy,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ticket_access_plans_users_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ticket_access_items",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PlanId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccessRequestId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserAccessId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticket_access_items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ticket_access_items_access_requests_AccessRequestId",
                        column: x => x.AccessRequestId,
                        principalSchema: "sga",
                        principalTable: "access_requests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ticket_access_items_ticket_access_plans_PlanId",
                        column: x => x.PlanId,
                        principalSchema: "sga",
                        principalTable: "ticket_access_plans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ticket_access_items_user_accesses_UserAccessId",
                        column: x => x.UserAccessId,
                        principalSchema: "sga",
                        principalTable: "user_accesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_ticket_category_access",
                schema: "sga",
                table: "ticket_categories",
                sql: "NOT \"AccessOnboarding\" OR (\"DepartmentId\" IS NOT NULL AND \"HrAction\" = 'None' AND NOT \"CreatesIncident\")");

            migrationBuilder.AddCheckConstraint(
                name: "CK_asset_license_capacity",
                schema: "sga",
                table: "assets",
                sql: "\"LicenseCapacity\" IS NULL OR \"LicenseCapacity\" >= 0");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_access_items_AccessRequestId",
                schema: "sga",
                table: "ticket_access_items",
                column: "AccessRequestId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ticket_access_items_PlanId",
                schema: "sga",
                table: "ticket_access_items",
                column: "PlanId");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_access_items_UserAccessId",
                schema: "sga",
                table: "ticket_access_items",
                column: "UserAccessId");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_access_plans_ApprovedBy",
                schema: "sga",
                table: "ticket_access_plans",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_access_plans_DepartmentId_State",
                schema: "sga",
                table: "ticket_access_plans",
                columns: new[] { "DepartmentId", "State" });

            migrationBuilder.CreateIndex(
                name: "IX_ticket_access_plans_EmployeeId",
                schema: "sga",
                table: "ticket_access_plans",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_access_plans_TicketId",
                schema: "sga",
                table: "ticket_access_plans",
                column: "TicketId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ticket_access_items",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "ticket_access_plans",
                schema: "sga");

            migrationBuilder.DropCheckConstraint(
                name: "CK_ticket_category_access",
                schema: "sga",
                table: "ticket_categories");

            migrationBuilder.DropCheckConstraint(
                name: "CK_asset_license_capacity",
                schema: "sga",
                table: "assets");

            migrationBuilder.DropColumn(
                name: "AccessOnboarding",
                schema: "sga",
                table: "ticket_categories");

            migrationBuilder.DropColumn(
                name: "LicenseCapacity",
                schema: "sga",
                table: "assets");
        }
    }
}
