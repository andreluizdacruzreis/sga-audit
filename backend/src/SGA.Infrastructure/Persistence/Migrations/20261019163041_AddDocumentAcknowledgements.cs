using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDocumentAcknowledgements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "document_audiences",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    DueDays = table.Column<int>(type: "integer", nullable: false),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_document_audiences", x => x.Id);
                    table.CheckConstraint("CK_document_audience_days", "\"DueDays\" BETWEEN 1 AND 365");
                    table.ForeignKey(
                        name: "FK_document_audiences_governance_documents_DocumentId",
                        column: x => x.DocumentId,
                        principalSchema: "sga",
                        principalTable: "governance_documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_document_audiences_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "document_acknowledgements",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AudienceId = table.Column<Guid>(type: "uuid", nullable: false),
                    VersionId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    UserEmail = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    DueOn = table.Column<DateOnly>(type: "date", nullable: false),
                    State = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    ViewedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    AcknowledgedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Statement = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    ClosureReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_document_acknowledgements", x => x.Id);
                    table.CheckConstraint("CK_document_ack_confirmation", "(\"State\" = 'Acknowledged' AND \"AcknowledgedAt\" IS NOT NULL AND \"ViewedAt\" IS NOT NULL AND length(\"Statement\") > 0) OR (\"State\" <> 'Acknowledged' AND \"AcknowledgedAt\" IS NULL)");
                    table.CheckConstraint("CK_document_ack_state", "\"State\" IN ('Pending','Acknowledged','Cancelled','Superseded')");
                    table.ForeignKey(
                        name: "FK_document_acknowledgements_document_audiences_AudienceId",
                        column: x => x.AudienceId,
                        principalSchema: "sga",
                        principalTable: "document_audiences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_document_acknowledgements_governance_document_versions_Vers~",
                        column: x => x.VersionId,
                        principalSchema: "sga",
                        principalTable: "governance_document_versions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_document_acknowledgements_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_document_acknowledgements_AudienceId",
                schema: "sga",
                table: "document_acknowledgements",
                column: "AudienceId");

            migrationBuilder.CreateIndex(
                name: "IX_document_acknowledgements_UserId_State_DueOn",
                schema: "sga",
                table: "document_acknowledgements",
                columns: new[] { "UserId", "State", "DueOn" });

            migrationBuilder.CreateIndex(
                name: "IX_document_acknowledgements_VersionId_UserId",
                schema: "sga",
                table: "document_acknowledgements",
                columns: new[] { "VersionId", "UserId" },
                unique: true,
                filter: "\"State\" IN ('Pending','Acknowledged')");

            migrationBuilder.CreateIndex(
                name: "IX_document_audiences_DocumentId_UserId",
                schema: "sga",
                table: "document_audiences",
                columns: new[] { "DocumentId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_document_audiences_UserId",
                schema: "sga",
                table: "document_audiences",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "document_acknowledgements",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "document_audiences",
                schema: "sga");
        }
    }
}
