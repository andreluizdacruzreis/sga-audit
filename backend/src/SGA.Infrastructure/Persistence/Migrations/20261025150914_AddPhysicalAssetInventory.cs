using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPhysicalAssetInventory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "asset_inventory_campaigns",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReviewerUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    Location = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    DueOn = table.Column<DateOnly>(type: "date", nullable: false),
                    State = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Conclusion = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    ClosedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_asset_inventory_campaigns", x => x.Id);
                    table.CheckConstraint("CK_inventory_campaign_people", "\"OwnerUserId\" <> \"ReviewerUserId\"");
                    table.CheckConstraint("CK_inventory_campaign_state", "\"State\" IN ('Open','Completed','Cancelled')");
                    table.ForeignKey(
                        name: "FK_asset_inventory_campaigns_departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "sga",
                        principalTable: "departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_asset_inventory_campaigns_users_OwnerUserId",
                        column: x => x.OwnerUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_asset_inventory_campaigns_users_ReviewerUserId",
                        column: x => x.ReviewerUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "asset_inventory_items",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CampaignId = table.Column<Guid>(type: "uuid", nullable: false),
                    NotebookId = table.Column<Guid>(type: "uuid", nullable: true),
                    ReferenceRevision = table.Column<Guid>(type: "uuid", nullable: true),
                    ReferenceAssetTag = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    ReferenceSerial = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ReferenceType = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ReferenceLocation = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    ReferenceHolderId = table.Column<Guid>(type: "uuid", nullable: true),
                    ReferenceHolderName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ReferenceStatus = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ReferenceCustodyId = table.Column<Guid>(type: "uuid", nullable: true),
                    State = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Finding = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Found = table.Column<bool>(type: "boolean", nullable: true),
                    ObservedLocation = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    ObservedHolderId = table.Column<Guid>(type: "uuid", nullable: true),
                    ObservedHolderName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Condition = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Observation = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    CheckedOn = table.Column<DateOnly>(type: "date", nullable: true),
                    CapturedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CapturedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CaptureAssetRevision = table.Column<Guid>(type: "uuid", nullable: true),
                    Plan = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Action = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ExecutionEvidence = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    ExecutedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    RegisteredAssetId = table.Column<Guid>(type: "uuid", nullable: true),
                    ReviewedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ReviewedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ReviewedAssetRevision = table.Column<Guid>(type: "uuid", nullable: true),
                    Decision = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_asset_inventory_items", x => x.Id);
                    table.CheckConstraint("CK_inventory_item_independent", "\"State\" <> 'Completed' OR (\"ReviewedBy\" IS NOT NULL AND \"CapturedBy\" IS NOT NULL AND \"ReviewedBy\" <> \"CapturedBy\" AND (\"ExecutedBy\" IS NULL OR \"ReviewedBy\" <> \"ExecutedBy\"))");
                    table.CheckConstraint("CK_inventory_item_state", "\"State\" IN ('AwaitingCapture','PendingReview','TreatmentApproved','PendingValidation','Completed')");
                    table.ForeignKey(
                        name: "FK_asset_inventory_items_asset_inventory_campaigns_CampaignId",
                        column: x => x.CampaignId,
                        principalSchema: "sga",
                        principalTable: "asset_inventory_campaigns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_asset_inventory_items_notebook_custodies_ReferenceCustodyId",
                        column: x => x.ReferenceCustodyId,
                        principalSchema: "sga",
                        principalTable: "notebook_custodies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_asset_inventory_items_notebooks_NotebookId",
                        column: x => x.NotebookId,
                        principalSchema: "sga",
                        principalTable: "notebooks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_asset_inventory_items_notebooks_RegisteredAssetId",
                        column: x => x.RegisteredAssetId,
                        principalSchema: "sga",
                        principalTable: "notebooks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_asset_inventory_items_users_CapturedBy",
                        column: x => x.CapturedBy,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_asset_inventory_items_users_ExecutedBy",
                        column: x => x.ExecutedBy,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_asset_inventory_items_users_ObservedHolderId",
                        column: x => x.ObservedHolderId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_asset_inventory_items_users_ReferenceHolderId",
                        column: x => x.ReferenceHolderId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_asset_inventory_items_users_ReviewedBy",
                        column: x => x.ReviewedBy,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "asset_inventory_photos",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    MediaType = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Content = table.Column<byte[]>(type: "bytea", nullable: false),
                    Sha256 = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_asset_inventory_photos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_asset_inventory_photos_asset_inventory_items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "sga",
                        principalTable: "asset_inventory_items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_asset_inventory_campaigns_DepartmentId",
                schema: "sga",
                table: "asset_inventory_campaigns",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_asset_inventory_campaigns_OwnerUserId",
                schema: "sga",
                table: "asset_inventory_campaigns",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_asset_inventory_campaigns_ReviewerUserId",
                schema: "sga",
                table: "asset_inventory_campaigns",
                column: "ReviewerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_asset_inventory_campaigns_State_DueOn",
                schema: "sga",
                table: "asset_inventory_campaigns",
                columns: new[] { "State", "DueOn" });

            migrationBuilder.CreateIndex(
                name: "IX_asset_inventory_items_CampaignId_NotebookId",
                schema: "sga",
                table: "asset_inventory_items",
                columns: new[] { "CampaignId", "NotebookId" },
                unique: true,
                filter: "\"NotebookId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_asset_inventory_items_CampaignId_ReferenceAssetTag",
                schema: "sga",
                table: "asset_inventory_items",
                columns: new[] { "CampaignId", "ReferenceAssetTag" },
                unique: true,
                filter: "\"ReferenceAssetTag\" <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_asset_inventory_items_CampaignId_ReferenceSerial",
                schema: "sga",
                table: "asset_inventory_items",
                columns: new[] { "CampaignId", "ReferenceSerial" },
                unique: true,
                filter: "\"ReferenceSerial\" <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_asset_inventory_items_CampaignId_State",
                schema: "sga",
                table: "asset_inventory_items",
                columns: new[] { "CampaignId", "State" });

            migrationBuilder.CreateIndex(
                name: "IX_asset_inventory_items_CapturedBy",
                schema: "sga",
                table: "asset_inventory_items",
                column: "CapturedBy");

            migrationBuilder.CreateIndex(
                name: "IX_asset_inventory_items_ExecutedBy",
                schema: "sga",
                table: "asset_inventory_items",
                column: "ExecutedBy");

            migrationBuilder.CreateIndex(
                name: "IX_asset_inventory_items_NotebookId",
                schema: "sga",
                table: "asset_inventory_items",
                column: "NotebookId");

            migrationBuilder.CreateIndex(
                name: "IX_asset_inventory_items_ObservedHolderId",
                schema: "sga",
                table: "asset_inventory_items",
                column: "ObservedHolderId");

            migrationBuilder.CreateIndex(
                name: "IX_asset_inventory_items_ReferenceCustodyId",
                schema: "sga",
                table: "asset_inventory_items",
                column: "ReferenceCustodyId");

            migrationBuilder.CreateIndex(
                name: "IX_asset_inventory_items_ReferenceHolderId",
                schema: "sga",
                table: "asset_inventory_items",
                column: "ReferenceHolderId");

            migrationBuilder.CreateIndex(
                name: "IX_asset_inventory_items_RegisteredAssetId",
                schema: "sga",
                table: "asset_inventory_items",
                column: "RegisteredAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_asset_inventory_items_ReviewedBy",
                schema: "sga",
                table: "asset_inventory_items",
                column: "ReviewedBy");

            migrationBuilder.CreateIndex(
                name: "IX_asset_inventory_photos_ItemId",
                schema: "sga",
                table: "asset_inventory_photos",
                column: "ItemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "asset_inventory_photos",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "asset_inventory_items",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "asset_inventory_campaigns",
                schema: "sga");
        }
    }
}
