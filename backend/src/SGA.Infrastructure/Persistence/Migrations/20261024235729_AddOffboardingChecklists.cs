using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddOffboardingChecklists : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ReturnSourceTicketId",
                schema: "sga",
                table: "notebook_custodies",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "offboarding_checklists",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TicketId = table.Column<Guid>(type: "uuid", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uuid", nullable: false),
                    EmployeeDepartmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Reference = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    EffectiveDate = table.Column<DateOnly>(type: "date", nullable: false),
                    State = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    PrivacyPolicyVersionId = table.Column<Guid>(type: "uuid", nullable: true),
                    PrivacyOwnerId = table.Column<Guid>(type: "uuid", nullable: true),
                    PrivacyReviewOn = table.Column<DateOnly>(type: "date", nullable: true),
                    PrivacyReviewedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    PrivacyReviewedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    LegalHold = table.Column<bool>(type: "boolean", nullable: false),
                    HoldReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    HoldEstablishedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    HoldEstablishedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    PrivacyEvidence = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    CompletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    FinalProofJson = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_offboarding_checklists", x => x.Id);
                    table.CheckConstraint("CK_offboarding_state", "\"State\" IN ('Open','Completed','Cancelled')");
                    table.ForeignKey(
                        name: "FK_offboarding_checklists_departments_EmployeeDepartmentId",
                        column: x => x.EmployeeDepartmentId,
                        principalSchema: "sga",
                        principalTable: "departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_offboarding_checklists_governance_document_versions_Privacy~",
                        column: x => x.PrivacyPolicyVersionId,
                        principalSchema: "sga",
                        principalTable: "governance_document_versions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_offboarding_checklists_service_tickets_TicketId",
                        column: x => x.TicketId,
                        principalSchema: "sga",
                        principalTable: "service_tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_offboarding_checklists_users_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_offboarding_checklists_users_PrivacyOwnerId",
                        column: x => x.PrivacyOwnerId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "offboarding_equipment",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChecklistId = table.Column<Guid>(type: "uuid", nullable: false),
                    CustodyId = table.Column<Guid>(type: "uuid", nullable: false),
                    NotebookId = table.Column<Guid>(type: "uuid", nullable: false),
                    AssetTag = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    SerialNumber = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    EquipmentType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Model = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    DueOn = table.Column<DateOnly>(type: "date", nullable: false),
                    DataTreatment = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ProcedureReference = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    DataEvidence = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    DataReviewedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    DataReviewedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ReleasedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ReleasedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_offboarding_equipment", x => x.Id);
                    table.CheckConstraint("CK_offboarding_data_treatment", "\"DataTreatment\" IN ('Pending','Sanitized','RestrictedStorage','NoDataMedia')");
                    table.ForeignKey(
                        name: "FK_offboarding_equipment_notebook_custodies_CustodyId",
                        column: x => x.CustodyId,
                        principalSchema: "sga",
                        principalTable: "notebook_custodies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_offboarding_equipment_notebooks_NotebookId",
                        column: x => x.NotebookId,
                        principalSchema: "sga",
                        principalTable: "notebooks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_offboarding_equipment_offboarding_checklists_ChecklistId",
                        column: x => x.ChecklistId,
                        principalSchema: "sga",
                        principalTable: "offboarding_checklists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_offboarding_equipment_users_OwnerUserId",
                        column: x => x.OwnerUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "offboarding_exceptions",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EquipmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    RequestedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    Reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    State = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    DecidedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    DecidedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Decision = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    FollowUpOn = table.Column<DateOnly>(type: "date", nullable: true),
                    FollowUpOwnerId = table.Column<Guid>(type: "uuid", nullable: true),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_offboarding_exceptions", x => x.Id);
                    table.CheckConstraint("CK_offboarding_exception_followup", "\"State\" <> 'Approved' OR (\"FollowUpOn\" IS NOT NULL AND \"FollowUpOwnerId\" IS NOT NULL)");
                    table.CheckConstraint("CK_offboarding_exception_kind", "\"Kind\" IN ('Return','SignedReturn')");
                    table.CheckConstraint("CK_offboarding_exception_separation", "\"DecidedBy\" IS NULL OR \"DecidedBy\" <> \"RequestedBy\"");
                    table.CheckConstraint("CK_offboarding_exception_state", "\"State\" IN ('Requested','Approved','Rejected','Withdrawn')");
                    table.ForeignKey(
                        name: "FK_offboarding_exceptions_offboarding_equipment_EquipmentId",
                        column: x => x.EquipmentId,
                        principalSchema: "sga",
                        principalTable: "offboarding_equipment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_offboarding_exceptions_users_FollowUpOwnerId",
                        column: x => x.FollowUpOwnerId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_notebook_custodies_ReturnSourceTicketId",
                schema: "sga",
                table: "notebook_custodies",
                column: "ReturnSourceTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_offboarding_checklists_EmployeeDepartmentId",
                schema: "sga",
                table: "offboarding_checklists",
                column: "EmployeeDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_offboarding_checklists_EmployeeId",
                schema: "sga",
                table: "offboarding_checklists",
                column: "EmployeeId",
                unique: true,
                filter: "\"State\" = 'Open'");

            migrationBuilder.CreateIndex(
                name: "IX_offboarding_checklists_PrivacyOwnerId_PrivacyReviewOn",
                schema: "sga",
                table: "offboarding_checklists",
                columns: new[] { "PrivacyOwnerId", "PrivacyReviewOn" });

            migrationBuilder.CreateIndex(
                name: "IX_offboarding_checklists_PrivacyPolicyVersionId",
                schema: "sga",
                table: "offboarding_checklists",
                column: "PrivacyPolicyVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_offboarding_checklists_Reference",
                schema: "sga",
                table: "offboarding_checklists",
                column: "Reference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_offboarding_checklists_TicketId",
                schema: "sga",
                table: "offboarding_checklists",
                column: "TicketId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_offboarding_equipment_ChecklistId_CustodyId",
                schema: "sga",
                table: "offboarding_equipment",
                columns: new[] { "ChecklistId", "CustodyId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_offboarding_equipment_CustodyId",
                schema: "sga",
                table: "offboarding_equipment",
                column: "CustodyId");

            migrationBuilder.CreateIndex(
                name: "IX_offboarding_equipment_NotebookId",
                schema: "sga",
                table: "offboarding_equipment",
                column: "NotebookId");

            migrationBuilder.CreateIndex(
                name: "IX_offboarding_equipment_OwnerUserId_DueOn",
                schema: "sga",
                table: "offboarding_equipment",
                columns: new[] { "OwnerUserId", "DueOn" });

            migrationBuilder.CreateIndex(
                name: "IX_offboarding_exceptions_EquipmentId_Kind",
                schema: "sga",
                table: "offboarding_exceptions",
                columns: new[] { "EquipmentId", "Kind" },
                unique: true,
                filter: "\"State\" = 'Requested'");

            migrationBuilder.CreateIndex(
                name: "IX_offboarding_exceptions_FollowUpOwnerId",
                schema: "sga",
                table: "offboarding_exceptions",
                column: "FollowUpOwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_notebook_custodies_service_tickets_ReturnSourceTicketId",
                schema: "sga",
                table: "notebook_custodies",
                column: "ReturnSourceTicketId",
                principalSchema: "sga",
                principalTable: "service_tickets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_notebook_custodies_service_tickets_ReturnSourceTicketId",
                schema: "sga",
                table: "notebook_custodies");

            migrationBuilder.DropTable(
                name: "offboarding_exceptions",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "offboarding_equipment",
                schema: "sga");

            migrationBuilder.DropTable(
                name: "offboarding_checklists",
                schema: "sga");

            migrationBuilder.DropIndex(
                name: "IX_notebook_custodies_ReturnSourceTicketId",
                schema: "sga",
                table: "notebook_custodies");

            migrationBuilder.DropColumn(
                name: "ReturnSourceTicketId",
                schema: "sga",
                table: "notebook_custodies");
        }
    }
}
