using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;
namespace SGA.Infrastructure.Persistence;
internal sealed class AssetMaintenanceConfiguration : IEntityTypeConfiguration<AssetMaintenance>
{
 public void Configure(EntityTypeBuilder<AssetMaintenance> b){
  b.ToTable("asset_maintenances",t=>{t.HasCheckConstraint("CK_asset_maintenance_state","\"State\" IN ('InProgress','AwaitingInspection','Completed','Cancelled')");t.HasCheckConstraint("CK_asset_maintenance_cost","\"Cost\" >= 0");t.HasCheckConstraint("CK_asset_maintenance_dates","\"ExpectedOn\" >= \"StartedOn\" AND (\"ServicedOn\" IS NULL OR \"ServicedOn\" >= \"StartedOn\")");t.HasCheckConstraint("CK_asset_maintenance_reviewer","\"State\" <> 'Completed' OR (\"ReviewedBy\" IS NOT NULL AND \"SubmittedBy\" IS NOT NULL AND \"ReviewedBy\" <> \"OwnerUserId\" AND \"ReviewedBy\" <> \"SubmittedBy\" AND \"ReviewedAt\" IS NOT NULL)");});
  b.HasKey(x=>x.Id);b.Property(x=>x.Revision).IsConcurrencyToken();b.Property(x=>x.State).HasMaxLength(30);b.Property(x=>x.Defect).HasMaxLength(2000);b.Property(x=>x.Diagnosis).HasMaxLength(4000);b.Property(x=>x.Provider).HasMaxLength(180);b.Property(x=>x.WorkPerformed).HasMaxLength(4000);b.Property(x=>x.Evidence).HasMaxLength(2000);b.Property(x=>x.Inspection).HasMaxLength(4000);b.Property(x=>x.LastReason).HasMaxLength(1000);b.Property(x=>x.Cost).HasPrecision(18,2);
  b.HasIndex(x=>x.NotebookId).IsUnique().HasFilter("\"State\" IN ('InProgress','AwaitingInspection')");b.HasIndex(x=>new{x.State,x.ExpectedOn});b.HasOne<Notebook>().WithMany().HasForeignKey(x=>x.NotebookId).OnDelete(DeleteBehavior.Restrict);b.HasOne<ServiceTicket>().WithMany().HasForeignKey(x=>x.TicketId).OnDelete(DeleteBehavior.Restrict);b.HasOne<UserAccount>().WithMany().HasForeignKey(x=>x.OwnerUserId).OnDelete(DeleteBehavior.Restrict);b.HasOne<UserAccount>().WithMany().HasForeignKey(x=>x.SubmittedBy).OnDelete(DeleteBehavior.Restrict);b.HasOne<UserAccount>().WithMany().HasForeignKey(x=>x.ReviewedBy).OnDelete(DeleteBehavior.Restrict);
 }
}
