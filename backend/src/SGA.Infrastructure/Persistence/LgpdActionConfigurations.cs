using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;

namespace SGA.Infrastructure.Persistence;

internal sealed class LgpdActionPlanConfiguration : IEntityTypeConfiguration<LgpdActionPlan>
{
    public void Configure(EntityTypeBuilder<LgpdActionPlan> b)
    {
        b.ToTable("lgpd_action_plans");
        b.HasKey(x => x.Id);
        b.Property(x => x.Title).IsRequired().HasMaxLength(240);
        b.Property(x => x.Description).IsRequired().HasMaxLength(3000);
        b.Property(x => x.Priority).IsRequired().HasMaxLength(12);
        b.Property(x => x.Status).IsRequired().HasMaxLength(24);
        b.Property(x => x.Resolution).IsRequired().HasMaxLength(3000);
        b.Property(x => x.ClosedBy).HasMaxLength(254);
        b.Property(x => x.CreatedBy).IsRequired().HasMaxLength(254);
        b.Property(x => x.UpdatedBy).HasMaxLength(254);
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => new { x.Status, x.DueAt });
        b.HasIndex(x => x.RopaActivityId);
        b.HasIndex(x => x.ResponsibleUserId);
        b.HasOne<RopaActivity>().WithMany().HasForeignKey(x => x.RopaActivityId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<UserAccount>().WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<UserAccount>().WithMany().HasForeignKey(x => x.ResponsibleUserId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<UserAccount>().WithMany().HasForeignKey(x => x.ValidatorUserId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class LgpdActionEvidenceConfiguration : IEntityTypeConfiguration<LgpdActionEvidence>
{
    public void Configure(EntityTypeBuilder<LgpdActionEvidence> b)
    {
        b.ToTable("lgpd_action_evidence");
        b.HasKey(x => x.Id);
        b.Property(x => x.Label).IsRequired().HasMaxLength(240);
        b.Property(x => x.Url).IsRequired().HasMaxLength(2000);
        b.Property(x => x.AddedBy).IsRequired().HasMaxLength(254);
        b.HasIndex(x => new { x.PlanId, x.CreatedAt });
        b.HasOne<LgpdActionPlan>().WithMany().HasForeignKey(x => x.PlanId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class LgpdActionEventConfiguration : IEntityTypeConfiguration<LgpdActionEvent>
{
    public void Configure(EntityTypeBuilder<LgpdActionEvent> b)
    {
        b.ToTable("lgpd_action_events");
        b.HasKey(x => x.Id);
        b.Property(x => x.Action).IsRequired().HasMaxLength(40);
        b.Property(x => x.Actor).IsRequired().HasMaxLength(254);
        b.Property(x => x.Note).IsRequired().HasMaxLength(1000);
        b.Property(x => x.StateSha256).IsRequired().HasMaxLength(64);
        b.HasIndex(x => new { x.PlanId, x.CreatedAt });
        b.HasOne<LgpdActionPlan>().WithMany().HasForeignKey(x => x.PlanId).OnDelete(DeleteBehavior.Restrict);
    }
}
