using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddChangeManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Changes",
                schema: "sga",
                table: "auth_module_access",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "change_requests",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    RequesterUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    SourceTicketId = table.Column<Guid>(type: "uuid", nullable: true),
                    Code = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Title = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Category = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    BusinessReason = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    AffectedScope = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Environment = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    AssetId = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ApproverUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ValidatorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    WindowStart = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    WindowEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Impact = table.Column<int>(type: "integer", nullable: false),
                    Likelihood = table.Column<int>(type: "integer", nullable: false),
                    Risk = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    RiskAssessment = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    BackupRequired = table.Column<bool>(type: "boolean", nullable: false),
                    BackupPlan = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    ExecutionPlan = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    ValidationPlan = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    RollbackPlan = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    CommunicationPlan = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    EmergencyReason = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    State = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    PlanVersion = table.Column<int>(type: "integer", nullable: false),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    SubmittedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ApprovedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ApprovedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    RiskApprovedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    RiskApprovedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    StartedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    FinishedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ClosedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Outcome = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CompletionEvidence = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    ValidationEvidence = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    BackupEvidence = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_change_requests", x => x.Id);
                    table.CheckConstraint("CK_change_risk", "\"Impact\" BETWEEN 1 AND 3 AND \"Likelihood\" BETWEEN 1 AND 3");
                    table.CheckConstraint("CK_change_separation", "\"ApproverUserId\" <> \"RequesterUserId\" AND \"ApproverUserId\" <> \"OwnerUserId\" AND \"ValidatorUserId\" <> \"OwnerUserId\"");
                    table.CheckConstraint("CK_change_state", "\"State\" IN ('Draft','PendingApproval','Approved','Scheduled','Executing','PendingValidation','Closed','Rejected','Cancelled')");
                    table.CheckConstraint("CK_change_window", "\"WindowEnd\" > \"WindowStart\"");
                    table.ForeignKey(
                        name: "FK_change_requests_assets_AssetId",
                        column: x => x.AssetId,
                        principalSchema: "sga",
                        principalTable: "assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_change_requests_departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "sga",
                        principalTable: "departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_change_requests_service_tickets_SourceTicketId",
                        column: x => x.SourceTicketId,
                        principalSchema: "sga",
                        principalTable: "service_tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_change_requests_users_ApprovedBy",
                        column: x => x.ApprovedBy,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_change_requests_users_ApproverUserId",
                        column: x => x.ApproverUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_change_requests_users_OwnerUserId",
                        column: x => x.OwnerUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_change_requests_users_RequesterUserId",
                        column: x => x.RequesterUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_change_requests_users_RiskApprovedBy",
                        column: x => x.RiskApprovedBy,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_change_requests_users_ValidatorUserId",
                        column: x => x.ValidatorUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "change_entries",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChangeId = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Description = table.Column<string>(type: "character varying(9000)", maxLength: 9000, nullable: false),
                    SnapshotJson = table.Column<string>(type: "text", nullable: false),
                    EvidenceUrl = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_change_entries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_change_entries_change_requests_ChangeId",
                        column: x => x.ChangeId,
                        principalSchema: "sga",
                        principalTable: "change_requests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_change_entries_ChangeId_CreatedAt",
                schema: "sga",
                table: "change_entries",
                columns: new[] { "ChangeId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_change_requests_ApprovedBy",
                schema: "sga",
                table: "change_requests",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_change_requests_ApproverUserId",
                schema: "sga",
                table: "change_requests",
                column: "ApproverUserId");

            migrationBuilder.CreateIndex(
                name: "IX_change_requests_AssetId_Environment_WindowStart",
                schema: "sga",
                table: "change_requests",
                columns: new[] { "AssetId", "Environment", "WindowStart" });

            migrationBuilder.CreateIndex(
                name: "IX_change_requests_Code",
                schema: "sga",
                table: "change_requests",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_change_requests_DepartmentId_State_WindowStart",
                schema: "sga",
                table: "change_requests",
                columns: new[] { "DepartmentId", "State", "WindowStart" });

            migrationBuilder.CreateIndex(
                name: "IX_change_requests_OwnerUserId",
                schema: "sga",
                table: "change_requests",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_change_requests_RequesterUserId",
                schema: "sga",
                table: "change_requests",
                column: "RequesterUserId");

            migrationBuilder.CreateIndex(
                name: "IX_change_requests_RiskApprovedBy",
                schema: "sga",
                table: "change_requests",
                column: "RiskApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_change_requests_SourceTicketId",
                schema: "sga",
                table: "change_requests",
                column: "SourceTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_change_requests_ValidatorUserId",
                schema: "sga",
                table: "change_requests",
                column: "ValidatorUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "change_entries",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "change_requests",
                schema: "sga");

            migrationBuilder.DropColumn(
                name: "Changes",
                schema: "sga",
                table: "auth_module_access");
        }
    }
}
