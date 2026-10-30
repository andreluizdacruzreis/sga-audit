using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAccessReviewCampaigns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssetName",
                schema: "sga",
                table: "access_reviews",
                type: "character varying(180)",
                maxLength: 180,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "CampaignId",
                schema: "sga",
                table: "access_reviews",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "DecidedAt",
                schema: "sga",
                table: "access_reviews",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DecidedBy",
                schema: "sga",
                table: "access_reviews",
                type: "character varying(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Environment",
                schema: "sga",
                table: "access_reviews",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Justification",
                schema: "sga",
                table: "access_reviews",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProfileName",
                schema: "sga",
                table: "access_reviews",
                type: "character varying(160)",
                maxLength: 160,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "Revision",
                schema: "sga",
                table: "access_reviews",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "RevocationExecutedAt",
                schema: "sga",
                table: "access_reviews",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RevocationExecutedBy",
                schema: "sga",
                table: "access_reviews",
                type: "character varying(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Scope",
                schema: "sga",
                table: "access_reviews",
                type: "character varying(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                schema: "sga",
                table: "access_reviews",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "access_review_campaigns",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    ReviewerUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    AssetId = table.Column<Guid>(type: "uuid", nullable: true),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    CompletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_access_review_campaigns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_access_review_campaigns_assets_AssetId",
                        column: x => x.AssetId,
                        principalSchema: "sga",
                        principalTable: "assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_access_review_campaigns_departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "sga",
                        principalTable: "departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_access_review_campaigns_users_ReviewerUserId",
                        column: x => x.ReviewerUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_access_reviews_CampaignId_UserAccessId",
                schema: "sga",
                table: "access_reviews",
                columns: new[] { "CampaignId", "UserAccessId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_access_review_campaigns_AssetId",
                schema: "sga",
                table: "access_review_campaigns",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_access_review_campaigns_DepartmentId",
                schema: "sga",
                table: "access_review_campaigns",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_access_review_campaigns_ReviewerUserId_DueDate",
                schema: "sga",
                table: "access_review_campaigns",
                columns: new[] { "ReviewerUserId", "DueDate" });

            migrationBuilder.AddForeignKey(
                name: "FK_access_reviews_access_review_campaigns_CampaignId",
                schema: "sga",
                table: "access_reviews",
                column: "CampaignId",
                principalSchema: "sga",
                principalTable: "access_review_campaigns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_access_reviews_access_review_campaigns_CampaignId",
                schema: "sga",
                table: "access_reviews");

            migrationBuilder.DropTable(
                name: "access_review_campaigns",
                schema: "sga");

            migrationBuilder.DropIndex(
                name: "IX_access_reviews_CampaignId_UserAccessId",
                schema: "sga",
                table: "access_reviews");

            migrationBuilder.DropColumn(
                name: "AssetName",
                schema: "sga",
                table: "access_reviews");

            migrationBuilder.DropColumn(
                name: "CampaignId",
                schema: "sga",
                table: "access_reviews");

            migrationBuilder.DropColumn(
                name: "DecidedAt",
                schema: "sga",
                table: "access_reviews");

            migrationBuilder.DropColumn(
                name: "DecidedBy",
                schema: "sga",
                table: "access_reviews");

            migrationBuilder.DropColumn(
                name: "Environment",
                schema: "sga",
                table: "access_reviews");

            migrationBuilder.DropColumn(
                name: "Justification",
                schema: "sga",
                table: "access_reviews");

            migrationBuilder.DropColumn(
                name: "ProfileName",
                schema: "sga",
                table: "access_reviews");

            migrationBuilder.DropColumn(
                name: "Revision",
                schema: "sga",
                table: "access_reviews");

            migrationBuilder.DropColumn(
                name: "RevocationExecutedAt",
                schema: "sga",
                table: "access_reviews");

            migrationBuilder.DropColumn(
                name: "RevocationExecutedBy",
                schema: "sga",
                table: "access_reviews");

            migrationBuilder.DropColumn(
                name: "Scope",
                schema: "sga",
                table: "access_reviews");

            migrationBuilder.DropColumn(
                name: "UserName",
                schema: "sga",
                table: "access_reviews");
        }
    }
}
