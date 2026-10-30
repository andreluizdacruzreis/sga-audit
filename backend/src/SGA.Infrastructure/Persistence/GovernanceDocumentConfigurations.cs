using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;
namespace SGA.Infrastructure.Persistence;
internal sealed class GovernanceDocumentConfiguration : IEntityTypeConfiguration<GovernanceDocument>
{
    public void Configure(EntityTypeBuilder<GovernanceDocument> b)
    {
        b.ToTable("governance_documents",t=>t.HasCheckConstraint("CK_governance_documents_kind","\"Kind\" IN ('Policy','POP','Standard','Plan','Manual','WorkInstruction')"));b.HasKey(x=>x.Id);
        b.Property(x=>x.Code).HasMaxLength(80).IsRequired();b.HasIndex(x=>x.Code).IsUnique();b.Property(x=>x.Kind).HasMaxLength(30).IsRequired();
    }
}
internal sealed class GovernanceDocumentVersionConfiguration : IEntityTypeConfiguration<GovernanceDocumentVersion>
{
    public void Configure(EntityTypeBuilder<GovernanceDocumentVersion> b)
    {
        b.ToTable("governance_document_versions",t=>{
            t.HasCheckConstraint("CK_gov_versions_dates","\"ReviewOn\" >= \"EffectiveOn\" AND \"Number\" > 0");
            t.HasCheckConstraint("CK_gov_versions_state","\"State\" IN ('Draft','InReview','Published','Obsolete')");
            t.HasCheckConstraint("CK_gov_versions_classification","\"Classification\" IN ('Public','Internal','Confidential','Restricted')");
            t.HasCheckConstraint("CK_gov_versions_approval","\"OwnerUserId\" <> \"ApproverUserId\"");
        });b.HasKey(x=>x.Id);b.Property(x=>x.Revision).IsConcurrencyToken();
        b.Property(x=>x.Title).HasMaxLength(200).IsRequired();b.Property(x=>x.Category).HasMaxLength(120).IsRequired();b.Property(x=>x.Summary).HasMaxLength(3000).IsRequired();
        b.Property(x=>x.Classification).HasMaxLength(30).IsRequired();b.Property(x=>x.State).HasMaxLength(20).IsRequired();
        b.Property(x=>x.OfficialUrl).HasMaxLength(1500).IsRequired();b.Property(x=>x.ChangeNotes).HasMaxLength(2000).IsRequired();
        b.Property(x=>x.LastDecisionReason).HasMaxLength(1000).IsRequired();b.Property(x=>x.ObsoleteReason).HasMaxLength(1000).IsRequired();b.Property(x=>x.PublishedBy).HasMaxLength(254).IsRequired();
        b.HasOne<GovernanceDocument>().WithMany().HasForeignKey(x=>x.DocumentId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<GovernanceDocument>().WithMany().HasForeignKey(x=>x.PolicyDocumentId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<UserAccount>().WithMany().HasForeignKey(x=>x.OwnerUserId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<UserAccount>().WithMany().HasForeignKey(x=>x.ApproverUserId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<UserAccount>().WithMany().HasForeignKey(x=>x.SubmittedByUserId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x=>new{x.DocumentId,x.Number}).IsUnique();
        b.HasIndex(x=>x.DocumentId,"IX_gov_versions_one_draft").IsUnique().HasFilter("\"State\" IN ('Draft','InReview')");
        b.HasIndex(x=>x.DocumentId,"IX_gov_versions_one_published").IsUnique().HasFilter("\"State\" = 'Published'").HasDatabaseName("IX_gov_versions_one_published");
        b.HasIndex(x=>new{x.State,x.ReviewOn});
    }
}
internal sealed class GovernanceDocumentFileConfiguration : IEntityTypeConfiguration<GovernanceDocumentFile>
{
    public void Configure(EntityTypeBuilder<GovernanceDocumentFile> b)
    {
        b.ToTable("governance_document_files",t=>t.HasCheckConstraint("CK_gov_files_size","\"Size\" > 0 AND \"Size\" <= 10485760 AND octet_length(\"Content\") = \"Size\""));b.HasKey(x=>x.Id);
        b.Property(x=>x.OriginalFileName).HasMaxLength(160).IsRequired();b.Property(x=>x.Sha256).HasMaxLength(64).IsRequired();b.Property(x=>x.Content).HasColumnType("bytea").IsRequired();
        b.HasIndex(x=>x.VersionId).IsUnique().HasFilter("\"IsCurrent\" = true");b.HasOne<GovernanceDocumentVersion>().WithMany().HasForeignKey(x=>x.VersionId).OnDelete(DeleteBehavior.Restrict);
    }
}
