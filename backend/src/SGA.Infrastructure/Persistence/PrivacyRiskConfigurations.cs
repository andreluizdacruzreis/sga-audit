using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;

namespace SGA.Infrastructure.Persistence;

internal sealed class PrivacyRiskConfiguration : IEntityTypeConfiguration<PrivacyRisk>
{
    public void Configure(EntityTypeBuilder<PrivacyRisk> b)
    {
        b.ToTable("privacy_risks");
        b.HasKey(x => x.Id);
        b.Property(x => x.Title).IsRequired().HasMaxLength(240);
        b.Property(x => x.Threat).IsRequired().HasMaxLength(2000);
        b.Property(x => x.PotentialHarm).IsRequired().HasMaxLength(2000);
        b.Property(x => x.ExistingControls).IsRequired().HasMaxLength(2000);
        b.Property(x => x.Mitigation).IsRequired().HasMaxLength(2000);
        b.Property(x => x.Status).IsRequired().HasMaxLength(24);
        b.Property(x => x.RipdJustification).IsRequired().HasMaxLength(1000);
        b.Property(x => x.ReviewNote).IsRequired().HasMaxLength(1000);
        b.Property(x => x.ReviewedBy).HasMaxLength(254);
        b.Property(x => x.CreatedBy).IsRequired().HasMaxLength(254);
        b.Property(x => x.UpdatedBy).HasMaxLength(254);
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => new { x.RopaActivityId, x.Status });
        b.HasIndex(x => x.ActionPlanId);
        b.HasOne<RopaActivity>().WithMany().HasForeignKey(x => x.RopaActivityId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<UserAccount>().WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<UserAccount>().WithMany().HasForeignKey(x => x.ReviewerUserId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<LgpdActionPlan>().WithMany().HasForeignKey(x => x.ActionPlanId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class PrivacyRiskEventConfiguration : IEntityTypeConfiguration<PrivacyRiskEvent>
{
    public void Configure(EntityTypeBuilder<PrivacyRiskEvent> b)
    {
        b.ToTable("privacy_risk_events");
        b.HasKey(x => x.Id);
        b.Property(x => x.Action).IsRequired().HasMaxLength(40);
        b.Property(x => x.Actor).IsRequired().HasMaxLength(254);
        b.Property(x => x.Note).IsRequired().HasMaxLength(1000);
        b.Property(x => x.StateSha256).IsRequired().HasMaxLength(64);
        b.HasIndex(x => new { x.RiskId, x.CreatedAt });
        b.HasOne<PrivacyRisk>().WithMany().HasForeignKey(x => x.RiskId).OnDelete(DeleteBehavior.Restrict);
    }
}
