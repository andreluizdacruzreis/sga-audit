using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;

namespace SGA.Infrastructure.Persistence;

internal sealed class RopaActivityConfiguration : IEntityTypeConfiguration<RopaActivity>
{
    public void Configure(EntityTypeBuilder<RopaActivity> b)
    {
        b.ToTable("ropa_activities");
        b.HasKey(x => x.Id);
        b.Property(x => x.Code).HasMaxLength(30).IsRequired();
        b.HasIndex(x => x.Code).IsUnique();
        b.Property(x => x.Name).HasMaxLength(240).IsRequired();
        b.Property(x => x.BusinessProcess).HasMaxLength(240).IsRequired();
        b.Property(x => x.Purpose).HasMaxLength(3000).IsRequired();
        b.Property(x => x.AgentRole).HasMaxLength(30).IsRequired();
        b.Property(x => x.ControllerName).HasMaxLength(240).IsRequired();
        b.Property(x => x.NecessityJustification).HasMaxLength(3000).IsRequired();
        b.Property(x => x.LegalBasis).HasMaxLength(40).IsRequired();
        b.Property(x => x.LegalBasisJustification).HasMaxLength(3000).IsRequired();
        b.Property(x => x.DataCategoriesJson).HasColumnType("jsonb").IsRequired();
        b.Property(x => x.SubjectCategoriesJson).HasColumnType("jsonb").IsRequired();
        b.Property(x => x.SecurityMeasuresJson).HasColumnType("jsonb").IsRequired();
        b.Property(x => x.SharingDescription).HasMaxLength(2000).IsRequired();
        b.Property(x => x.TransferCountry).HasMaxLength(120).IsRequired();
        b.Property(x => x.TransferMechanism).HasMaxLength(1000).IsRequired();
        b.Property(x => x.MinorsSafeguards).HasMaxLength(2000).IsRequired();
        b.Property(x => x.RetentionRule).HasMaxLength(1000).IsRequired();
        b.Property(x => x.DisposalMethod).HasMaxLength(1000).IsRequired();
        b.Property(x => x.NonDigitalJustification).HasMaxLength(1000).IsRequired();
        b.Property(x => x.Status).HasMaxLength(20).IsRequired();
        b.Property(x => x.CreatedBy).HasMaxLength(254).IsRequired();
        b.Property(x => x.UpdatedBy).HasMaxLength(254);
        b.Property(x => x.ApprovedBy).HasMaxLength(254);
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => new { x.Status, x.DepartmentId });
        b.HasIndex(x => x.OwnerUserId);
        b.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<UserAccount>().WithMany().HasForeignKey(x => x.OwnerUserId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<UserAccount>().WithMany().HasForeignKey(x => x.ReviewerUserId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<CompanyApplication>().WithMany().HasForeignKey(x => x.CompanyApplicationId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class RopaHistoryConfiguration : IEntityTypeConfiguration<RopaHistory>
{
    public void Configure(EntityTypeBuilder<RopaHistory> b)
    {
        b.ToTable("ropa_history");
        b.HasKey(x => x.Id);
        b.Property(x => x.Action).HasMaxLength(30).IsRequired();
        b.Property(x => x.Actor).HasMaxLength(254).IsRequired();
        b.Property(x => x.Reason).HasMaxLength(1000).IsRequired();
        b.Property(x => x.SnapshotJson).HasColumnType("jsonb").IsRequired();
        b.Property(x => x.SnapshotSha256).HasMaxLength(64).IsRequired();
        b.HasIndex(x => new { x.ActivityId, x.CreatedAt });
        b.HasOne<RopaActivity>().WithMany().HasForeignKey(x => x.ActivityId).OnDelete(DeleteBehavior.Restrict);
    }
}
