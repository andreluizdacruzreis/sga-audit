using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTicketSatisfaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ResolutionCycleId",
                schema: "sga",
                table: "service_tickets",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ticket_resolution_cycles",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TicketId = table.Column<Guid>(type: "uuid", nullable: false),
                    RequesterUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    AssignedUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    ResolvedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    DueAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticket_resolution_cycles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ticket_resolution_cycles_departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "sga",
                        principalTable: "departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ticket_resolution_cycles_service_tickets_TicketId",
                        column: x => x.TicketId,
                        principalSchema: "sga",
                        principalTable: "service_tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ticket_resolution_cycles_users_AssignedUserId",
                        column: x => x.AssignedUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ticket_resolution_cycles_users_RequesterUserId",
                        column: x => x.RequesterUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ticket_satisfaction_ratings",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CycleId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Score = table.Column<int>(type: "integer", nullable: false),
                    Comment = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticket_satisfaction_ratings", x => x.Id);
                    table.CheckConstraint("CK_ticket_rating_score", "\"Score\" BETWEEN 1 AND 5");
                    table.ForeignKey(
                        name: "FK_ticket_satisfaction_ratings_ticket_resolution_cycles_CycleId",
                        column: x => x.CycleId,
                        principalSchema: "sga",
                        principalTable: "ticket_resolution_cycles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ticket_satisfaction_ratings_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ticket_resolution_cycles_AssignedUserId",
                schema: "sga",
                table: "ticket_resolution_cycles",
                column: "AssignedUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_resolution_cycles_DepartmentId",
                schema: "sga",
                table: "ticket_resolution_cycles",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_resolution_cycles_RequesterUserId",
                schema: "sga",
                table: "ticket_resolution_cycles",
                column: "RequesterUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_resolution_cycles_TicketId_ResolvedAt",
                schema: "sga",
                table: "ticket_resolution_cycles",
                columns: new[] { "TicketId", "ResolvedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ticket_satisfaction_ratings_CycleId",
                schema: "sga",
                table: "ticket_satisfaction_ratings",
                column: "CycleId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ticket_satisfaction_ratings_UserId",
                schema: "sga",
                table: "ticket_satisfaction_ratings",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ticket_satisfaction_ratings",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "ticket_resolution_cycles",
                schema: "sga");

            migrationBuilder.DropColumn(
                name: "ResolutionCycleId",
                schema: "sga",
                table: "service_tickets");
        }
    }
}
