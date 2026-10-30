using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;
namespace SGA.Infrastructure.Persistence;
public sealed class TicketAlertConfiguration:IEntityTypeConfiguration<TicketSlaAlert>
{
 public void Configure(EntityTypeBuilder<TicketSlaAlert>b){b.ToTable("ticket_sla_alerts",t=>{t.HasCheckConstraint("CK_ticket_alert_stage","\"Stage\" IN ('Risk','Overdue','Escalated')");t.HasCheckConstraint("CK_ticket_alert_target","\"Target\" IN ('Response','Resolution')");});b.HasKey(x=>x.Id);b.HasIndex(x=>new{x.TicketId,x.CycleId,x.Target}).IsUnique();b.HasIndex(x=>new{x.Active,x.Stage});b.Property(x=>x.Target).HasMaxLength(20).IsRequired();b.Property(x=>x.Stage).HasMaxLength(20).IsRequired();b.Property(x=>x.CloseReason).HasMaxLength(40).IsRequired();b.Property(x=>x.RecipientIssues).HasMaxLength(500).IsRequired();b.HasOne<ServiceTicket>().WithMany().HasForeignKey(x=>x.TicketId).OnDelete(DeleteBehavior.Restrict);}
}
public sealed class TicketDeliveryConfiguration:IEntityTypeConfiguration<TicketSlaDelivery>
{
 public void Configure(EntityTypeBuilder<TicketSlaDelivery>b){b.ToTable("ticket_sla_deliveries");b.HasKey(x=>x.Id);b.HasIndex(x=>new{x.AlertId,x.UserId,x.Stage}).IsUnique();b.HasIndex(x=>new{x.UserId,x.ReadAt});b.Property(x=>x.Stage).HasMaxLength(20).IsRequired();b.Property(x=>x.RecipientRole).HasMaxLength(40).IsRequired();b.HasOne<TicketSlaAlert>().WithMany().HasForeignKey(x=>x.AlertId).OnDelete(DeleteBehavior.Restrict);b.HasOne<UserAccount>().WithMany().HasForeignKey(x=>x.UserId).OnDelete(DeleteBehavior.Restrict);}
}
public sealed class TicketMonitorConfiguration:IEntityTypeConfiguration<TicketSlaMonitor>
{public void Configure(EntityTypeBuilder<TicketSlaMonitor>b){b.ToTable("ticket_sla_monitor",t=>t.HasCheckConstraint("CK_ticket_monitor_single","\"Id\" = 1"));b.HasKey(x=>x.Id);b.Property(x=>x.ResultCode).HasMaxLength(40).IsRequired();}}
