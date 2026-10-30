using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;
namespace SGA.Infrastructure.Persistence;
internal sealed class NotebookConfiguration : IEntityTypeConfiguration<Notebook>
{
    public void Configure(EntityTypeBuilder<Notebook> b)
    {
        b.ToTable("notebooks", t => {
            t.HasCheckConstraint("CK_notebook_acquisition","(\"PurchaseCost\" IS NULL OR \"PurchaseCost\" >= 0) AND (\"PurchasedOn\" IS NULL OR \"WarrantyUntil\" IS NULL OR \"WarrantyUntil\" >= \"PurchasedOn\")");
            t.HasCheckConstraint("CK_notebook_criticality", "\"Criticality\" IN ('Unclassified','Low','Medium','High','Critical')");
            t.HasCheckConstraint("CK_notebook_classification", "\"InformationClassification\" IN ('Unclassified','Public','Internal','Confidential','Restricted')");
        }); b.HasKey(x => x.Id);
        b.Property(x => x.EquipmentType).HasMaxLength(30).HasDefaultValue("Notebook").IsRequired();
        b.Property(x => x.Location).HasMaxLength(180).HasDefaultValue("").IsRequired();
        b.Property(x => x.Criticality).HasMaxLength(30).HasDefaultValue("Unclassified").IsRequired();
        b.Property(x => x.InformationClassification).HasMaxLength(30).HasDefaultValue("Unclassified").IsRequired();
        b.HasOne<Department>().WithMany().HasForeignKey(x => x.ManagingDepartmentId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<UserAccount>().WithMany().HasForeignKey(x => x.AssetOwnerUserId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x=>x.Supplier).HasMaxLength(180).HasDefaultValue("").IsRequired();
        b.Property(x=>x.PurchaseReference).HasMaxLength(300).HasDefaultValue("").IsRequired();
        b.Property(x=>x.PurchaseCost).HasPrecision(18,2);
        b.Property(x => x.AssetTag).HasMaxLength(80).IsRequired();
        b.Property(x => x.SerialNumber).HasMaxLength(120).IsRequired();
        b.Property(x => x.Manufacturer).HasMaxLength(120).IsRequired();
        b.Property(x => x.Model).HasMaxLength(160).IsRequired();
        b.Property(x => x.Hostname).HasMaxLength(160).IsRequired();
        b.Property(x => x.Notes).HasMaxLength(2000).IsRequired();
        b.Property(x => x.Status).HasMaxLength(30).IsRequired();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.AssetTag).IsUnique(); b.HasIndex(x => x.SerialNumber).IsUnique();
    }
}
internal sealed class NotebookCustodyConfiguration : IEntityTypeConfiguration<NotebookCustody>
{
    public void Configure(EntityTypeBuilder<NotebookCustody> b)
    {
        b.ToTable("notebook_custodies", t => {
            t.HasCheckConstraint("CK_notebook_custody_return_date", "\"ReturnedOn\" IS NULL OR \"ReturnedOn\" >= \"DeliveredOn\"");
            t.HasCheckConstraint("CK_notebook_custody_expected_date", "\"ExpectedReturnOn\" IS NULL OR \"ExpectedReturnOn\" >= \"DeliveredOn\"");
        }); b.HasKey(x => x.Id);
        b.Property(x => x.EquipmentType).HasMaxLength(30).HasDefaultValue("Notebook").IsRequired();
        b.Property(x => x.EquipmentLocation).HasMaxLength(180).HasDefaultValue("").IsRequired();
        b.HasOne<ServiceTicket>().WithMany().HasForeignKey(x=>x.ReturnSourceTicketId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<ServiceTicket>().WithMany().HasForeignKey(x=>x.SourceTicketId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.UserName).HasMaxLength(200).IsRequired();
        b.Property(x => x.UserEmail).HasMaxLength(254).IsRequired();
        b.Property(x => x.DeliveryCondition).HasMaxLength(1000).IsRequired();
        b.Property(x => x.Accessories).HasMaxLength(1000).IsRequired();
        b.Property(x => x.DeliveryNotes).HasMaxLength(2000).IsRequired();
        b.Property(x => x.ReturnCondition).HasMaxLength(1000);
        b.Property(x => x.ReturnedAccessories).HasMaxLength(1000);
        b.Property(x => x.ReturnNotes).HasMaxLength(2000);
        b.HasOne<Notebook>().WithMany().HasForeignKey(x => x.NotebookId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<UserAccount>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => x.NotebookId).IsUnique().HasFilter("\"ReturnedOn\" IS NULL");
        b.HasIndex(x => new { x.NotebookId, x.DeliveredOn });
        b.HasIndex(x => new { x.UserId, x.DeliveredOn });
    }
}
