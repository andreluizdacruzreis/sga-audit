namespace SGA.Infrastructure.Identity;

public sealed class LoginModuleAccess
{
    public Guid LoginId { get; set; }
    public bool Access { get; set; }
    public bool Notebooks { get; set; }
    public bool Problems { get; set; }
    public bool Changes { get; set; }
    public bool Tickets { get; set; }
    public bool Incidents { get; set; }
    public bool Documents { get; set; }
    public bool Backups { get; set; }
    public bool Audit { get; set; }
    public bool Privacy { get; set; }
    public Guid Revision { get; set; } = Guid.NewGuid();
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public string UpdatedBy { get; set; } = "system";
}
