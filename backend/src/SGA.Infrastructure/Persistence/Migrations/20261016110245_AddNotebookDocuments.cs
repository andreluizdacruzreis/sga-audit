using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddNotebookDocuments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "notebook_documents",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CustodyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    TermId = table.Column<Guid>(type: "uuid", nullable: true),
                    FileName = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Content = table.Column<byte[]>(type: "bytea", nullable: false),
                    Size = table.Column<int>(type: "integer", nullable: false),
                    Sha256 = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    SnapshotJson = table.Column<string>(type: "text", nullable: false),
                    Reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notebook_documents", x => x.Id);
                    table.CheckConstraint("CK_notebook_document_kind", "\"Kind\" IN ('Delivery', 'Return', 'SignedDelivery', 'SignedReturn')");
                    table.CheckConstraint("CK_notebook_document_size", "\"Size\" > 0 AND \"Size\" <= 10485760 AND octet_length(\"Content\") = \"Size\"");
                    table.CheckConstraint("CK_notebook_document_term", "(\"Kind\" IN ('Delivery','Return') AND \"TermId\" IS NULL) OR (\"Kind\" IN ('SignedDelivery','SignedReturn') AND \"TermId\" IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_notebook_documents_notebook_custodies_CustodyId",
                        column: x => x.CustodyId,
                        principalSchema: "sga",
                        principalTable: "notebook_custodies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_notebook_documents_notebook_documents_TermId",
                        column: x => x.TermId,
                        principalSchema: "sga",
                        principalTable: "notebook_documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_notebook_documents_CustodyId_Kind",
                schema: "sga",
                table: "notebook_documents",
                columns: new[] { "CustodyId", "Kind" },
                unique: true,
                filter: "\"TermId\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_notebook_documents_CustodyId_Sha256",
                schema: "sga",
                table: "notebook_documents",
                columns: new[] { "CustodyId", "Sha256" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_notebook_documents_TermId",
                schema: "sga",
                table: "notebook_documents",
                column: "TermId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "notebook_documents",
                schema: "sga");
        }
    }
}
