using SGA.Domain.Entities;
using SGA.Infrastructure.Persistence;

namespace SGA.Api.Auditing;

public sealed class AuditService
{
    private readonly SgaDbContext _db;

    public AuditService(
        SgaDbContext db
    )
    {
        _db = db;
    }

    public async Task RecordAsync(
        HttpContext http,
        string actor,
        string action,
        string entityType,
        string entityId,
        string result = "SUCCESS",
        string? description = null,
        string? beforeJson = null,
        string? afterJson = null,
        CancellationToken cancellationToken = default
    )
    {
        var auditEvent =
            new AuditEvent(
                actor: actor,
                action: action,
                entityType: entityType,
                entityId: entityId,
                beforeJson: beforeJson,
                afterJson: afterJson,
                result: result,
                description: Limit(
                    description,
                    1000
                ),
                ipAddress: Limit(
                    GetClientIpAddress(http),
                    64
                ),
                userAgent: Limit(
                    http.Request.Headers.UserAgent.ToString(),
                    1024
                ),
                correlationId: Limit(
                    http.TraceIdentifier,
                    100
                )
            );

        _db.AuditEvents.Add(
            auditEvent
        );

        await _db.SaveChangesAsync(
            cancellationToken
        );
    }

    private static string? GetClientIpAddress(
        HttpContext http
    )
    {
        var forwardedFor =
            http.Request.Headers[
                "X-Forwarded-For"
            ]
            .FirstOrDefault();

        if (
            !string.IsNullOrWhiteSpace(
                forwardedFor
            )
        )
        {
            var firstAddress =
                forwardedFor
                    .Split(
                        ',',
                        StringSplitOptions.RemoveEmptyEntries
                    )
                    .FirstOrDefault();

            if (
                !string.IsNullOrWhiteSpace(
                    firstAddress
                )
            )
            {
                return firstAddress.Trim();
            }
        }

        return http.Connection
            .RemoteIpAddress?
            .ToString();
    }

    private static string? Limit(
        string? value,
        int maxLength
    )
    {
        if (
            string.IsNullOrWhiteSpace(
                value
            )
        )
        {
            return null;
        }

        var normalized =
            value.Trim();

        return normalized.Length <= maxLength
            ? normalized
            : normalized[..maxLength];
    }
}
