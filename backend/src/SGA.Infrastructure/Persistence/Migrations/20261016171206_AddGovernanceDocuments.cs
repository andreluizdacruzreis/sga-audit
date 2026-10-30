using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddGovernanceDocuments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Documents",
                schema: "sga",
                table: "auth_module_access",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "governance_documents",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Kind = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_governance_documents", x => x.Id);
                    table.CheckConstraint("CK_governance_documents_kind", "\"Kind\" IN ('Policy','POP','Standard','Plan','Manual','WorkInstruction')");
                });

            migrationBuilder.CreateTable(
                name: "governance_document_versions",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Number = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Category = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Summary = table.Column<string>(type: "character varying(3000)", maxLength: 3000, nullable: false),
                    Classification = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ApproverUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    PolicyDocumentId = table.Column<Guid>(type: "uuid", nullable: true),
                    OfficialUrl = table.Column<string>(type: "character varying(1500)", maxLength: 1500, nullable: false),
                    EffectiveOn = table.Column<DateOnly>(type: "date", nullable: false),
                    ReviewOn = table.Column<DateOnly>(type: "date", nullable: false),
                    ChangeNotes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    State = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    SubmittedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    SubmittedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    PublishedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    PublishedBy = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    LastDecisionReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    ObsoleteAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ObsoleteReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_governance_document_versions", x => x.Id);
                    table.CheckConstraint("CK_gov_versions_approval", "\"OwnerUserId\" <> \"ApproverUserId\"");
                    table.CheckConstraint("CK_gov_versions_classification", "\"Classification\" IN ('Public','Internal','Confidential','Restricted')");
                    table.CheckConstraint("CK_gov_versions_dates", "\"ReviewOn\" >= \"EffectiveOn\" AND \"Number\" > 0");
                    table.CheckConstraint("CK_gov_versions_state", "\"State\" IN ('Draft','InReview','Published','Obsolete')");
                    table.ForeignKey(
                        name: "FK_governance_document_versions_governance_documents_DocumentId",
                        column: x => x.DocumentId,
                        principalSchema: "sga",
                        principalTable: "governance_documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_governance_document_versions_governance_documents_PolicyDoc~",
                        column: x => x.PolicyDocumentId,
                        principalSchema: "sga",
                        principalTable: "governance_documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_governance_document_versions_users_ApproverUserId",
                        column: x => x.ApproverUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_governance_document_versions_users_OwnerUserId",
                        column: x => x.OwnerUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_governance_document_versions_users_SubmittedByUserId",
                        column: x => x.SubmittedByUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "governance_document_files",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    VersionId = table.Column<Guid>(type: "uuid", nullable: false),
                    OriginalFileName = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Content = table.Column<byte[]>(type: "bytea", nullable: false),
                    Sha256 = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Size = table.Column<int>(type: "integer", nullable: false),
                    IsCurrent = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_governance_document_files", x => x.Id);
                    table.CheckConstraint("CK_gov_files_size", "\"Size\" > 0 AND \"Size\" <= 10485760 AND octet_length(\"Content\") = \"Size\"");
                    table.ForeignKey(
                        name: "FK_governance_document_files_governance_document_versions_Vers~",
                        column: x => x.VersionId,
                        principalSchema: "sga",
                        principalTable: "governance_document_versions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_governance_document_files_VersionId",
                schema: "sga",
                table: "governance_document_files",
                column: "VersionId",
                unique: true,
                filter: "\"IsCurrent\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_gov_versions_one_draft",
                schema: "sga",
                table: "governance_document_versions",
                column: "DocumentId",
                unique: true,
                filter: "\"State\" IN ('Draft','InReview')");

            migrationBuilder.CreateIndex(
                name: "IX_gov_versions_one_published",
                schema: "sga",
                table: "governance_document_versions",
                column: "DocumentId",
                unique: true,
                filter: "\"State\" = 'Published'");

            migrationBuilder.CreateIndex(
                name: "IX_governance_document_versions_ApproverUserId",
                schema: "sga",
                table: "governance_document_versions",
                column: "ApproverUserId");

            migrationBuilder.CreateIndex(
                name: "IX_governance_document_versions_DocumentId_Number",
                schema: "sga",
                table: "governance_document_versions",
                columns: new[] { "DocumentId", "Number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_governance_document_versions_OwnerUserId",
                schema: "sga",
                table: "governance_document_versions",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_governance_document_versions_PolicyDocumentId",
                schema: "sga",
                table: "governance_document_versions",
                column: "PolicyDocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_governance_document_versions_State_ReviewOn",
                schema: "sga",
                table: "governance_document_versions",
                columns: new[] { "State", "ReviewOn" });

            migrationBuilder.CreateIndex(
                name: "IX_governance_document_versions_SubmittedByUserId",
                schema: "sga",
                table: "governance_document_versions",
                column: "SubmittedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_governance_documents_Code",
                schema: "sga",
                table: "governance_documents",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "governance_document_files",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "governance_document_versions",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "governance_documents",
                schema: "sga");

            migrationBuilder.DropColumn(
                name: "Documents",
                schema: "sga",
                table: "auth_module_access");
        }
    }
}
