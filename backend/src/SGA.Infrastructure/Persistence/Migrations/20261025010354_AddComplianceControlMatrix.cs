using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddComplianceControlMatrix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "compliance_controls",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReviewerUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Title = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Objective = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    Category = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Frequency = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Archived = table.Column<bool>(type: "boolean", nullable: false),
                    Cycle = table.Column<int>(type: "integer", nullable: false),
                    NextReviewOn = table.Column<DateOnly>(type: "date", nullable: true),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_compliance_controls", x => x.Id);
                    table.CheckConstraint("CK_control_category", "\"Category\" IN ('Access','People','Assets','Policies')");
                    table.CheckConstraint("CK_control_cycle", "\"Cycle\" > 0");
                    table.CheckConstraint("CK_control_frequency", "\"Frequency\" IN ('Monthly','Quarterly','Semiannual','Annual','AdHoc')");
                    table.CheckConstraint("CK_control_people", "\"OwnerUserId\" <> \"ReviewerUserId\"");
                    table.ForeignKey(
                        name: "FK_compliance_controls_departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "sga",
                        principalTable: "departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_compliance_controls_users_OwnerUserId",
                        column: x => x.OwnerUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_compliance_controls_users_ReviewerUserId",
                        column: x => x.ReviewerUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "control_assessments",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ControlId = table.Column<Guid>(type: "uuid", nullable: false),
                    Cycle = table.Column<int>(type: "integer", nullable: false),
                    DueOn = table.Column<DateOnly>(type: "date", nullable: false),
                    State = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Result = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Rationale = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    ReviewReason = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    ProofJson = table.Column<string>(type: "text", nullable: false),
                    SubmittedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    SubmittedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ReviewedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ReviewedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_control_assessments", x => x.Id);
                    table.CheckConstraint("CK_assessment_result", "\"Result\" IN ('Pending','Met','Partial','NotMet','NotApplicable')");
                    table.CheckConstraint("CK_assessment_separation", "\"ReviewedBy\" IS NULL OR \"SubmittedBy\" <> \"ReviewedBy\"");
                    table.CheckConstraint("CK_assessment_state", "\"State\" IN ('Draft','PendingReview','Approved')");
                    table.ForeignKey(
                        name: "FK_control_assessments_compliance_controls_ControlId",
                        column: x => x.ControlId,
                        principalSchema: "sga",
                        principalTable: "compliance_controls",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_control_assessments_users_ReviewedBy",
                        column: x => x.ReviewedBy,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_control_assessments_users_SubmittedBy",
                        column: x => x.SubmittedBy,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "control_entries",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ControlId = table.Column<Guid>(type: "uuid", nullable: false),
                    AssessmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Action = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Reason = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    ProofJson = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_control_entries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_control_entries_compliance_controls_ControlId",
                        column: x => x.ControlId,
                        principalSchema: "sga",
                        principalTable: "compliance_controls",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_control_entries_control_assessments_AssessmentId",
                        column: x => x.AssessmentId,
                        principalSchema: "sga",
                        principalTable: "control_assessments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "control_evidence",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Removed = table.Column<bool>(type: "boolean", nullable: false),
                    AssessmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    TargetId = table.Column<Guid>(type: "uuid", nullable: false),
                    Reason = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_control_evidence", x => x.Id);
                    table.CheckConstraint("CK_control_evidence_kind", "\"Kind\" IN ('Ticket','ReviewCampaign','NotebookTerm','PolicyVersion')");
                    table.ForeignKey(
                        name: "FK_control_evidence_control_assessments_AssessmentId",
                        column: x => x.AssessmentId,
                        principalSchema: "sga",
                        principalTable: "control_assessments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_compliance_controls_Code",
                schema: "sga",
                table: "compliance_controls",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_compliance_controls_DepartmentId_Archived",
                schema: "sga",
                table: "compliance_controls",
                columns: new[] { "DepartmentId", "Archived" });

            migrationBuilder.CreateIndex(
                name: "IX_compliance_controls_OwnerUserId",
                schema: "sga",
                table: "compliance_controls",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_compliance_controls_ReviewerUserId",
                schema: "sga",
                table: "compliance_controls",
                column: "ReviewerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_control_assessments_ControlId_Cycle",
                schema: "sga",
                table: "control_assessments",
                columns: new[] { "ControlId", "Cycle" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_control_assessments_ReviewedBy",
                schema: "sga",
                table: "control_assessments",
                column: "ReviewedBy");

            migrationBuilder.CreateIndex(
                name: "IX_control_assessments_SubmittedBy",
                schema: "sga",
                table: "control_assessments",
                column: "SubmittedBy");

            migrationBuilder.CreateIndex(
                name: "IX_control_entries_AssessmentId",
                schema: "sga",
                table: "control_entries",
                column: "AssessmentId");

            migrationBuilder.CreateIndex(
                name: "IX_control_entries_ControlId_CreatedAt",
                schema: "sga",
                table: "control_entries",
                columns: new[] { "ControlId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_control_evidence_AssessmentId_Kind_TargetId",
                schema: "sga",
                table: "control_evidence",
                columns: new[] { "AssessmentId", "Kind", "TargetId" },
                unique: true,
                filter: "\"Removed\" = FALSE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "control_entries",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "control_evidence",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "control_assessments",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "compliance_controls",
                schema: "sga");
        }
    }
}
