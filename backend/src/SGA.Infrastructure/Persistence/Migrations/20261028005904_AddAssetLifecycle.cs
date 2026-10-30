using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAssetLifecycle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "asset_lifecycle_events",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AssetId = table.Column<Guid>(type: "uuid", nullable: false),
                    FromStage = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ToStage = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Reason = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    EvidenceReference = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    ActorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    OccurredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_asset_lifecycle_events", x => x.Id);
                    table.CheckConstraint("CK_asset_lifecycle_not_equal", "\"FromStage\" <> \"ToStage\"");
                    table.ForeignKey(
                        name: "FK_asset_lifecycle_events_notebooks_AssetId",
                        column: x => x.AssetId,
                        principalSchema: "sga",
                        principalTable: "notebooks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_asset_lifecycle_events_users_ActorUserId",
                        column: x => x.ActorUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "asset_lifecycle_states",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AssetId = table.Column<Guid>(type: "uuid", nullable: false),
                    Stage = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_asset_lifecycle_states", x => x.Id);
                    table.CheckConstraint("CK_asset_lifecycle_stage", "\"Stage\" IN ('Registered','Available','InUse','Maintenance','Retired','Disposed')");
                    table.ForeignKey(
                        name: "FK_asset_lifecycle_states_notebooks_AssetId",
                        column: x => x.AssetId,
                        principalSchema: "sga",
                        principalTable: "notebooks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_asset_lifecycle_events_ActorUserId",
                schema: "sga",
                table: "asset_lifecycle_events",
                column: "ActorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_asset_lifecycle_events_AssetId_CreatedAt",
                schema: "sga",
                table: "asset_lifecycle_events",
                columns: new[] { "AssetId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_asset_lifecycle_states_AssetId",
                schema: "sga",
                table: "asset_lifecycle_states",
                column: "AssetId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "asset_lifecycle_events",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "asset_lifecycle_states",
                schema: "sga");
        }
    }
}
