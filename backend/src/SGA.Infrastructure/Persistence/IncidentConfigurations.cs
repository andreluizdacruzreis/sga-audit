using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;
namespace SGA.Infrastructure.Persistence;
internal sealed class SecurityIncidentConfiguration : IEntityTypeConfiguration<SecurityIncident>
{
    public void Configure(EntityTypeBuilder<SecurityIncident> b)
    {
        b.ToTable("security_incidents",t=>{
            t.HasCheckConstraint("CK_incidents_state","\"State\" IN ('New','Triage','Contained','Recovering','Resolved','Closed')");
            t.HasCheckConstraint("CK_incidents_severity","\"Severity\" IN ('Low','Medium','High','Critical')");
            t.HasCheckConstraint("CK_incidents_category","\"Category\" IN ('UnauthorizedAccess','Malware','DataLeak','ServiceOutage','Phishing','LostDevice','BackupFailure','Other')");
            t.HasCheckConstraint("CK_incidents_dates","\"OccurredAt\" <= \"ReportedAt\" AND \"ResponseDueAt\" >= \"ReportedAt\" AND \"ResolutionDueAt\" >= \"ResponseDueAt\" AND \"ReopenCount\" >= 0");
        });b.HasKey(x=>x.Id);b.Property(x=>x.SourceCategorySnapshot).HasMaxLength(100).IsRequired();b.HasOne<ServiceTicket>().WithMany().HasForeignKey(x=>x.SourceTicketId).OnDelete(DeleteBehavior.Restrict);b.HasIndex(x=>x.SourceTicketId).IsUnique();b.Property(x=>x.Code).HasMaxLength(50).IsRequired();b.HasIndex(x=>x.Code).IsUnique();b.Property(x=>x.Revision).IsConcurrencyToken();
        b.Property(x=>x.Title).HasMaxLength(200).IsRequired();b.Property(x=>x.Category).HasMaxLength(40).IsRequired();b.Property(x=>x.Severity).HasMaxLength(20).IsRequired();b.Property(x=>x.State).HasMaxLength(20).IsRequired();
        b.Property(x=>x.Description).HasMaxLength(4000).IsRequired();b.Property(x=>x.AffectedScope).HasMaxLength(2000).IsRequired();b.Property(x=>x.NotificationAssessment).HasMaxLength(3000).IsRequired();
        b.Property(x=>x.RootCause).HasMaxLength(3000).IsRequired();b.Property(x=>x.CorrectiveActions).HasMaxLength(3000).IsRequired();b.Property(x=>x.LessonsLearned).HasMaxLength(3000).IsRequired();b.Property(x=>x.ResolutionEvidence).HasMaxLength(2000).IsRequired();
        b.HasOne<UserAccount>().WithMany().HasForeignKey(x=>x.OwnerUserId).OnDelete(DeleteBehavior.Restrict);b.HasOne<UserAccount>().WithMany().HasForeignKey(x=>x.AffectedUserId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<ManagedAsset>().WithMany().HasForeignKey(x=>x.AssetId).OnDelete(DeleteBehavior.Restrict);b.HasOne<GovernanceDocumentVersion>().WithMany().HasForeignKey(x=>x.DocumentVersionId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x=>new{x.State,x.ResolutionDueAt});b.HasIndex(x=>x.ReportedAt);
    }
}
internal sealed class IncidentTimelineConfiguration : IEntityTypeConfiguration<IncidentTimelineEntry>
{
    public void Configure(EntityTypeBuilder<IncidentTimelineEntry> b)
    {
        b.ToTable("incident_timeline");b.HasKey(x=>x.Id);b.Property(x=>x.Kind).HasMaxLength(50).IsRequired();b.Property(x=>x.FromState).HasMaxLength(20).IsRequired();b.Property(x=>x.ToState).HasMaxLength(20).IsRequired();
        b.Property(x=>x.Description).HasMaxLength(4000).IsRequired();b.Property(x=>x.SnapshotJson).HasColumnType("jsonb").IsRequired();b.HasOne<SecurityIncident>().WithMany().HasForeignKey(x=>x.IncidentId).OnDelete(DeleteBehavior.Restrict);b.HasIndex(x=>new{x.IncidentId,x.CreatedAt});
    }
}
internal sealed class IncidentEvidenceConfiguration : IEntityTypeConfiguration<IncidentEvidence>
{
    public void Configure(EntityTypeBuilder<IncidentEvidence> b)
    {
        b.ToTable("incident_evidence",t=>{t.HasCheckConstraint("CK_incident_evidence_size","\"Size\" > 0 AND \"Size\" <= 10485760 AND octet_length(\"Content\") = \"Size\"");t.HasCheckConstraint("CK_incident_evidence_media","\"MediaType\" IN ('application/pdf','image/png','image/jpeg','text/plain','text/csv')");});b.HasKey(x=>x.Id);
        b.Property(x=>x.FileName).HasMaxLength(100).IsRequired();b.Property(x=>x.OriginalFileName).HasMaxLength(160).IsRequired();b.Property(x=>x.MediaType).HasMaxLength(80).IsRequired();b.Property(x=>x.Content).HasColumnType("bytea").IsRequired();b.Property(x=>x.Sha256).HasMaxLength(64).IsRequired();b.Property(x=>x.Description).HasMaxLength(1000).IsRequired();b.Property(x=>x.VoidReason).HasMaxLength(1000).IsRequired();
        b.HasOne<SecurityIncident>().WithMany().HasForeignKey(x=>x.IncidentId).OnDelete(DeleteBehavior.Restrict);b.HasIndex(x=>new{x.IncidentId,x.Sha256}).IsUnique().HasFilter("\"Voided\" = false");
    }
}
