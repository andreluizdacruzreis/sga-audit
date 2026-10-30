using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;
namespace SGA.Infrastructure.Persistence;
public sealed class TicketHrConfiguration : IEntityTypeConfiguration<TicketHrMovement>
{
 public void Configure(EntityTypeBuilder<TicketHrMovement> b)
 {
  b.ToTable("ticket_hr_movements",t=>{
   t.HasCheckConstraint("CK_hr_action","\"Action\" IN ('Offboarding','Leave')");
   t.HasCheckConstraint("CK_hr_state","\"State\" IN ('Pending','Applied','Cancelled')");
   t.HasCheckConstraint("CK_hr_period","\"LeaveEndDate\" IS NULL OR (\"Action\"='Leave' AND \"LeaveEndDate\" >= \"EffectiveDate\")");
  });b.HasKey(x=>x.Id);b.HasIndex(x=>x.TicketId).IsUnique();b.HasIndex(x=>new{x.State,x.EffectiveDate});b.Property(x=>x.Revision).IsConcurrencyToken();
  b.Property(x=>x.Action).HasMaxLength(20).IsRequired();b.Property(x=>x.State).HasMaxLength(20).IsRequired();b.Property(x=>x.EmployeeName).HasMaxLength(200).IsRequired();b.Property(x=>x.EmployeeEmail).HasMaxLength(254).IsRequired();b.Property(x=>x.CancellationReason).HasMaxLength(1000);
  b.HasOne<ServiceTicket>().WithMany().HasForeignKey(x=>x.TicketId).OnDelete(DeleteBehavior.Restrict);b.HasOne<UserAccount>().WithMany().HasForeignKey(x=>x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
 }
}
