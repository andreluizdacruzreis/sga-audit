using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SGA.Infrastructure.Persistence.Migrations;

/// <summary>Nova estrutura LGPD/ROPA. Aplicar apenas depois de backup e revisão em homologação.</summary>
[DbContext(typeof(SgaDbContext))]
[Migration("20261031220000_AddLgpdActionPlans")]
public sealed class AddLgpdActionPlans : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "lgpd_action_plans", schema: "sga",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                RopaActivityId = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "character varying(240)", maxLength: 240, nullable: false),
                Description = table.Column<string>(type: "character varying(3000)", maxLength: 3000, nullable: false),
                Priority = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                Status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                CreatedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                ResponsibleUserId = table.Column<Guid>(type: "uuid", nullable: false),
                ValidatorUserId = table.Column<Guid>(type: "uuid", nullable: true),
                DueAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Resolution = table.Column<string>(type: "character varying(3000)", maxLength: 3000, nullable: false),
                SubmittedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                ClosedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                ClosedBy = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                Revision = table.Column<Guid>(type: "uuid", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                CreatedBy = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                UpdatedBy = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_lgpd_action_plans", x => x.Id);
                table.ForeignKey("FK_lgpd_action_plans_ropa_activities_RopaActivityId", x => x.RopaActivityId, principalSchema: "sga", principalTable: "ropa_activities", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_lgpd_action_plans_users_CreatedByUserId", x => x.CreatedByUserId, principalSchema: "sga", principalTable: "users", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_lgpd_action_plans_users_ResponsibleUserId", x => x.ResponsibleUserId, principalSchema: "sga", principalTable: "users", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_lgpd_action_plans_users_ValidatorUserId", x => x.ValidatorUserId, principalSchema: "sga", principalTable: "users", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "lgpd_action_evidence", schema: "sga",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                PlanId = table.Column<Guid>(type: "uuid", nullable: false),
                Label = table.Column<string>(type: "character varying(240)", maxLength: 240, nullable: false),
                Url = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                AddedBy = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_lgpd_action_evidence", x => x.Id);
                table.ForeignKey("FK_lgpd_action_evidence_lgpd_action_plans_PlanId", x => x.PlanId, principalSchema: "sga", principalTable: "lgpd_action_plans", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "lgpd_action_events", schema: "sga",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                PlanId = table.Column<Guid>(type: "uuid", nullable: false),
                Action = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                Actor = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                Note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                StateSha256 = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_lgpd_action_events", x => x.Id);
                table.ForeignKey("FK_lgpd_action_events_lgpd_action_plans_PlanId", x => x.PlanId, principalSchema: "sga", principalTable: "lgpd_action_plans", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex("IX_lgpd_action_plans_Status_DueAt", "lgpd_action_plans", new[] { "Status", "DueAt" }, schema: "sga");
        migrationBuilder.CreateIndex("IX_lgpd_action_plans_RopaActivityId", "lgpd_action_plans", "RopaActivityId", schema: "sga");
        migrationBuilder.CreateIndex("IX_lgpd_action_plans_ResponsibleUserId", "lgpd_action_plans", "ResponsibleUserId", schema: "sga");
        migrationBuilder.CreateIndex("IX_lgpd_action_plans_CreatedByUserId", "lgpd_action_plans", "CreatedByUserId", schema: "sga");
        migrationBuilder.CreateIndex("IX_lgpd_action_plans_ValidatorUserId", "lgpd_action_plans", "ValidatorUserId", schema: "sga");
        migrationBuilder.CreateIndex("IX_lgpd_action_evidence_PlanId_CreatedAt", "lgpd_action_evidence", new[] { "PlanId", "CreatedAt" }, schema: "sga");
        migrationBuilder.CreateIndex("IX_lgpd_action_events_PlanId_CreatedAt", "lgpd_action_events", new[] { "PlanId", "CreatedAt" }, schema: "sga");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "lgpd_action_events", schema: "sga");
        migrationBuilder.DropTable(name: "lgpd_action_evidence", schema: "sga");
        migrationBuilder.DropTable(name: "lgpd_action_plans", schema: "sga");
    }
}
