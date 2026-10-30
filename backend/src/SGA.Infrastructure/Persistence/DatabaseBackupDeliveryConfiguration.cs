using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;
namespace SGA.Infrastructure.Persistence;

public sealed class DatabaseBackupDeliveryConfiguration : IEntityTypeConfiguration<DatabaseBackupDelivery>
{
    public void Configure(EntityTypeBuilder<DatabaseBackupDelivery> b)
    {
        b.ToTable("database_backup_deliveries", t =>
            t.HasCheckConstraint("CK_database_backup_delivery_state", "\"State\" IN ('Requested','Approved','Rejected','Delivered','Acknowledged','Revoked')"));
        b.HasKey(x => x.Id);
        b.HasOne<DatabaseBackupSource>().WithMany().HasForeignKey(x => x.SourceId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<UserAccount>().WithMany().HasForeignKey(x => x.RequesterUserId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<DatabaseBackupJob>().WithMany().HasForeignKey(x => x.JobId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.SourceName).HasMaxLength(180).IsRequired();
        b.Property(x => x.SystemName).HasMaxLength(180).IsRequired();
        b.Property(x => x.ServerName).HasMaxLength(253).IsRequired();
        b.Property(x => x.DatabaseName).HasMaxLength(180).IsRequired();
        b.Property(x => x.Environment).HasMaxLength(30).IsRequired();
        b.Property(x => x.Purpose).HasMaxLength(2000).IsRequired();
        b.Property(x => x.TicketReference).HasMaxLength(250).IsRequired();
        b.Property(x => x.RecipientType).HasMaxLength(30).IsRequired();
        b.Property(x => x.RecipientName).HasMaxLength(180).IsRequired();
        b.Property(x => x.RecipientContact).HasMaxLength(254).IsRequired();
        b.Property(x => x.DataClassification).HasMaxLength(30).IsRequired();
        b.Property(x => x.Safeguards).HasMaxLength(2000).IsRequired();
        b.Property(x => x.State).HasMaxLength(30).IsRequired();
        b.Property(x => x.ApprovalReason).HasMaxLength(2000).IsRequired();
        b.Property(x => x.ApprovedBy).HasMaxLength(254).IsRequired();
        b.Property(x => x.DeliveryChannel).HasMaxLength(50).IsRequired();
        b.Property(x => x.DeliveryReference).HasMaxLength(1000).IsRequired();
        b.Property(x => x.DeliveredBy).HasMaxLength(254).IsRequired();
        b.Property(x => x.AcknowledgementEvidence).HasMaxLength(1000).IsRequired();
        b.Property(x => x.RevocationEvidence).HasMaxLength(1000).IsRequired();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => new { x.CreatedAt, x.State });
        b.HasIndex(x => x.SourceId);
        b.HasIndex(x => x.RequesterUserId);
    }
}
