using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;
namespace SGA.Infrastructure.Persistence;
public sealed class SoftwareCatalogConfiguration : IEntityTypeConfiguration<SoftwareCatalogEntry>
{
 public void Configure(EntityTypeBuilder<SoftwareCatalogEntry> b)
 {
  b.ToTable("software_catalog",t=>{t.HasCheckConstraint("CK_software_catalog_state","\"State\" IN ('Approved','UnderReview','Prohibited')");t.HasCheckConstraint("CK_software_catalog_decision","\"State\" = 'UnderReview' OR (\"EvaluatedAt\" IS NOT NULL AND \"EvaluatedByUserId\" IS NOT NULL AND length(\"DecisionReason\") > 0)");});b.HasKey(x=>x.Id);
  b.Property(x=>x.Name).HasMaxLength(180).IsRequired();b.Property(x=>x.Publisher).HasMaxLength(180).IsRequired();b.Property(x=>x.NormalizedName).HasMaxLength(360).IsRequired();b.Property(x=>x.NormalizedPublisher).HasMaxLength(360).IsRequired();b.HasIndex(x=>new{x.NormalizedName,x.NormalizedPublisher}).IsUnique();
  b.Property(x=>x.Versions).HasMaxLength(500).IsRequired();b.Property(x=>x.Purpose).HasMaxLength(2000).IsRequired();b.Property(x=>x.Licensing).HasMaxLength(500).IsRequired();b.Property(x=>x.Conditions).HasMaxLength(2000).IsRequired();b.Property(x=>x.OfficialUrl).HasMaxLength(1000).IsRequired();b.Property(x=>x.EvidenceUrl).HasMaxLength(1000).IsRequired();b.Property(x=>x.DecisionReason).HasMaxLength(2000).IsRequired();b.Property(x=>x.State).HasMaxLength(20).IsRequired();b.Property(x=>x.EvaluatorName).HasMaxLength(200).IsRequired();b.Property(x=>x.Revision).IsConcurrencyToken();b.HasIndex(x=>new{x.State,x.ReviewOn});
  b.HasOne<UserAccount>().WithMany().HasForeignKey(x=>x.ResponsibleUserId).OnDelete(DeleteBehavior.Restrict);b.HasOne<UserAccount>().WithMany().HasForeignKey(x=>x.EvaluatedByUserId).OnDelete(DeleteBehavior.Restrict);
 }
}
public sealed class SoftwareCatalogHistoryConfiguration : IEntityTypeConfiguration<SoftwareCatalogHistory>
{
 public void Configure(EntityTypeBuilder<SoftwareCatalogHistory> b){b.ToTable("software_catalog_history");b.HasKey(x=>x.Id);b.Property(x=>x.Action).HasMaxLength(40).IsRequired();b.Property(x=>x.Reason).HasMaxLength(2000).IsRequired();b.Property(x=>x.BeforeJson).IsRequired();b.Property(x=>x.AfterJson).IsRequired();b.HasOne<SoftwareCatalogEntry>().WithMany().HasForeignKey(x=>x.SoftwareId).OnDelete(DeleteBehavior.Restrict);b.HasIndex(x=>new{x.SoftwareId,x.CreatedAt});}
}
