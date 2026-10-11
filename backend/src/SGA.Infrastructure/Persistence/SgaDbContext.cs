using Microsoft.EntityFrameworkCore;
using SGA.Application.Abstractions;
using SGA.Domain.Entities;

namespace SGA.Infrastructure.Persistence;

public sealed class SgaDbContext(DbContextOptions<SgaDbContext> options) : DbContext(options), ISgaDbContext
{
    public DbSet<UserAccount> Users => Set<UserAccount>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<JobTitle> JobTitles => Set<JobTitle>();
    public DbSet<ManagedAsset> Assets => Set<ManagedAsset>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<AccessProfile> AccessProfiles => Set<AccessProfile>();
    public DbSet<ProfilePermission> ProfilePermissions => Set<ProfilePermission>();
    public DbSet<UserAccess> UserAccesses => Set<UserAccess>();
    public DbSet<UserPermissionException> PermissionExceptions => Set<UserPermissionException>();
    public DbSet<AccessRequest> AccessRequests => Set<AccessRequest>();
    public DbSet<AccessApproval> AccessApprovals => Set<AccessApproval>();
    public DbSet<AccessReview> AccessReviews => Set<AccessReview>();
    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("sga");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SgaDbContext).Assembly);
    }
}
