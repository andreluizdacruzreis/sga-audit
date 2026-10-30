using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddIncidentManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Incidents",
                schema: "sga",
                table: "auth_module_access",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "security_incidents",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Category = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Severity = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    AffectedScope = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    AssetId = table.Column<Guid>(type: "uuid", nullable: true),
                    AffectedUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    DocumentVersionId = table.Column<Guid>(type: "uuid", nullable: true),
                    OccurredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ReportedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ResponseDueAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ResolutionDueAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ConfidentialityAffected = table.Column<bool>(type: "boolean", nullable: false),
                    IntegrityAffected = table.Column<bool>(type: "boolean", nullable: false),
                    AvailabilityAffected = table.Column<bool>(type: "boolean", nullable: false),
                    PersonalDataInvolved = table.Column<bool>(type: "boolean", nullable: false),
                    NotificationAssessment = table.Column<string>(type: "character varying(3000)", maxLength: 3000, nullable: false),
                    State = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    FirstResponseAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ResolvedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ClosedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    RootCause = table.Column<string>(type: "character varying(3000)", maxLength: 3000, nullable: false),
                    CorrectiveActions = table.Column<string>(type: "character varying(3000)", maxLength: 3000, nullable: false),
                    LessonsLearned = table.Column<string>(type: "character varying(3000)", maxLength: 3000, nullable: false),
                    ResolutionEvidence = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    ReopenCount = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_security_incidents", x => x.Id);
                    table.CheckConstraint("CK_incidents_category", "\"Category\" IN ('UnauthorizedAccess','Malware','DataLeak','ServiceOutage','Phishing','LostDevice','BackupFailure','Other')");
                    table.CheckConstraint("CK_incidents_dates", "\"OccurredAt\" <= \"ReportedAt\" AND \"ResponseDueAt\" >= \"ReportedAt\" AND \"ResolutionDueAt\" >= \"ResponseDueAt\" AND \"ReopenCount\" >= 0");
                    table.CheckConstraint("CK_incidents_severity", "\"Severity\" IN ('Low','Medium','High','Critical')");
                    table.CheckConstraint("CK_incidents_state", "\"State\" IN ('New','Triage','Contained','Recovering','Resolved','Closed')");
                    table.ForeignKey(
                        name: "FK_security_incidents_assets_AssetId",
                        column: x => x.AssetId,
                        principalSchema: "sga",
                        principalTable: "assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_security_incidents_governance_document_versions_DocumentVer~",
                        column: x => x.DocumentVersionId,
                        principalSchema: "sga",
                        principalTable: "governance_document_versions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_security_incidents_users_AffectedUserId",
                        column: x => x.AffectedUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_security_incidents_users_OwnerUserId",
                        column: x => x.OwnerUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "incident_evidence",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IncidentId = table.Column<Guid>(type: "uuid", nullable: false),
                    FileName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    OriginalFileName = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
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
                    table.PrimaryKey("PK_incident_evidence", x => x.Id);
                    table.CheckConstraint("CK_incident_evidence_media", "\"MediaType\" IN ('application/pdf','image/png','image/jpeg','text/plain','text/csv')");
                    table.CheckConstraint("CK_incident_evidence_size", "\"Size\" > 0 AND \"Size\" <= 10485760 AND octet_length(\"Content\") = \"Size\"");
                    table.ForeignKey(
                        name: "FK_incident_evidence_security_incidents_IncidentId",
                        column: x => x.IncidentId,
                        principalSchema: "sga",
                        principalTable: "security_incidents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "incident_timeline",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IncidentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FromState = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ToState = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    SnapshotJson = table.Column<string>(type: "jsonb", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_incident_timeline", x => x.Id);
                    table.ForeignKey(
                        name: "FK_incident_timeline_security_incidents_IncidentId",
                        column: x => x.IncidentId,
                        principalSchema: "sga",
                        principalTable: "security_incidents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_incident_evidence_IncidentId_Sha256",
                schema: "sga",
                table: "incident_evidence",
                columns: new[] { "IncidentId", "Sha256" },
                unique: true,
                filter: "\"Voided\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_incident_timeline_IncidentId_CreatedAt",
                schema: "sga",
                table: "incident_timeline",
                columns: new[] { "IncidentId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_security_incidents_AffectedUserId",
                schema: "sga",
                table: "security_incidents",
                column: "AffectedUserId");

            migrationBuilder.CreateIndex(
                name: "IX_security_incidents_AssetId",
                schema: "sga",
                table: "security_incidents",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_security_incidents_Code",
                schema: "sga",
                table: "security_incidents",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_security_incidents_DocumentVersionId",
                schema: "sga",
                table: "security_incidents",
                column: "DocumentVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_security_incidents_OwnerUserId",
                schema: "sga",
                table: "security_incidents",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_security_incidents_ReportedAt",
                schema: "sga",
                table: "security_incidents",
                column: "ReportedAt");

            migrationBuilder.CreateIndex(
                name: "IX_security_incidents_State_ResolutionDueAt",
                schema: "sga",
                table: "security_incidents",
                columns: new[] { "State", "ResolutionDueAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "incident_evidence",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "incident_timeline",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "security_incidents",
                schema: "sga");

            migrationBuilder.DropColumn(
                name: "Incidents",
                schema: "sga",
                table: "auth_module_access");
        }
    }
}
