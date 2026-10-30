using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBackupEvidence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "backup_evidence",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RunId = table.Column<Guid>(type: "uuid", nullable: true),
                    RestoreTestId = table.Column<Guid>(type: "uuid", nullable: true),
                    OriginalFileName = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    FileName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    MediaType = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Content = table.Column<byte[]>(type: "bytea", nullable: false),
                    Size = table.Column<int>(type: "integer", nullable: false),
                    Sha256 = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Voided = table.Column<bool>(type: "boolean", nullable: false),
                    VoidReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_backup_evidence", x => x.Id);
                    table.CheckConstraint("CK_backup_evidence_media", "\"MediaType\" IN ('application/pdf','image/png','image/jpeg','text/plain','text/csv')");
                    table.CheckConstraint("CK_backup_evidence_parent", "(\"RunId\" IS NOT NULL AND \"RestoreTestId\" IS NULL) OR (\"RunId\" IS NULL AND \"RestoreTestId\" IS NOT NULL)");
                    table.CheckConstraint("CK_backup_evidence_size", "\"Size\" > 0 AND \"Size\" <= 10485760 AND octet_length(\"Content\") = \"Size\"");
                    table.ForeignKey(
                        name: "FK_backup_evidence_backup_restore_tests_RestoreTestId",
                        column: x => x.RestoreTestId,
                        principalSchema: "sga",
                        principalTable: "backup_restore_tests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_backup_evidence_backup_runs_RunId",
                        column: x => x.RunId,
                        principalSchema: "sga",
                        principalTable: "backup_runs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_backup_evidence_RestoreTestId_Sha256",
                schema: "sga",
                table: "backup_evidence",
                columns: new[] { "RestoreTestId", "Sha256" },
                unique: true,
                filter: "\"RestoreTestId\" IS NOT NULL AND \"Voided\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_backup_evidence_RunId_Sha256",
                schema: "sga",
                table: "backup_evidence",
                columns: new[] { "RunId", "Sha256" },
                unique: true,
                filter: "\"RunId\" IS NOT NULL AND \"Voided\" = false");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "backup_evidence",
                schema: "sga");
        }
    }
}
