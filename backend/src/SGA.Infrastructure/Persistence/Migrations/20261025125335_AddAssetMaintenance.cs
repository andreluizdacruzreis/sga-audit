using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAssetMaintenance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "PurchaseCost",
                schema: "sga",
                table: "notebooks",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PurchaseReference",
                schema: "sga",
                table: "notebooks",
                type: "character varying(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateOnly>(
                name: "PurchasedOn",
                schema: "sga",
                table: "notebooks",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Supplier",
                schema: "sga",
                table: "notebooks",
                type: "character varying(180)",
                maxLength: 180,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateOnly>(
                name: "WarrantyUntil",
                schema: "sga",
                table: "notebooks",
                type: "date",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "asset_maintenances",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NotebookId = table.Column<Guid>(type: "uuid", nullable: false),
                    TicketId = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    StartedOn = table.Column<DateOnly>(type: "date", nullable: false),
                    ExpectedOn = table.Column<DateOnly>(type: "date", nullable: false),
                    Defect = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    State = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Diagnosis = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    Provider = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    WorkPerformed = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    Evidence = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Cost = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    ServicedOn = table.Column<DateOnly>(type: "date", nullable: true),
                    SubmittedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ReviewedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ReviewedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Inspection = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    LastReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_asset_maintenances", x => x.Id);
                    table.CheckConstraint("CK_asset_maintenance_cost", "\"Cost\" >= 0");
                    table.CheckConstraint("CK_asset_maintenance_dates", "\"ExpectedOn\" >= \"StartedOn\" AND (\"ServicedOn\" IS NULL OR \"ServicedOn\" >= \"StartedOn\")");
                    table.CheckConstraint("CK_asset_maintenance_reviewer", "\"State\" <> 'Completed' OR (\"ReviewedBy\" IS NOT NULL AND \"SubmittedBy\" IS NOT NULL AND \"ReviewedBy\" <> \"OwnerUserId\" AND \"ReviewedBy\" <> \"SubmittedBy\" AND \"ReviewedAt\" IS NOT NULL)");
                    table.CheckConstraint("CK_asset_maintenance_state", "\"State\" IN ('InProgress','AwaitingInspection','Completed','Cancelled')");
                    table.ForeignKey(
                        name: "FK_asset_maintenances_notebooks_NotebookId",
                        column: x => x.NotebookId,
                        principalSchema: "sga",
                        principalTable: "notebooks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_asset_maintenances_service_tickets_TicketId",
                        column: x => x.TicketId,
                        principalSchema: "sga",
                        principalTable: "service_tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_asset_maintenances_users_OwnerUserId",
                        column: x => x.OwnerUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_asset_maintenances_users_ReviewedBy",
                        column: x => x.ReviewedBy,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_asset_maintenances_users_SubmittedBy",
                        column: x => x.SubmittedBy,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_notebook_acquisition",
                schema: "sga",
                table: "notebooks",
                sql: "(\"PurchaseCost\" IS NULL OR \"PurchaseCost\" >= 0) AND (\"PurchasedOn\" IS NULL OR \"WarrantyUntil\" IS NULL OR \"WarrantyUntil\" >= \"PurchasedOn\")");

            migrationBuilder.CreateIndex(
                name: "IX_asset_maintenances_NotebookId",
                schema: "sga",
                table: "asset_maintenances",
                column: "NotebookId",
                unique: true,
                filter: "\"State\" IN ('InProgress','AwaitingInspection')");

            migrationBuilder.CreateIndex(
                name: "IX_asset_maintenances_OwnerUserId",
                schema: "sga",
                table: "asset_maintenances",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_asset_maintenances_ReviewedBy",
                schema: "sga",
                table: "asset_maintenances",
                column: "ReviewedBy");

            migrationBuilder.CreateIndex(
                name: "IX_asset_maintenances_State_ExpectedOn",
                schema: "sga",
                table: "asset_maintenances",
                columns: new[] { "State", "ExpectedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_asset_maintenances_SubmittedBy",
                schema: "sga",
                table: "asset_maintenances",
                column: "SubmittedBy");

            migrationBuilder.CreateIndex(
                name: "IX_asset_maintenances_TicketId",
                schema: "sga",
                table: "asset_maintenances",
                column: "TicketId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "asset_maintenances",
                schema: "sga");

            migrationBuilder.DropCheckConstraint(
                name: "CK_notebook_acquisition",
                schema: "sga",
                table: "notebooks");

            migrationBuilder.DropColumn(
                name: "PurchaseCost",
                schema: "sga",
                table: "notebooks");

            migrationBuilder.DropColumn(
                name: "PurchaseReference",
                schema: "sga",
                table: "notebooks");

            migrationBuilder.DropColumn(
                name: "PurchasedOn",
                schema: "sga",
                table: "notebooks");

            migrationBuilder.DropColumn(
                name: "Supplier",
                schema: "sga",
                table: "notebooks");

            migrationBuilder.DropColumn(
                name: "WarrantyUntil",
                schema: "sga",
                table: "notebooks");
        }
    }
}
