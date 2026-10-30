using Microsoft.AspNetCore.Identity;
using SGA.Domain.Entities;

namespace SGA.Infrastructure.Identity;

public sealed class SgaIdentityUser : IdentityUser<Guid>
{
    public bool MustChangePassword { get; set; }

    public Guid UserAccountId { get; set; }

    public UserAccount UserAccount { get; set; } = null!;
}