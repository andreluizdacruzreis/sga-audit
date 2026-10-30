using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;

namespace SGA.Infrastructure.Persistence;

internal sealed class UserConfiguration : IEntityTypeConfiguration<UserAccount>
{
    public void Configure(EntityTypeBuilder<UserAccount> b)
    {
        b.ToTable("users");
        b.HasKey(x => x.Id);
        b.Property(x => x.FullName).HasMaxLength(200).IsRequired();
        b.Property(x => x.CorporateEmail).HasMaxLength(254).IsRequired();
        b.Property(x => x.EmployeeNumber).HasMaxLength(50).IsRequired();
        b.Property(x => x.EntraObjectId).HasMaxLength(80);
        b.Property(x => x.Source).HasMaxLength(30).IsRequired();
        b.HasIndex(x => x.CorporateEmail).IsUnique();
        b.HasIndex(x => x.EmployeeNumber).IsUnique();
    }
}

internal sealed class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> b)
    {
        b.ToTable("departments");
        b.HasKey(x => x.Id);
        b.Property(x => x.Name).HasMaxLength(160).IsRequired();
        b.Property(x => x.Acronym).HasMaxLength(20).IsRequired();
        b.HasIndex(x => x.Acronym).IsUnique();
    }
}

internal sealed class JobTitleConfiguration : IEntityTypeConfiguration<JobTitle>
{
    public void Configure(EntityTypeBuilder<JobTitle> b)
    {
        b.ToTable("job_titles");
        b.HasKey(x => x.Id);
        b.Property(x => x.Name).HasMaxLength(160).IsRequired();
        b.HasIndex(x => new { x.DepartmentId, x.Name }).IsUnique();
    }
}

internal sealed class AssetConfiguration : IEntityTypeConfiguration<ManagedAsset>
{
    public void Configure(EntityTypeBuilder<ManagedAsset> b)
    {
        b.ToTable("assets",t=>t.HasCheckConstraint("CK_asset_license_capacity","\"LicenseCapacity\" IS NULL OR \"LicenseCapacity\" >= 0"));
        b.HasKey(x => x.Id);
        b.Property(x => x.Name).HasMaxLength(180).IsRequired();
        b.Property(x => x.Environment).HasMaxLength(30).IsRequired();
    }
}

internal sealed class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> b)
    {
        b.ToTable("permissions");
        b.HasKey(x => x.Id);
        b.Property(x => x.Code).HasMaxLength(50).IsRequired();
        b.Property(x => x.Name).HasMaxLength(180).IsRequired();
        b.Property(x => x.Category).HasMaxLength(80).IsRequired();
        b.HasIndex(x => new { x.AssetId, x.Code }).IsUnique();
    }
}

internal sealed class AccessProfileConfiguration : IEntityTypeConfiguration<AccessProfile>
{
    public void Configure(EntityTypeBuilder<AccessProfile> b)
    {
        b.ToTable("access_profiles");
        b.HasKey(x => x.Id);
        b.Property(x => x.Name).HasMaxLength(160).IsRequired();
        b.HasIndex(x => new { x.AssetId, x.Name }).IsUnique();
    }
}

internal sealed class ProfilePermissionConfiguration : IEntityTypeConfiguration<ProfilePermission>
{
    public void Configure(EntityTypeBuilder<ProfilePermission> b)
    {
        b.ToTable("profile_permissions");
        b.HasKey(x => new { x.ProfileId, x.PermissionId });
    }
}

internal sealed class UserAccessConfiguration : IEntityTypeConfiguration<UserAccess>
{
    public void Configure(EntityTypeBuilder<UserAccess> b)
    {
        b.ToTable("user_accesses");
        b.HasKey(x => x.Id);
        b.Property(x => x.Scope).HasMaxLength(300).IsRequired();
        b.Property(x => x.Environment).HasMaxLength(30).IsRequired();
        b.HasIndex(x => new { x.UserId, x.AssetId, x.ProfileId, x.Scope, x.Environment });
    }
}

internal sealed class PermissionExceptionConfiguration : IEntityTypeConfiguration<UserPermissionException>
{
    public void Configure(EntityTypeBuilder<UserPermissionException> b)
    {
        b.ToTable("user_permission_exceptions");
        b.HasKey(x => x.Id);
        b.Property(x => x.Justification).HasMaxLength(1000).IsRequired();
        b.HasIndex(x => new { x.UserAccessId, x.PermissionId }).IsUnique();
    }
}

internal sealed class RequestConfiguration : IEntityTypeConfiguration<AccessRequest>
{
    public void Configure(EntityTypeBuilder<AccessRequest> b)
    {
        b.ToTable("access_requests");
        b.HasKey(x => x.Id);
        b.HasIndex(x => x.RenewalOfUserAccessId);
        b.HasOne<UserAccess>().WithMany().HasForeignKey(x => x.RenewalOfUserAccessId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.Scope).HasMaxLength(300).IsRequired();
        b.Property(x => x.Environment).HasMaxLength(30).IsRequired();
        b.Property(x => x.Justification).HasMaxLength(1000).IsRequired();
    }
}

internal sealed class ApprovalConfiguration : IEntityTypeConfiguration<AccessApproval>
{
    public void Configure(EntityTypeBuilder<AccessApproval> b)
    {
        b.ToTable("access_approvals");
        b.HasKey(x => x.Id);
        b.Property(x => x.Stage).HasMaxLength(80).IsRequired();
        b.Property(x => x.Comment).HasMaxLength(1000);
    }
}

internal sealed class ReviewConfiguration : IEntityTypeConfiguration<AccessReview>
{
    public void Configure(EntityTypeBuilder<AccessReview> b)
    {
        b.ToTable("access_reviews");
        b.HasKey(x => x.Id);
        b.Property(x => x.Decision).HasMaxLength(30);
        b.Property(x => x.Justification).HasMaxLength(1000);
        b.Property(x => x.DecidedBy).HasMaxLength(254);
        b.Property(x => x.RevocationExecutedBy).HasMaxLength(254);
        b.Property(x => x.UserName).HasMaxLength(200);
        b.Property(x => x.AssetName).HasMaxLength(180);
        b.Property(x => x.ProfileName).HasMaxLength(160);
        b.Property(x => x.Scope).HasMaxLength(300);
        b.Property(x => x.Environment).HasMaxLength(30);
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => new { x.CampaignId, x.UserAccessId }).IsUnique();
        b.HasOne<AccessReviewCampaign>().WithMany().HasForeignKey(x => x.CampaignId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class AuditConfiguration : IEntityTypeConfiguration<AuditEvent>
{
    public void Configure(EntityTypeBuilder<AuditEvent> b)
    {
        b.ToTable("audit_events");
        b.HasKey(x => x.Id);

        b.Property(x => x.Actor)
            .HasMaxLength(254)
            .IsRequired();

        b.Property(x => x.Action)
            .HasMaxLength(100)
            .IsRequired();

        b.Property(x => x.EntityType)
            .HasMaxLength(100)
            .IsRequired();

        b.Property(x => x.EntityId)
            .HasMaxLength(100)
            .IsRequired();

        b.Property(x => x.BeforeJson)
            .HasColumnType("jsonb");

        b.Property(x => x.AfterJson)
            .HasColumnType("jsonb");

        b.Property(x => x.Result)
            .HasMaxLength(20)
            .HasDefaultValue("SUCCESS")
            .IsRequired();

        b.Property(x => x.Description)
            .HasMaxLength(1000);

        b.Property(x => x.IpAddress)
            .HasMaxLength(64);

        b.Property(x => x.UserAgent)
            .HasMaxLength(1024);

        b.Property(x => x.CorrelationId)
            .HasMaxLength(100);

        b.HasIndex(x => x.CreatedAt);
        b.HasIndex(x => x.Actor);
        b.HasIndex(x => x.Action);
        b.HasIndex(x => x.EntityType);
        b.HasIndex(x => x.CorrelationId);
    }
}

internal sealed class ReviewCampaignConfiguration : IEntityTypeConfiguration<AccessReviewCampaign>
{
    public void Configure(EntityTypeBuilder<AccessReviewCampaign> b)
    {
        b.ToTable("access_review_campaigns");
        b.HasKey(x => x.Id);
        b.Property(x => x.Name).HasMaxLength(160).IsRequired();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasOne<UserAccount>().WithMany().HasForeignKey(x => x.ReviewerUserId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<ManagedAsset>().WithMany().HasForeignKey(x => x.AssetId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.ReviewerUserId, x.DueDate });
    }
}
