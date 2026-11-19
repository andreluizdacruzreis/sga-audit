using Microsoft.EntityFrameworkCore;
using SGA.Infrastructure.Persistence.Finance;

namespace SGA.Infrastructure.Persistence;

public sealed class FinanceDbContext : DbContext
{
    public FinanceDbContext(
        DbContextOptions<FinanceDbContext> options
    ) : base(options)
    {
    }

    public DbSet<FinanceCompany> Companies => Set<FinanceCompany>();
    public DbSet<FinanceCompanyMember> CompanyMembers => Set<FinanceCompanyMember>();
    public DbSet<FinancePersonalGrant> PersonalGrants => Set<FinancePersonalGrant>();
    public DbSet<FinanceBusinessGrant> BusinessGrants => Set<FinanceBusinessGrant>();
    public DbSet<FinanceAccessAudit> AccessAudits => Set<FinanceAccessAudit>();

    public DbSet<FinancialAccount> FinancialAccounts => Set<FinancialAccount>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<FinancialAccount>(entity =>
        {
            entity.ToTable("financial_accounts", "finance_security");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(x => x.Scope)
                .HasColumnName("scope")
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(x => x.OwnerUserId)
                .HasColumnName("owner_user_id");

            entity.Property(x => x.CompanyId)
                .HasColumnName("company_id");

            entity.Property(x => x.Name)
                .HasColumnName("name")
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(x => x.Institution)
                .HasColumnName("institution")
                .HasMaxLength(150);

            entity.Property(x => x.AccountType)
                .HasColumnName("account_type")
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(x => x.CurrencyCode)
                .HasColumnName("currency_code")
                .HasMaxLength(3)
                .HasDefaultValue("BRL");

            entity.Property(x => x.IsActive)
                .HasColumnName("is_active")
                .HasDefaultValue(true);

            entity.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("now()");

            entity.Property(x => x.UpdatedAt)
                .HasColumnName("updated_at")
                .HasDefaultValueSql("now()");

            entity.Property(x => x.CreatedByLoginId)
                .HasColumnName("created_by_login_id")
                .IsRequired();
        });

        modelBuilder.Entity<FinanceCompany>(entity =>
        {
            entity.ToTable("companies", "finance_security");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(200);
            entity.Property(x => x.DocumentNumber).HasColumnName("document_number").HasMaxLength(20);
            entity.Property(x => x.IsActive).HasColumnName("is_active");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at");
            entity.Property(x => x.CreatedByLoginId).HasColumnName("created_by_login_id");
        });

        modelBuilder.Entity<FinanceCompanyMember>(entity =>
        {
            entity.ToTable("company_members", "finance_security");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            entity.Property(x => x.CompanyId).HasColumnName("company_id");
            entity.Property(x => x.LoginId).HasColumnName("login_id");
            entity.Property(x => x.GrantedByLoginId).HasColumnName("granted_by_login_id");
            entity.Property(x => x.GrantedAt).HasColumnName("granted_at");
            entity.Property(x => x.RevokedAt).HasColumnName("revoked_at");
        });

        modelBuilder.Entity<FinancePersonalGrant>(entity =>
        {
            entity.ToTable("personal_grants", "finance_security");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            entity.Property(x => x.OwnerUserId).HasColumnName("owner_user_id");
            entity.Property(x => x.GranteeLoginId).HasColumnName("grantee_login_id");
            entity.Property(x => x.CanRead).HasColumnName("can_read");
            entity.Property(x => x.CanWrite).HasColumnName("can_write");
            entity.Property(x => x.GrantedByLoginId).HasColumnName("granted_by_login_id");
            entity.Property(x => x.GrantedAt).HasColumnName("granted_at");
            entity.Property(x => x.RevokedAt).HasColumnName("revoked_at");
        });

        modelBuilder.Entity<FinanceBusinessGrant>(entity =>
        {
            entity.ToTable("business_grants", "finance_security");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            entity.Property(x => x.CompanyId).HasColumnName("company_id");
            entity.Property(x => x.LoginId).HasColumnName("login_id");
            entity.Property(x => x.CanRead).HasColumnName("can_read");
            entity.Property(x => x.CanWrite).HasColumnName("can_write");
            entity.Property(x => x.CanApprove).HasColumnName("can_approve");
            entity.Property(x => x.GrantedByLoginId).HasColumnName("granted_by_login_id");
            entity.Property(x => x.GrantedAt).HasColumnName("granted_at");
            entity.Property(x => x.RevokedAt).HasColumnName("revoked_at");
        });

        modelBuilder.Entity<FinanceAccessAudit>(entity =>
        {
            entity.ToTable("access_audit", "finance_security");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            entity.Property(x => x.ActorLoginId).HasColumnName("actor_login_id");
            entity.Property(x => x.Action).HasColumnName("action").HasMaxLength(100);
            entity.Property(x => x.EntityType).HasColumnName("entity_type").HasMaxLength(100);
            entity.Property(x => x.EntityId).HasColumnName("entity_id");
            entity.Property(x => x.Details).HasColumnName("details").HasColumnType("jsonb");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at");
        });
    }
}