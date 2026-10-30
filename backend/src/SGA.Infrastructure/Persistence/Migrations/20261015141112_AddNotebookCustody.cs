using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddNotebookCustody : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "notebooks",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AssetTag = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    SerialNumber = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Manufacturer = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Model = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Hostname = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notebooks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "notebook_custodies",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NotebookId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    UserEmail = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    DeliveredOn = table.Column<DateOnly>(type: "date", nullable: false),
                    ExpectedReturnOn = table.Column<DateOnly>(type: "date", nullable: true),
                    ReturnedOn = table.Column<DateOnly>(type: "date", nullable: true),
                    DeliveryCondition = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Accessories = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    DeliveryNotes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    ReturnCondition = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ReturnedAccessories = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ReturnNotes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notebook_custodies", x => x.Id);
                    table.CheckConstraint("CK_notebook_custody_expected_date", "\"ExpectedReturnOn\" IS NULL OR \"ExpectedReturnOn\" >= \"DeliveredOn\"");
                    table.CheckConstraint("CK_notebook_custody_return_date", "\"ReturnedOn\" IS NULL OR \"ReturnedOn\" >= \"DeliveredOn\"");
                    table.ForeignKey(
                        name: "FK_notebook_custodies_notebooks_NotebookId",
                        column: x => x.NotebookId,
                        principalSchema: "sga",
                        principalTable: "notebooks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_notebook_custodies_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_notebook_custodies_NotebookId",
                schema: "sga",
                table: "notebook_custodies",
                column: "NotebookId",
                unique: true,
                filter: "\"ReturnedOn\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_notebook_custodies_NotebookId_DeliveredOn",
                schema: "sga",
                table: "notebook_custodies",
                columns: new[] { "NotebookId", "DeliveredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_notebook_custodies_UserId_DeliveredOn",
                schema: "sga",
                table: "notebook_custodies",
                columns: new[] { "UserId", "DeliveredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_notebooks_AssetTag",
                schema: "sga",
                table: "notebooks",
                column: "AssetTag",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_notebooks_SerialNumber",
                schema: "sga",
                table: "notebooks",
                column: "SerialNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "notebook_custodies",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "notebooks",
                schema: "sga");
        }
    }
}
