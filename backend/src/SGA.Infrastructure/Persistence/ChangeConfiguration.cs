using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;
namespace SGA.Infrastructure.Persistence;
public sealed class ChangeConfiguration:IEntityTypeConfiguration<ChangeRequest>,IEntityTypeConfiguration<ChangeEntry>
{
 public void Configure(EntityTypeBuilder<ChangeRequest> b){
 b.ToTable("change_requests",t=>{t.HasCheckConstraint("CK_change_state","\"State\" IN ('Draft','PendingApproval','Approved','Scheduled','Executing','PendingValidation','Closed','Rejected','Cancelled')");t.HasCheckConstraint("CK_change_window","\"WindowEnd\" > \"WindowStart\"");t.HasCheckConstraint("CK_change_risk","\"Impact\" BETWEEN 1 AND 3 AND \"Likelihood\" BETWEEN 1 AND 3");t.HasCheckConstraint("CK_change_separation","\"ApproverUserId\" <> \"RequesterUserId\" AND \"ApproverUserId\" <> \"OwnerUserId\" AND \"ValidatorUserId\" <> \"OwnerUserId\"");});b.HasKey(x=>x.Id);b.HasIndex(x=>x.Code).IsUnique();b.HasIndex(x=>new{x.DepartmentId,x.State,x.WindowStart});b.HasIndex(x=>new{x.AssetId,x.Environment,x.WindowStart});b.Property(x=>x.Revision).IsConcurrencyToken();b.Ignore(x=>x.NeedsRiskApproval);
 foreach(var name in new[]{nameof(ChangeRequest.State),nameof(ChangeRequest.Risk),nameof(ChangeRequest.Type),nameof(ChangeRequest.Category),nameof(ChangeRequest.Environment),nameof(ChangeRequest.Outcome)})b.Property(name).HasMaxLength(40);
 b.Property(x=>x.Code).HasMaxLength(40);b.Property(x=>x.Title).HasMaxLength(180);
 foreach(var name in new[]{nameof(ChangeRequest.Description),nameof(ChangeRequest.ExecutionPlan),nameof(ChangeRequest.RollbackPlan),nameof(ChangeRequest.CompletionEvidence),nameof(ChangeRequest.ValidationEvidence),nameof(ChangeRequest.BackupEvidence)})b.Property(name).HasMaxLength(4000);
 foreach(var name in new[]{nameof(ChangeRequest.BusinessReason),nameof(ChangeRequest.AffectedScope),nameof(ChangeRequest.RiskAssessment),nameof(ChangeRequest.BackupPlan),nameof(ChangeRequest.ValidationPlan),nameof(ChangeRequest.CommunicationPlan),nameof(ChangeRequest.EmergencyReason)})b.Property(name).HasMaxLength(2000);
 b.HasOne<Department>().WithMany().HasForeignKey(x=>x.DepartmentId).OnDelete(DeleteBehavior.Restrict);b.HasOne<ManagedAsset>().WithMany().HasForeignKey(x=>x.AssetId).OnDelete(DeleteBehavior.Restrict);b.HasOne<ServiceTicket>().WithMany().HasForeignKey(x=>x.SourceTicketId).OnDelete(DeleteBehavior.Restrict);
 foreach(var name in new[]{nameof(ChangeRequest.RequesterUserId),nameof(ChangeRequest.OwnerUserId),nameof(ChangeRequest.ApproverUserId),nameof(ChangeRequest.ValidatorUserId),nameof(ChangeRequest.ApprovedBy),nameof(ChangeRequest.RiskApprovedBy)})b.HasOne<UserAccount>().WithMany().HasForeignKey(name).OnDelete(DeleteBehavior.Restrict);
 }
 public void Configure(EntityTypeBuilder<ChangeEntry> b){b.ToTable("change_entries");b.HasKey(x=>x.Id);b.HasIndex(x=>new{x.ChangeId,x.CreatedAt});b.Property(x=>x.Kind).HasMaxLength(40);b.Property(x=>x.Description).HasMaxLength(9000);b.Property(x=>x.EvidenceUrl).HasMaxLength(2000);b.HasOne<ChangeRequest>().WithMany().HasForeignKey(x=>x.ChangeId).OnDelete(DeleteBehavior.Restrict);}
}
