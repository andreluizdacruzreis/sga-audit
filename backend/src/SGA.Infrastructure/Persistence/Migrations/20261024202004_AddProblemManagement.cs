using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddProblemManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Problems",
                schema: "sga",
                table: "auth_module_access",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "problem_records",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    VerifierUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Title = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    Impact = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    State = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Cycle = table.Column<int>(type: "integer", nullable: false),
                    RootCause = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    AnalysisEvidence = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    Workaround = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    LessonsLearned = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    VerificationDue = table.Column<DateOnly>(type: "date", nullable: true),
                    MonitoringStartedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ClosedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ClosureEvidence = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_problem_records", x => x.Id);
                    table.CheckConstraint("CK_problem_cycle", "\"Cycle\" > 0");
                    table.CheckConstraint("CK_problem_people", "\"OwnerUserId\" <> \"VerifierUserId\"");
                    table.CheckConstraint("CK_problem_state", "\"State\" IN ('New','Investigating','ActionPlan','Monitoring','Closed','Cancelled')");
                    table.ForeignKey(
                        name: "FK_problem_records_departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "sga",
                        principalTable: "departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_problem_records_users_OwnerUserId",
                        column: x => x.OwnerUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_problem_records_users_VerifierUserId",
                        column: x => x.VerifierUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "corrective_actions",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProblemId = table.Column<Guid>(type: "uuid", nullable: false),
                    Cycle = table.Column<int>(type: "integer", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    VerifierUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Plan = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    State = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ExecutionEvidence = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    VerificationEvidence = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    SubmittedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    VerifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_corrective_actions", x => x.Id);
                    table.CheckConstraint("CK_corrective_cycle", "\"Cycle\" > 0");
                    table.CheckConstraint("CK_corrective_people", "\"OwnerUserId\" <> \"VerifierUserId\"");
                    table.CheckConstraint("CK_corrective_state", "\"State\" IN ('Open','InProgress','PendingVerification','Effective','Ineffective')");
                    table.ForeignKey(
                        name: "FK_corrective_actions_problem_records_ProblemId",
                        column: x => x.ProblemId,
                        principalSchema: "sga",
                        principalTable: "problem_records",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_corrective_actions_users_OwnerUserId",
                        column: x => x.OwnerUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_corrective_actions_users_VerifierUserId",
                        column: x => x.VerifierUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "problem_entries",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProblemId = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Text = table.Column<string>(type: "character varying(9000)", maxLength: 9000, nullable: false),
                    SnapshotJson = table.Column<string>(type: "text", nullable: false),
                    EvidenceUrl = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_problem_entries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_problem_entries_problem_records_ProblemId",
                        column: x => x.ProblemId,
                        principalSchema: "sga",
                        principalTable: "problem_records",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "problem_links",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProblemId = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    TargetId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_problem_links", x => x.Id);
                    table.CheckConstraint("CK_problem_link_kind", "\"Kind\" IN ('Ticket','Incident','Change')");
                    table.ForeignKey(
                        name: "FK_problem_links_problem_records_ProblemId",
                        column: x => x.ProblemId,
                        principalSchema: "sga",
                        principalTable: "problem_records",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_corrective_actions_OwnerUserId",
                schema: "sga",
                table: "corrective_actions",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_corrective_actions_ProblemId_Cycle_State_DueDate",
                schema: "sga",
                table: "corrective_actions",
                columns: new[] { "ProblemId", "Cycle", "State", "DueDate" });

            migrationBuilder.CreateIndex(
                name: "IX_corrective_actions_VerifierUserId",
                schema: "sga",
                table: "corrective_actions",
                column: "VerifierUserId");

            migrationBuilder.CreateIndex(
                name: "IX_problem_entries_ProblemId_CreatedAt",
                schema: "sga",
                table: "problem_entries",
                columns: new[] { "ProblemId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_problem_links_ProblemId_Kind_TargetId",
                schema: "sga",
                table: "problem_links",
                columns: new[] { "ProblemId", "Kind", "TargetId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_problem_records_Code",
                schema: "sga",
                table: "problem_records",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_problem_records_DepartmentId_State",
                schema: "sga",
                table: "problem_records",
                columns: new[] { "DepartmentId", "State" });

            migrationBuilder.CreateIndex(
                name: "IX_problem_records_OwnerUserId",
                schema: "sga",
                table: "problem_records",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_problem_records_VerifierUserId",
                schema: "sga",
                table: "problem_records",
                column: "VerifierUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "corrective_actions",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "problem_entries",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "problem_links",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "problem_records",
                schema: "sga");

            migrationBuilder.DropColumn(
                name: "Problems",
                schema: "sga",
                table: "auth_module_access");
        }
    }
}
