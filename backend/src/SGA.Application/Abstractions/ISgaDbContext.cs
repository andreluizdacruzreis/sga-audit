using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;

namespace SGA.Application.Abstractions;

public interface ISgaDbContext
{
    DbSet<UserAccount> UserAccounts { get; }
    DbSet<Department> Departments { get; }
    DbSet<JobTitle> JobTitles { get; }
    DbSet<ManagedAsset> Assets { get; }
    DbSet<Permission> Permissions { get; }
    DbSet<AccessProfile> AccessProfiles { get; }
    DbSet<ProfilePermission> ProfilePermissions { get; }
    DbSet<UserAccess> UserAccesses { get; }
    DbSet<UserPermissionException> PermissionExceptions { get; }
    DbSet<AccessRequest> AccessRequests { get; }
    DbSet<AccessApproval> AccessApprovals { get; }
    DbSet<AccessReview> AccessReviews { get; }
    DbSet<AuditEvent> AuditEvents { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
