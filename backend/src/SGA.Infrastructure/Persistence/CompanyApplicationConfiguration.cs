using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;
namespace SGA.Infrastructure.Persistence;
public sealed class CompanyApplicationConfiguration : IEntityTypeConfiguration<CompanyApplication>
{
    public void Configure(EntityTypeBuilder<CompanyApplication> b){
        b.ToTable("company_applications");b.HasKey(x=>x.Id);
        b.Property(x=>x.Name).HasMaxLength(160).IsRequired();b.Property(x=>x.NameKey).HasMaxLength(160).IsRequired();b.HasIndex(x=>x.NameKey).IsUnique();
        b.Property(x=>x.Description).HasMaxLength(500).IsRequired();b.Property(x=>x.Category).HasMaxLength(60).IsRequired();
        b.Property(x=>x.Url).HasMaxLength(2000).IsRequired();b.Property(x=>x.Responsible).HasMaxLength(160).IsRequired();
        b.Property(x=>x.Revision).IsConcurrencyToken();b.HasIndex(x=>new{x.Active,x.DisplayOrder});
    }
}
