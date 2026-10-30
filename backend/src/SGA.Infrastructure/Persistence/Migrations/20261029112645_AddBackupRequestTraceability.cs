using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBackupRequestTraceability : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "database_backup_deliveries",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SourceId = table.Column<Guid>(type: "uuid", nullable: false),
                    RequesterUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    JobId = table.Column<Guid>(type: "uuid", nullable: true),
                    SourceName = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Environment = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Purpose = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    TicketReference = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    RecipientType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    RecipientName = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    RecipientContact = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    DataClassification = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Safeguards = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    State = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ApprovalReason = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    ApprovedBy = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    ApprovedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    DeliveryChannel = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DeliveryReference = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    DeliveredBy = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    DeliveredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    AccessExpiresAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    AcknowledgementEvidence = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    AcknowledgedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    RevocationEvidence = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    RevokedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_database_backup_deliveries", x => x.Id);
                    table.CheckConstraint("CK_database_backup_delivery_state", "\"State\" IN ('Requested','Approved','Rejected','Delivered','Acknowledged','Revoked')");
                    table.ForeignKey(
                        name: "FK_database_backup_deliveries_database_backup_jobs_JobId",
                        column: x => x.JobId,
                        principalSchema: "sga",
                        principalTable: "database_backup_jobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_database_backup_deliveries_database_backup_sources_SourceId",
                        column: x => x.SourceId,
                        principalSchema: "sga",
                        principalTable: "database_backup_sources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_database_backup_deliveries_users_RequesterUserId",
                        column: x => x.RequesterUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_database_backup_deliveries_CreatedAt_State",
                schema: "sga",
                table: "database_backup_deliveries",
                columns: new[] { "CreatedAt", "State" });

            migrationBuilder.CreateIndex(
                name: "IX_database_backup_deliveries_JobId",
                schema: "sga",
                table: "database_backup_deliveries",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_database_backup_deliveries_RequesterUserId",
                schema: "sga",
                table: "database_backup_deliveries",
                column: "RequesterUserId");

            migrationBuilder.CreateIndex(
                name: "IX_database_backup_deliveries_SourceId",
                schema: "sga",
                table: "database_backup_deliveries",
                column: "SourceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "database_backup_deliveries",
                schema: "sga");
        }
    }
}
