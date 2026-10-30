using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddControlFindings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "control_findings",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ControlId = table.Column<Guid>(type: "uuid", nullable: false),
                    AssessmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProblemId = table.Column<Guid>(type: "uuid", nullable: false),
                    SourceResult = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    SourceProofHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Expected = table.Column<string>(type: "character varying(1800)", maxLength: 1800, nullable: false),
                    Observed = table.Column<string>(type: "character varying(1800)", maxLength: 1800, nullable: false),
                    DueOn = table.Column<DateOnly>(type: "date", nullable: false),
                    ReassessmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    ReassessmentProblemCycle = table.Column<int>(type: "integer", nullable: true),
                    LinkedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    LinkedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    FollowUpReason = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_control_findings", x => x.Id);
                    table.CheckConstraint("CK_finding_followup", "(\"ReassessmentId\" IS NULL AND \"ReassessmentProblemCycle\" IS NULL AND \"LinkedBy\" IS NULL AND \"LinkedAt\" IS NULL) OR (\"ReassessmentId\" IS NOT NULL AND \"ReassessmentProblemCycle\" IS NOT NULL AND \"ReassessmentProblemCycle\" > 0 AND \"LinkedBy\" IS NOT NULL AND \"LinkedAt\" IS NOT NULL)");
                    table.CheckConstraint("CK_finding_source", "\"SourceResult\" IN ('Partial','NotMet')");
                    table.ForeignKey(
                        name: "FK_control_findings_compliance_controls_ControlId",
                        column: x => x.ControlId,
                        principalSchema: "sga",
                        principalTable: "compliance_controls",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_control_findings_control_assessments_AssessmentId",
                        column: x => x.AssessmentId,
                        principalSchema: "sga",
                        principalTable: "control_assessments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_control_findings_control_assessments_ReassessmentId",
                        column: x => x.ReassessmentId,
                        principalSchema: "sga",
                        principalTable: "control_assessments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_control_findings_problem_records_ProblemId",
                        column: x => x.ProblemId,
                        principalSchema: "sga",
                        principalTable: "problem_records",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_control_findings_users_LinkedBy",
                        column: x => x.LinkedBy,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_control_findings_AssessmentId",
                schema: "sga",
                table: "control_findings",
                column: "AssessmentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_control_findings_ControlId_DueOn",
                schema: "sga",
                table: "control_findings",
                columns: new[] { "ControlId", "DueOn" });

            migrationBuilder.CreateIndex(
                name: "IX_control_findings_LinkedBy",
                schema: "sga",
                table: "control_findings",
                column: "LinkedBy");

            migrationBuilder.CreateIndex(
                name: "IX_control_findings_ProblemId",
                schema: "sga",
                table: "control_findings",
                column: "ProblemId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_control_findings_ReassessmentId",
                schema: "sga",
                table: "control_findings",
                column: "ReassessmentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "control_findings",
                schema: "sga");
        }
    }
}
