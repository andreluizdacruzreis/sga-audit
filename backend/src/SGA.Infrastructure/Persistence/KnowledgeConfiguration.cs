using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;
namespace SGA.Infrastructure.Persistence;
public sealed class KnowledgeArticleConfiguration : IEntityTypeConfiguration<KnowledgeArticle>
{
    public void Configure(EntityTypeBuilder<KnowledgeArticle> b)
    {
        b.ToTable("knowledge_articles", t => {
            t.HasCheckConstraint("CK_knowledge_kind", "\"Kind\" IN ('Article','Lesson')");
            t.HasCheckConstraint("CK_knowledge_state", "\"State\" IN ('Draft','Review','Published','Archived')");
            t.HasCheckConstraint("CK_knowledge_versions", "\"CurrentVersion\" >= 1 AND (\"PublishedVersion\" IS NULL OR \"PublishedVersion\" BETWEEN 1 AND \"CurrentVersion\")");
        });
        b.HasKey(x => x.Id); b.Property(x => x.Code).HasMaxLength(40).IsRequired(); b.Property(x => x.Kind).HasMaxLength(20).IsRequired();
        b.Property(x => x.State).HasMaxLength(20).IsRequired(); b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Code).IsUnique(); b.HasIndex(x => x.SourceTicketId).IsUnique(); b.HasIndex(x => x.SourceIncidentId).IsUnique();
        b.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<ServiceTicket>().WithMany().HasForeignKey(x => x.SourceTicketId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<SecurityIncident>().WithMany().HasForeignKey(x => x.SourceIncidentId).OnDelete(DeleteBehavior.Restrict);
    }
}
public sealed class KnowledgeVersionConfiguration : IEntityTypeConfiguration<KnowledgeVersion>
{
    public void Configure(EntityTypeBuilder<KnowledgeVersion> b)
    {
        b.ToTable("knowledge_versions",t=>{
            t.HasCheckConstraint("CK_knowledge_audience","\"Audience\" IN ('Internal','Department','Company')");
            t.HasCheckConstraint("CK_knowledge_privacy","\"PrivacyStatus\" IN ('NotAssessed','No','Yes')");
            t.HasCheckConstraint("CK_knowledge_action","\"ActionStatus\" IN ('Pending','InProgress','Completed')");
        }); b.HasKey(x => x.Id); b.HasIndex(x => new { x.ArticleId, x.Number }).IsUnique();
        b.Property(x=>x.Title).HasMaxLength(180).IsRequired(); b.Property(x=>x.Problem).HasMaxLength(8000).IsRequired(); b.Property(x=>x.Cause).HasMaxLength(4000).IsRequired();
        b.Property(x=>x.Solution).HasMaxLength(12000).IsRequired(); b.Property(x=>x.Keywords).HasMaxLength(300).IsRequired(); b.Property(x=>x.Audience).HasMaxLength(20).IsRequired();
        b.Property(x=>x.ActionPlan).HasMaxLength(6000).IsRequired(); b.Property(x=>x.VerificationPlan).HasMaxLength(3000).IsRequired(); b.Property(x=>x.PrivacyStatus).HasMaxLength(20).IsRequired();
        b.Property(x=>x.PrivacyAssessment).HasMaxLength(3000).IsRequired(); b.Property(x=>x.VerificationEvidence).HasMaxLength(3000).IsRequired(); b.Property(x=>x.ActionStatus).HasMaxLength(20).IsRequired();
        b.HasOne<KnowledgeArticle>().WithMany().HasForeignKey(x=>x.ArticleId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<TicketCategory>().WithMany().HasForeignKey(x=>x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<UserAccount>().WithMany().HasForeignKey(x=>x.ActionOwnerId).OnDelete(DeleteBehavior.Restrict);
    }
}
public sealed class TicketKnowledgeLinkConfiguration : IEntityTypeConfiguration<TicketKnowledgeLink>
{
    public void Configure(EntityTypeBuilder<TicketKnowledgeLink> b)
    {
        b.ToTable("ticket_knowledge_links"); b.HasKey(x=>x.Id); b.HasIndex(x=>new{x.TicketId,x.VersionId}).IsUnique();
        b.HasOne<ServiceTicket>().WithMany().HasForeignKey(x=>x.TicketId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<KnowledgeVersion>().WithMany().HasForeignKey(x=>x.VersionId).OnDelete(DeleteBehavior.Restrict);
    }
}
