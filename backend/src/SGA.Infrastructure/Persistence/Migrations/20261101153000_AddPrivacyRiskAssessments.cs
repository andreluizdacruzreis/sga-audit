using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SGA.Infrastructure.Persistence.Migrations;

[DbContext(typeof(SgaDbContext))]
[Migration("20261101153000_AddPrivacyRiskAssessments")]
public sealed class AddPrivacyRiskAssessments : Migration
{
    protected override void Up(MigrationBuilder b)
    {
        b.CreateTable(name: "privacy_risks", schema: "sga", columns: t => new
        {
            Id = t.Column<Guid>(type: "uuid", nullable: false),
            RopaActivityId = t.Column<Guid>(type: "uuid", nullable: false),
            CreatedByUserId = t.Column<Guid>(type: "uuid", nullable: false),
            ReviewerUserId = t.Column<Guid>(type: "uuid", nullable: true),
            ActionPlanId = t.Column<Guid>(type: "uuid", nullable: true),
            Title = t.Column<string>(type: "character varying(240)", maxLength: 240, nullable: false),
            Threat = t.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
            PotentialHarm = t.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
            ExistingControls = t.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
            Mitigation = t.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
            Likelihood = t.Column<int>(type: "integer", nullable: false),
            Impact = t.Column<int>(type: "integer", nullable: false),
            ResidualLikelihood = t.Column<int>(type: "integer", nullable: false),
            ResidualImpact = t.Column<int>(type: "integer", nullable: false),
            Status = t.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
            RipdEvaluationRequired = t.Column<bool>(type: "boolean", nullable: false),
            RipdJustification = t.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
            ReviewNote = t.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
            ReviewedAt = t.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
            ReviewedBy = t.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
            Revision = t.Column<Guid>(type: "uuid", nullable: false),
            CreatedAt = t.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
            CreatedBy = t.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
            UpdatedAt = t.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
            UpdatedBy = t.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true)
        }, constraints: t =>
        {
            t.PrimaryKey("PK_privacy_risks", x => x.Id);
            t.ForeignKey("FK_privacy_risks_ropa_activities_RopaActivityId", x => x.RopaActivityId,
                principalSchema: "sga", principalTable: "ropa_activities", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
            t.ForeignKey("FK_privacy_risks_users_CreatedByUserId", x => x.CreatedByUserId,
                principalSchema: "sga", principalTable: "users", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
            t.ForeignKey("FK_privacy_risks_users_ReviewerUserId", x => x.ReviewerUserId,
                principalSchema: "sga", principalTable: "users", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
            t.ForeignKey("FK_privacy_risks_lgpd_action_plans_ActionPlanId", x => x.ActionPlanId,
                principalSchema: "sga", principalTable: "lgpd_action_plans", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
        });
        b.CreateTable(name: "privacy_risk_events", schema: "sga", columns: t => new
        {
            Id = t.Column<Guid>(type: "uuid", nullable: false),
            RiskId = t.Column<Guid>(type: "uuid", nullable: false),
            Action = t.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
            Actor = t.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
            Note = t.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
            StateSha256 = t.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
            CreatedAt = t.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
        }, constraints: t =>
        {
            t.PrimaryKey("PK_privacy_risk_events", x => x.Id);
            t.ForeignKey("FK_privacy_risk_events_privacy_risks_RiskId", x => x.RiskId,
                principalSchema: "sga", principalTable: "privacy_risks", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
        });
        b.CreateIndex("IX_privacy_risks_RopaActivityId_Status", "privacy_risks", new[] {"RopaActivityId", "Status"}, schema: "sga");
        b.CreateIndex("IX_privacy_risks_CreatedByUserId", "privacy_risks", "CreatedByUserId", schema: "sga");
        b.CreateIndex("IX_privacy_risks_ReviewerUserId", "privacy_risks", "ReviewerUserId", schema: "sga");
        b.CreateIndex("IX_privacy_risks_ActionPlanId", "privacy_risks", "ActionPlanId", schema: "sga");
        b.CreateIndex("IX_privacy_risk_events_RiskId_CreatedAt", "privacy_risk_events", new[] {"RiskId", "CreatedAt"}, schema: "sga");
    }
    protected override void Down(MigrationBuilder b)
    {
        b.DropTable("privacy_risk_events", schema: "sga");
        b.DropTable("privacy_risks", schema: "sga");
    }
}
