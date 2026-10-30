using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSoftwareCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "software_catalog",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Publisher = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    NormalizedName = table.Column<string>(type: "character varying(360)", maxLength: 360, nullable: false),
                    NormalizedPublisher = table.Column<string>(type: "character varying(360)", maxLength: 360, nullable: false),
                    Versions = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Purpose = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Licensing = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    OfficialUrl = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Conditions = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    EvidenceUrl = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    ResponsibleUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReviewOn = table.Column<DateOnly>(type: "date", nullable: false),
                    State = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DecisionReason = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    EvaluatedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    EvaluatorName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    EvaluatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_software_catalog", x => x.Id);
                    table.CheckConstraint("CK_software_catalog_decision", "\"State\" = 'UnderReview' OR (\"EvaluatedAt\" IS NOT NULL AND \"EvaluatedByUserId\" IS NOT NULL AND length(\"DecisionReason\") > 0)");
                    table.CheckConstraint("CK_software_catalog_state", "\"State\" IN ('Approved','UnderReview','Prohibited')");
                    table.ForeignKey(
                        name: "FK_software_catalog_users_EvaluatedByUserId",
                        column: x => x.EvaluatedByUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_software_catalog_users_ResponsibleUserId",
                        column: x => x.ResponsibleUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "software_catalog_history",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SoftwareId = table.Column<Guid>(type: "uuid", nullable: false),
                    Action = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Reason = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    BeforeJson = table.Column<string>(type: "text", nullable: false),
                    AfterJson = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_software_catalog_history", x => x.Id);
                    table.ForeignKey(
                        name: "FK_software_catalog_history_software_catalog_SoftwareId",
                        column: x => x.SoftwareId,
                        principalSchema: "sga",
                        principalTable: "software_catalog",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_software_catalog_EvaluatedByUserId",
                schema: "sga",
                table: "software_catalog",
                column: "EvaluatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_software_catalog_NormalizedName_NormalizedPublisher",
                schema: "sga",
                table: "software_catalog",
                columns: new[] { "NormalizedName", "NormalizedPublisher" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_software_catalog_ResponsibleUserId",
                schema: "sga",
                table: "software_catalog",
                column: "ResponsibleUserId");

            migrationBuilder.CreateIndex(
                name: "IX_software_catalog_State_ReviewOn",
                schema: "sga",
                table: "software_catalog",
                columns: new[] { "State", "ReviewOn" });

            migrationBuilder.CreateIndex(
                name: "IX_software_catalog_history_SoftwareId_CreatedAt",
                schema: "sga",
                table: "software_catalog_history",
                columns: new[] { "SoftwareId", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "software_catalog_history",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "software_catalog",
                schema: "sga");
        }
    }
}
