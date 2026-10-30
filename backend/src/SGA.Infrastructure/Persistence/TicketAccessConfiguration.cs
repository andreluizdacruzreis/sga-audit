using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;
namespace SGA.Infrastructure.Persistence;
public sealed class TicketAccessConfiguration:IEntityTypeConfiguration<TicketAccessPlan>,IEntityTypeConfiguration<TicketAccessItem>
{
 public void Configure(EntityTypeBuilder<TicketAccessPlan> b){
 b.ToTable("ticket_access_plans",t=>t.HasCheckConstraint("CK_access_plan_state","\"State\" IN ('PendingApproval','Approved','Rejected','Cancelled','Provisioned')"));b.HasKey(x=>x.Id);b.HasIndex(x=>x.TicketId).IsUnique();b.HasIndex(x=>new{x.DepartmentId,x.State});b.Property(x=>x.State).HasMaxLength(30);b.Property(x=>x.DecisionReason).HasMaxLength(1000);b.Property(x=>x.Revision).IsConcurrencyToken();
 b.HasOne<ServiceTicket>().WithMany().HasForeignKey(x=>x.TicketId).OnDelete(DeleteBehavior.Restrict);b.HasOne<UserAccount>().WithMany().HasForeignKey(x=>x.EmployeeId).OnDelete(DeleteBehavior.Restrict);b.HasOne<UserAccount>().WithMany().HasForeignKey(x=>x.ApprovedBy).OnDelete(DeleteBehavior.Restrict);b.HasOne<Department>().WithMany().HasForeignKey(x=>x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
 }
 public void Configure(EntityTypeBuilder<TicketAccessItem> b){b.ToTable("ticket_access_items");b.HasKey(x=>x.Id);b.HasIndex(x=>x.AccessRequestId).IsUnique();b.HasOne<TicketAccessPlan>().WithMany().HasForeignKey(x=>x.PlanId).OnDelete(DeleteBehavior.Restrict);b.HasOne<AccessRequest>().WithMany().HasForeignKey(x=>x.AccessRequestId).OnDelete(DeleteBehavior.Restrict);b.HasOne<UserAccess>().WithMany().HasForeignKey(x=>x.UserAccessId).OnDelete(DeleteBehavior.Restrict);}
}
