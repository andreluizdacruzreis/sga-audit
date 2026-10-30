using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDatabaseBackupDownloads : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "database_backup_sources",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Environment = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ConnectionKey = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_database_backup_sources", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "database_backup_grants",
                schema: "sga",
                columns: table => new
                {
                    SourceId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CanRequest = table.Column<bool>(type: "boolean", nullable: false),
                    CanDownload = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_database_backup_grants", x => new { x.SourceId, x.UserId });
                    table.ForeignKey(
                        name: "FK_database_backup_grants_database_backup_sources_SourceId",
                        column: x => x.SourceId,
                        principalSchema: "sga",
                        principalTable: "database_backup_sources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_database_backup_grants_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "database_backup_jobs",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SourceId = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    SourceName = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Environment = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    State = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    StartedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    FinishedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ExpiresAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    SizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    Sha256 = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    ResultCode = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_database_backup_jobs", x => x.Id);
                    table.CheckConstraint("CK_database_backup_jobs_State", "\"State\" IN ('Queued','Running','Ready','Failed','Expired')");
                    table.ForeignKey(
                        name: "FK_database_backup_jobs_database_backup_sources_SourceId",
                        column: x => x.SourceId,
                        principalSchema: "sga",
                        principalTable: "database_backup_sources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_database_backup_jobs_users_RequestedByUserId",
                        column: x => x.RequestedByUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_database_backup_grants_UserId",
                schema: "sga",
                table: "database_backup_grants",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_database_backup_jobs_RequestedByUserId",
                schema: "sga",
                table: "database_backup_jobs",
                column: "RequestedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_database_backup_jobs_SourceId",
                schema: "sga",
                table: "database_backup_jobs",
                column: "SourceId",
                unique: true,
                filter: "\"State\" IN ('Queued','Running')");

            migrationBuilder.CreateIndex(
                name: "IX_database_backup_jobs_SourceId_CreatedAt",
                schema: "sga",
                table: "database_backup_jobs",
                columns: new[] { "SourceId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_database_backup_jobs_State_CreatedAt",
                schema: "sga",
                table: "database_backup_jobs",
                columns: new[] { "State", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_database_backup_sources_Name",
                schema: "sga",
                table: "database_backup_sources",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "database_backup_grants",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "database_backup_jobs",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "database_backup_sources",
                schema: "sga");
        }
    }
}
