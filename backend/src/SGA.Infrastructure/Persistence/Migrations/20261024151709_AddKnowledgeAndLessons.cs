using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddKnowledgeAndLessons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "knowledge_articles",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Kind = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    SourceTicketId = table.Column<Guid>(type: "uuid", nullable: true),
                    SourceIncidentId = table.Column<Guid>(type: "uuid", nullable: true),
                    State = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CurrentVersion = table.Column<int>(type: "integer", nullable: false),
                    PublishedVersion = table.Column<int>(type: "integer", nullable: true),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_knowledge_articles", x => x.Id);
                    table.CheckConstraint("CK_knowledge_kind", "\"Kind\" IN ('Article','Lesson')");
                    table.CheckConstraint("CK_knowledge_state", "\"State\" IN ('Draft','Review','Published','Archived')");
                    table.CheckConstraint("CK_knowledge_versions", "\"CurrentVersion\" >= 1 AND (\"PublishedVersion\" IS NULL OR \"PublishedVersion\" BETWEEN 1 AND \"CurrentVersion\")");
                    table.ForeignKey(
                        name: "FK_knowledge_articles_departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "sga",
                        principalTable: "departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_knowledge_articles_security_incidents_SourceIncidentId",
                        column: x => x.SourceIncidentId,
                        principalSchema: "sga",
                        principalTable: "security_incidents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_knowledge_articles_service_tickets_SourceTicketId",
                        column: x => x.SourceTicketId,
                        principalSchema: "sga",
                        principalTable: "service_tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "knowledge_versions",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ArticleId = table.Column<Guid>(type: "uuid", nullable: false),
                    Number = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Problem = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: false),
                    Cause = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    Solution = table.Column<string>(type: "character varying(12000)", maxLength: 12000, nullable: false),
                    Keywords = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    CategoryId = table.Column<Guid>(type: "uuid", nullable: true),
                    Audience = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ActionPlan = table.Column<string>(type: "character varying(6000)", maxLength: 6000, nullable: false),
                    VerificationPlan = table.Column<string>(type: "character varying(3000)", maxLength: 3000, nullable: false),
                    PrivacyStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    PrivacyAssessment = table.Column<string>(type: "character varying(3000)", maxLength: 3000, nullable: false),
                    ActionOwnerId = table.Column<Guid>(type: "uuid", nullable: true),
                    ActionDueDate = table.Column<DateOnly>(type: "date", nullable: true),
                    ActionStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    VerificationEvidence = table.Column<string>(type: "character varying(3000)", maxLength: 3000, nullable: false),
                    PublishedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    PublishedBy = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_knowledge_versions", x => x.Id);
                    table.CheckConstraint("CK_knowledge_action", "\"ActionStatus\" IN ('Pending','InProgress','Completed')");
                    table.CheckConstraint("CK_knowledge_audience", "\"Audience\" IN ('Internal','Department','Company')");
                    table.CheckConstraint("CK_knowledge_privacy", "\"PrivacyStatus\" IN ('NotAssessed','No','Yes')");
                    table.ForeignKey(
                        name: "FK_knowledge_versions_knowledge_articles_ArticleId",
                        column: x => x.ArticleId,
                        principalSchema: "sga",
                        principalTable: "knowledge_articles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_knowledge_versions_ticket_categories_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "sga",
                        principalTable: "ticket_categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_knowledge_versions_users_ActionOwnerId",
                        column: x => x.ActionOwnerId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ticket_knowledge_links",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TicketId = table.Column<Guid>(type: "uuid", nullable: false),
                    VersionId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticket_knowledge_links", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ticket_knowledge_links_knowledge_versions_VersionId",
                        column: x => x.VersionId,
                        principalSchema: "sga",
                        principalTable: "knowledge_versions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ticket_knowledge_links_service_tickets_TicketId",
                        column: x => x.TicketId,
                        principalSchema: "sga",
                        principalTable: "service_tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_knowledge_articles_Code",
                schema: "sga",
                table: "knowledge_articles",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_knowledge_articles_DepartmentId",
                schema: "sga",
                table: "knowledge_articles",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_knowledge_articles_SourceIncidentId",
                schema: "sga",
                table: "knowledge_articles",
                column: "SourceIncidentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_knowledge_articles_SourceTicketId",
                schema: "sga",
                table: "knowledge_articles",
                column: "SourceTicketId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_knowledge_versions_ActionOwnerId",
                schema: "sga",
                table: "knowledge_versions",
                column: "ActionOwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_knowledge_versions_ArticleId_Number",
                schema: "sga",
                table: "knowledge_versions",
                columns: new[] { "ArticleId", "Number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_knowledge_versions_CategoryId",
                schema: "sga",
                table: "knowledge_versions",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_knowledge_links_TicketId_VersionId",
                schema: "sga",
                table: "ticket_knowledge_links",
                columns: new[] { "TicketId", "VersionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ticket_knowledge_links_VersionId",
                schema: "sga",
                table: "ticket_knowledge_links",
                column: "VersionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ticket_knowledge_links",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "knowledge_versions",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "knowledge_articles",
                schema: "sga");
        }
    }
}
