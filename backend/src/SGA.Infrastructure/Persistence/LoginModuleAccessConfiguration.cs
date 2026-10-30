using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Infrastructure.Identity;
namespace SGA.Infrastructure.Persistence;
internal sealed class LoginModuleAccessConfiguration : IEntityTypeConfiguration<LoginModuleAccess>
{
    public void Configure(EntityTypeBuilder<LoginModuleAccess> b)
    {
        b.ToTable("auth_module_access"); b.HasKey(x => x.LoginId);
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.Property(x => x.UpdatedBy).HasMaxLength(254).IsRequired();
        b.HasOne<SgaIdentityUser>().WithOne().HasForeignKey<LoginModuleAccess>(x => x.LoginId).OnDelete(DeleteBehavior.Restrict);
    }
}
