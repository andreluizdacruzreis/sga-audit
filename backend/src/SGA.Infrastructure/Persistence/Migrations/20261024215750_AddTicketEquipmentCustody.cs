using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTicketEquipmentCustody : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EquipmentType",
                schema: "sga",
                table: "notebooks",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "Notebook");

            migrationBuilder.AddColumn<string>(
                name: "Location",
                schema: "sga",
                table: "notebooks",
                type: "character varying(180)",
                maxLength: 180,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EquipmentLocation",
                schema: "sga",
                table: "notebook_custodies",
                type: "character varying(180)",
                maxLength: 180,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EquipmentType",
                schema: "sga",
                table: "notebook_custodies",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "Notebook");

            migrationBuilder.AddColumn<Guid>(
                name: "SourceTicketId",
                schema: "sga",
                table: "notebook_custodies",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ticket_equipment_allocations",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TicketId = table.Column<Guid>(type: "uuid", nullable: false),
                    NotebookId = table.Column<Guid>(type: "uuid", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uuid", nullable: false),
                    EmployeeName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    EmployeeEmail = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    AssetTag = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    SerialNumber = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    EquipmentType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Model = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    State = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CustodyId = table.Column<Guid>(type: "uuid", nullable: true),
                    DeliveredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    DecisionReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticket_equipment_allocations", x => x.Id);
                    table.CheckConstraint("CK_ticket_equipment_delivery", "(\"State\" = 'Delivered' AND \"CustodyId\" IS NOT NULL AND \"DeliveredAt\" IS NOT NULL) OR (\"State\" <> 'Delivered' AND \"CustodyId\" IS NULL AND \"DeliveredAt\" IS NULL)");
                    table.CheckConstraint("CK_ticket_equipment_state", "\"State\" IN ('Reserved','Delivered','Cancelled')");
                    table.ForeignKey(
                        name: "FK_ticket_equipment_allocations_notebook_custodies_CustodyId",
                        column: x => x.CustodyId,
                        principalSchema: "sga",
                        principalTable: "notebook_custodies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ticket_equipment_allocations_notebooks_NotebookId",
                        column: x => x.NotebookId,
                        principalSchema: "sga",
                        principalTable: "notebooks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ticket_equipment_allocations_service_tickets_TicketId",
                        column: x => x.TicketId,
                        principalSchema: "sga",
                        principalTable: "service_tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ticket_equipment_allocations_users_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_notebook_custodies_SourceTicketId",
                schema: "sga",
                table: "notebook_custodies",
                column: "SourceTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_equipment_allocations_CustodyId",
                schema: "sga",
                table: "ticket_equipment_allocations",
                column: "CustodyId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ticket_equipment_allocations_EmployeeId_CreatedAt",
                schema: "sga",
                table: "ticket_equipment_allocations",
                columns: new[] { "EmployeeId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ticket_equipment_allocations_NotebookId",
                schema: "sga",
                table: "ticket_equipment_allocations",
                column: "NotebookId",
                unique: true,
                filter: "\"State\" = 'Reserved'");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_equipment_allocations_TicketId_State",
                schema: "sga",
                table: "ticket_equipment_allocations",
                columns: new[] { "TicketId", "State" });

            migrationBuilder.AddForeignKey(
                name: "FK_notebook_custodies_service_tickets_SourceTicketId",
                schema: "sga",
                table: "notebook_custodies",
                column: "SourceTicketId",
                principalSchema: "sga",
                principalTable: "service_tickets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_notebook_custodies_service_tickets_SourceTicketId",
                schema: "sga",
                table: "notebook_custodies");

            migrationBuilder.DropTable(
                name: "ticket_equipment_allocations",
                schema: "sga");

            migrationBuilder.DropIndex(
                name: "IX_notebook_custodies_SourceTicketId",
                schema: "sga",
                table: "notebook_custodies");

            migrationBuilder.DropColumn(
                name: "EquipmentType",
                schema: "sga",
                table: "notebooks");

            migrationBuilder.DropColumn(
                name: "Location",
                schema: "sga",
                table: "notebooks");

            migrationBuilder.DropColumn(
                name: "EquipmentLocation",
                schema: "sga",
                table: "notebook_custodies");

            migrationBuilder.DropColumn(
                name: "EquipmentType",
                schema: "sga",
                table: "notebook_custodies");

            migrationBuilder.DropColumn(
                name: "SourceTicketId",
                schema: "sga",
                table: "notebook_custodies");
        }
    }
}
