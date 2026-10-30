using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;

namespace SGA.Infrastructure.Persistence;

internal sealed class AssetLifecycleStateConfiguration : IEntityTypeConfiguration<AssetLifecycleState>
{
    public void Configure(EntityTypeBuilder<AssetLifecycleState> b)
    {
        b.ToTable("asset_lifecycle_states", t => t.HasCheckConstraint("CK_asset_lifecycle_stage", "\"Stage\" IN ('Registered','Available','InUse','Maintenance','Retired','Disposed')"));
        b.HasKey(x => x.Id);
        b.Property(x => x.Stage).HasMaxLength(30).IsRequired();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.AssetId).IsUnique();
        b.HasOne<Notebook>().WithMany().HasForeignKey(x => x.AssetId).OnDelete(DeleteBehavior.Restrict);
    }
}
internal sealed class AssetLifecycleEventConfiguration : IEntityTypeConfiguration<AssetLifecycleEvent>
{
    public void Configure(EntityTypeBuilder<AssetLifecycleEvent> b)
    {
        b.ToTable("asset_lifecycle_events", t => t.HasCheckConstraint("CK_asset_lifecycle_not_equal", "\"FromStage\" <> \"ToStage\""));
        b.HasKey(x => x.Id);
        b.Property(x => x.FromStage).HasMaxLength(30).IsRequired();
        b.Property(x => x.ToStage).HasMaxLength(30).IsRequired();
        b.Property(x => x.Reason).HasMaxLength(2000).IsRequired();
        b.Property(x => x.EvidenceReference).HasMaxLength(1000);
        b.HasIndex(x => new { x.AssetId, x.CreatedAt });
        b.HasOne<Notebook>().WithMany().HasForeignKey(x => x.AssetId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<UserAccount>().WithMany().HasForeignKey(x => x.ActorUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
