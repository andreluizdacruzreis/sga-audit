using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Infrastructure.Identity;

namespace SGA.Infrastructure.Persistence;

internal sealed class SgaIdentityUserConfiguration
    : IEntityTypeConfiguration<SgaIdentityUser>
{
    public void Configure(
        EntityTypeBuilder<SgaIdentityUser> b
    )
    {
        b.ToTable("auth_users");

        b.HasIndex(
            x => x.UserAccountId
        )
        .IsUnique();

        b.HasOne(
            x => x.UserAccount
        )
        .WithOne()
        .HasForeignKey<SgaIdentityUser>(
            x => x.UserAccountId
        )
        .OnDelete(
            DeleteBehavior.Restrict
        );
    }
}

internal sealed class SgaIdentityRoleConfiguration
    : IEntityTypeConfiguration<IdentityRole<Guid>>
{
    public void Configure(
        EntityTypeBuilder<IdentityRole<Guid>> b
    )
    {
        b.ToTable("auth_roles");
    }
}

internal sealed class SgaIdentityUserRoleConfiguration
    : IEntityTypeConfiguration<IdentityUserRole<Guid>>
{
    public void Configure(
        EntityTypeBuilder<IdentityUserRole<Guid>> b
    )
    {
        b.ToTable("auth_user_roles");
    }
}

internal sealed class SgaIdentityUserClaimConfiguration
    : IEntityTypeConfiguration<IdentityUserClaim<Guid>>
{
    public void Configure(
        EntityTypeBuilder<IdentityUserClaim<Guid>> b
    )
    {
        b.ToTable("auth_user_claims");
    }
}

internal sealed class SgaIdentityUserLoginConfiguration
    : IEntityTypeConfiguration<IdentityUserLogin<Guid>>
{
    public void Configure(
        EntityTypeBuilder<IdentityUserLogin<Guid>> b
    )
    {
        b.ToTable("auth_user_logins");
    }
}

internal sealed class SgaIdentityRoleClaimConfiguration
    : IEntityTypeConfiguration<IdentityRoleClaim<Guid>>
{
    public void Configure(
        EntityTypeBuilder<IdentityRoleClaim<Guid>> b
    )
    {
        b.ToTable("auth_role_claims");
    }
}

internal sealed class SgaIdentityUserTokenConfiguration
    : IEntityTypeConfiguration<IdentityUserToken<Guid>>
{
    public void Configure(
        EntityTypeBuilder<IdentityUserToken<Guid>> b
    )
    {
        b.ToTable("auth_user_tokens");
    }
}

internal sealed class AuthRefreshTokenConfiguration
    : IEntityTypeConfiguration<AuthRefreshToken>
{
    public void Configure(
        EntityTypeBuilder<AuthRefreshToken> b
    )
    {
        b.ToTable("auth_refresh_tokens");

        b.HasKey(
            x => x.Id
        );

        b.Property(
            x => x.TokenHash
        )
        .HasMaxLength(128)
        .IsRequired();

        b.HasIndex(
            x => x.TokenHash
        )
        .IsUnique();

        b.HasIndex(
            x => x.UserId
        );

        b.HasOne(
            x => x.User
        )
        .WithMany()
        .HasForeignKey(
            x => x.UserId
        )
        .OnDelete(
            DeleteBehavior.Cascade
        );
    }
}