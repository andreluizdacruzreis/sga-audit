using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;
namespace SGA.Infrastructure.Persistence;
internal sealed class TicketEquipmentConfiguration : IEntityTypeConfiguration<TicketEquipmentAllocation> {
 public void Configure(EntityTypeBuilder<TicketEquipmentAllocation> b) {
  b.ToTable("ticket_equipment_allocations",t=> {
   t.HasCheckConstraint("CK_ticket_equipment_state", "\"State\" IN ('Reserved','Delivered','Cancelled')");
   t.HasCheckConstraint("CK_ticket_equipment_delivery", "(\"State\" = 'Delivered' AND \"CustodyId\" IS NOT NULL AND \"DeliveredAt\" IS NOT NULL) OR (\"State\" <> 'Delivered' AND \"CustodyId\" IS NULL AND \"DeliveredAt\" IS NULL)");
  }); b.HasKey(x=>x.Id);b.Property(x=>x.Revision).IsConcurrencyToken();
  b.Property(x=>x.EmployeeName).HasMaxLength(200);b.Property(x=>x.EmployeeEmail).HasMaxLength(254);
  b.Property(x=>x.AssetTag).HasMaxLength(80);b.Property(x=>x.SerialNumber).HasMaxLength(120);b.Property(x=>x.EquipmentType).HasMaxLength(30);b.Property(x=>x.Model).HasMaxLength(300);
  b.Property(x=>x.State).HasMaxLength(30);b.Property(x=>x.DecisionReason).HasMaxLength(1000);
  b.HasOne<ServiceTicket>().WithMany().HasForeignKey(x=>x.TicketId).OnDelete(DeleteBehavior.Restrict);
  b.HasOne<Notebook>().WithMany().HasForeignKey(x=>x.NotebookId).OnDelete(DeleteBehavior.Restrict);
  b.HasOne<UserAccount>().WithMany().HasForeignKey(x=>x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
  b.HasOne<NotebookCustody>().WithMany().HasForeignKey(x=>x.CustodyId).OnDelete(DeleteBehavior.Restrict);
  b.HasIndex(x=>x.NotebookId).IsUnique().HasFilter("\"State\" = 'Reserved'");
  b.HasIndex(x=>x.CustodyId).IsUnique();b.HasIndex(x=>new{x.TicketId,x.State});b.HasIndex(x=>new{x.EmployeeId,x.CreatedAt});
 }
}
