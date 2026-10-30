using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;
namespace SGA.Infrastructure.Persistence;
internal sealed class DocumentAudienceConfiguration : IEntityTypeConfiguration<DocumentAudience>
{
 public void Configure(EntityTypeBuilder<DocumentAudience> b)
 {
  b.ToTable("document_audiences",t=>t.HasCheckConstraint("CK_document_audience_days","\"DueDays\" BETWEEN 1 AND 365"));b.HasKey(x=>x.Id);b.Property(x=>x.Revision).IsConcurrencyToken();
  b.HasIndex(x=>new{x.DocumentId,x.UserId}).IsUnique();b.HasOne<GovernanceDocument>().WithMany().HasForeignKey(x=>x.DocumentId).OnDelete(DeleteBehavior.Restrict);b.HasOne<UserAccount>().WithMany().HasForeignKey(x=>x.UserId).OnDelete(DeleteBehavior.Restrict);
 }
}
internal sealed class DocumentAcknowledgementConfiguration : IEntityTypeConfiguration<DocumentAcknowledgement>
{
 public void Configure(EntityTypeBuilder<DocumentAcknowledgement> b)
 {
  b.ToTable("document_acknowledgements",t=>{
   t.HasCheckConstraint("CK_document_ack_state","\"State\" IN ('Pending','Acknowledged','Cancelled','Superseded')");
   t.HasCheckConstraint("CK_document_ack_confirmation","(\"State\" = 'Acknowledged' AND \"AcknowledgedAt\" IS NOT NULL AND \"ViewedAt\" IS NOT NULL AND length(\"Statement\") > 0) OR (\"State\" <> 'Acknowledged' AND \"AcknowledgedAt\" IS NULL)");
  });b.HasKey(x=>x.Id);b.Property(x=>x.Revision).IsConcurrencyToken();b.Property(x=>x.UserName).HasMaxLength(200).IsRequired();b.Property(x=>x.UserEmail).HasMaxLength(254).IsRequired();b.Property(x=>x.State).HasMaxLength(20).IsRequired();b.Property(x=>x.Statement).HasMaxLength(1000).IsRequired();b.Property(x=>x.ClosureReason).HasMaxLength(1000).IsRequired();
  b.HasIndex(x=>new{x.VersionId,x.UserId}).IsUnique().HasFilter("\"State\" IN ('Pending','Acknowledged')");b.HasIndex(x=>new{x.UserId,x.State,x.DueOn});
  b.HasOne<DocumentAudience>().WithMany().HasForeignKey(x=>x.AudienceId).OnDelete(DeleteBehavior.Restrict);b.HasOne<GovernanceDocumentVersion>().WithMany().HasForeignKey(x=>x.VersionId).OnDelete(DeleteBehavior.Restrict);b.HasOne<UserAccount>().WithMany().HasForeignKey(x=>x.UserId).OnDelete(DeleteBehavior.Restrict);
 }
}
