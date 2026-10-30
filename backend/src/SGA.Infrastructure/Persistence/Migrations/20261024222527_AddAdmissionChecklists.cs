using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAdmissionChecklists : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "admission_checklists",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TicketId = table.Column<Guid>(type: "uuid", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uuid", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    TemplateVersion = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_admission_checklists", x => x.Id);
                    table.ForeignKey(
                        name: "FK_admission_checklists_departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "sga",
                        principalTable: "departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_admission_checklists_service_tickets_TicketId",
                        column: x => x.TicketId,
                        principalSchema: "sga",
                        principalTable: "service_tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_admission_checklists_users_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "admission_templates",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    StepsJson = table.Column<string>(type: "text", nullable: false),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_admission_templates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_admission_templates_departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "sga",
                        principalTable: "departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "admission_checklist_steps",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChecklistId = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Instructions = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Required = table.Column<bool>(type: "boolean", nullable: false),
                    OwnerRole = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    DueOn = table.Column<DateOnly>(type: "date", nullable: false),
                    Position = table.Column<int>(type: "integer", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uuid", nullable: true),
                    State = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Evidence = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    EvidenceAttachmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    CompletedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CompletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ExceptionRequestedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ExceptionRequestedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ExceptionReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    ExceptionDecidedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ExceptionDecidedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ExceptionDecision = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    FinalState = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    FinalEvidence = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    SealedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_admission_checklist_steps", x => x.Id);
                    table.CheckConstraint("CK_admission_exception_separation", "\"ExceptionDecidedBy\" IS NULL OR \"ExceptionRequestedBy\" <> \"ExceptionDecidedBy\"");
                    table.CheckConstraint("CK_admission_step_kind", "\"Kind\" IN ('Approval','Provision','Equipment','Terms','Acknowledgements','Manual')");
                    table.CheckConstraint("CK_admission_step_state", "\"State\" IN ('Pending','Completed','ExceptionRequested','ExceptionRejected','Waived')");
                    table.ForeignKey(
                        name: "FK_admission_checklist_steps_admission_checklists_ChecklistId",
                        column: x => x.ChecklistId,
                        principalSchema: "sga",
                        principalTable: "admission_checklists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_admission_checklist_steps_governance_documents_DocumentId",
                        column: x => x.DocumentId,
                        principalSchema: "sga",
                        principalTable: "governance_documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_admission_checklist_steps_ticket_attachments_EvidenceAttach~",
                        column: x => x.EvidenceAttachmentId,
                        principalSchema: "sga",
                        principalTable: "ticket_attachments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_admission_checklist_steps_users_OwnerUserId",
                        column: x => x.OwnerUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_admission_checklist_steps_ChecklistId_Position",
                schema: "sga",
                table: "admission_checklist_steps",
                columns: new[] { "ChecklistId", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_admission_checklist_steps_DocumentId",
                schema: "sga",
                table: "admission_checklist_steps",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_admission_checklist_steps_EvidenceAttachmentId",
                schema: "sga",
                table: "admission_checklist_steps",
                column: "EvidenceAttachmentId");

            migrationBuilder.CreateIndex(
                name: "IX_admission_checklist_steps_OwnerUserId_State_DueOn",
                schema: "sga",
                table: "admission_checklist_steps",
                columns: new[] { "OwnerUserId", "State", "DueOn" });

            migrationBuilder.CreateIndex(
                name: "IX_admission_checklists_DepartmentId",
                schema: "sga",
                table: "admission_checklists",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_admission_checklists_EmployeeId",
                schema: "sga",
                table: "admission_checklists",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_admission_checklists_TicketId",
                schema: "sga",
                table: "admission_checklists",
                column: "TicketId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_admission_templates_DepartmentId",
                schema: "sga",
                table: "admission_templates",
                column: "DepartmentId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "admission_checklist_steps",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "admission_templates",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "admission_checklists",
                schema: "sga");
        }
    }
}
