using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;
namespace SGA.Infrastructure.Persistence;
public sealed class TicketCategoryConfiguration:IEntityTypeConfiguration<TicketCategory>
{
    public void Configure(EntityTypeBuilder<TicketCategory> b){
        b.Property(x=>x.HrAction).HasMaxLength(20).IsRequired();
        b.ToTable("ticket_categories",t=>{
            t.HasCheckConstraint("CK_ticket_category_hr","\"HrAction\" IN ('None','Offboarding','Leave') AND (\"HrAction\" = 'None' OR (\"DepartmentId\" IS NOT NULL AND NOT \"CreatesIncident\"))");
            t.HasCheckConstraint("CK_ticket_category_access","NOT \"AccessOnboarding\" OR (\"DepartmentId\" IS NOT NULL AND \"HrAction\" = 'None' AND NOT \"CreatesIncident\")");
            t.HasCheckConstraint("CK_ticket_category_order","\"DisplayOrder\" >= 0 AND \"DisplayOrder\" <= 9999");
            t.HasCheckConstraint("CK_ticket_category_automation","NOT \"CreatesIncident\" OR \"IncidentOwnerUserId\" IS NOT NULL");
        });b.HasKey(x=>x.Id);b.Property(x=>x.Name).HasMaxLength(100).IsRequired();b.Property(x=>x.NameKey).HasMaxLength(200).IsRequired();b.HasIndex(x=>x.NameKey).IsUnique();
        b.Property(x=>x.Description).HasMaxLength(500).IsRequired();b.Property(x=>x.IncidentCategory).HasMaxLength(40).IsRequired();b.Property(x=>x.IncidentSeverity).HasMaxLength(20).IsRequired();b.Property(x=>x.Revision).IsConcurrencyToken();
        b.HasOne<Department>().WithMany().HasForeignKey(x=>x.DepartmentId).OnDelete(DeleteBehavior.Restrict);b.HasOne<UserAccount>().WithMany().HasForeignKey(x=>x.IncidentOwnerUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
