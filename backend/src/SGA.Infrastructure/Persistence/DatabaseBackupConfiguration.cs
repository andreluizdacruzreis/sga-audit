using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;
namespace SGA.Infrastructure.Persistence;
public sealed class DatabaseBackupSourceConfiguration : IEntityTypeConfiguration<DatabaseBackupSource>
{
    public void Configure(EntityTypeBuilder<DatabaseBackupSource> b) {
        b.ToTable("database_backup_sources");b.HasKey(x=>x.Id);
        b.Property(x=>x.Name).HasMaxLength(180).IsRequired();b.HasIndex(x=>x.Name).IsUnique();
        b.Property(x=>x.Port).HasDefaultValue(5432);b.Property(x=>x.Server).HasMaxLength(253).IsRequired();b.Property(x=>x.DatabaseName).HasMaxLength(63).IsRequired();
        b.Property(x=>x.Username).HasMaxLength(254).IsRequired();b.Property(x=>x.EncryptedConnection).HasMaxLength(30000).IsRequired();
        b.Property(x=>x.Environment).HasMaxLength(30).IsRequired();
        b.Property(x=>x.ConnectionKey).HasMaxLength(64).IsRequired();b.Property(x=>x.Revision).IsConcurrencyToken();
    }
}
public sealed class DatabaseBackupGrantConfiguration : IEntityTypeConfiguration<DatabaseBackupGrant>
{
    public void Configure(EntityTypeBuilder<DatabaseBackupGrant> b) {
        b.ToTable("database_backup_grants");b.HasKey(x=>new{x.SourceId,x.UserId});
        b.HasOne<DatabaseBackupSource>().WithMany().HasForeignKey(x=>x.SourceId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<UserAccount>().WithMany().HasForeignKey(x=>x.UserId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x=>x.UserId);
    }
}
public sealed class DatabaseBackupJobConfiguration : IEntityTypeConfiguration<DatabaseBackupJob>
{
    public void Configure(EntityTypeBuilder<DatabaseBackupJob> b) {
        b.ToTable("database_backup_jobs",t=>t.HasCheckConstraint("CK_database_backup_jobs_State","\"State\" IN ('Queued','Running','Ready','Failed','Expired')"));b.HasKey(x=>x.Id);
        b.Property(x=>x.SourceName).HasMaxLength(180).IsRequired();b.Property(x=>x.Environment).HasMaxLength(30).IsRequired();
        b.Property(x=>x.Reason).HasMaxLength(1000).IsRequired();b.Property(x=>x.State).HasMaxLength(20).IsRequired();
        b.Property(x=>x.Sha256).HasMaxLength(64).IsRequired();b.Property(x=>x.ResultCode).HasMaxLength(40).IsRequired();
        b.HasOne<DatabaseBackupSource>().WithMany().HasForeignKey(x=>x.SourceId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<UserAccount>().WithMany().HasForeignKey(x=>x.RequestedByUserId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x=>new{x.State,x.CreatedAt});b.HasIndex(x=>new{x.SourceId,x.CreatedAt});
        b.HasIndex(x=>x.SourceId).IsUnique().HasFilter("\"State\" IN ('Queued','Running')");
    }
}
