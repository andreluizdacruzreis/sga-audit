using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;
namespace SGA.Infrastructure.Persistence;
public sealed class TicketSlaConfiguration:IEntityTypeConfiguration<TicketSlaPolicy>
{
 public void Configure(EntityTypeBuilder<TicketSlaPolicy>b){
 b.ToTable("ticket_sla_policies",t=>{t.HasCheckConstraint("CK_sla_alert_intervals","NOT \"AlertsEnabled\" OR (\"WarningMinutes\" BETWEEN 1 AND 525600 AND \"EscalationMinutes\" BETWEEN 1 AND 525600)");t.HasCheckConstraint("CK_sla_minutes","\"ResponseMinutes\" BETWEEN 1 AND 525600 AND \"ResolutionMinutes\" BETWEEN \"ResponseMinutes\" AND 525600");t.HasCheckConstraint("CK_sla_scope","NOT (\"DepartmentId\" IS NOT NULL AND \"CategoryId\" IS NOT NULL)");t.HasCheckConstraint("CK_sla_priority","\"Priority\" IN ('Low','Normal','High','Critical')");});
 b.HasOne<TicketBusinessCalendar>().WithMany().HasForeignKey(x=>x.CalendarId).OnDelete(DeleteBehavior.Restrict);b.HasKey(x=>x.Id);b.Property(x=>x.Name).HasMaxLength(120).IsRequired();b.Property(x=>x.ScopeKey).HasMaxLength(80).IsRequired();b.Property(x=>x.Priority).HasMaxLength(20).IsRequired();b.Property(x=>x.Revision).IsConcurrencyToken();b.HasIndex(x=>new{x.ScopeKey,x.Priority}).IsUnique();b.HasOne<Department>().WithMany().HasForeignKey(x=>x.DepartmentId).OnDelete(DeleteBehavior.Restrict);b.HasOne<TicketCategory>().WithMany().HasForeignKey(x=>x.CategoryId).OnDelete(DeleteBehavior.Restrict);
 }
}
