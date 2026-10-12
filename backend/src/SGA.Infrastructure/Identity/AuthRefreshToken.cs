namespace SGA.Infrastructure.Identity;

public sealed class AuthRefreshToken
{
    private AuthRefreshToken()
    {
    }

    public AuthRefreshToken(
        Guid userId,
        string tokenHash,
        DateTimeOffset expiresAt
    )
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException(
                "Usuário obrigatório.",
                nameof(userId)
            );
        }

        if (string.IsNullOrWhiteSpace(tokenHash))
        {
            throw new ArgumentException(
                "Hash do refresh token obrigatório.",
                nameof(tokenHash)
            );
        }

        Id = Guid.NewGuid();

        UserId = userId;

        TokenHash =
            tokenHash.Trim();

        CreatedAt =
            DateTimeOffset.UtcNow;

        ExpiresAt =
            expiresAt;
    }

    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public string TokenHash { get; private set; } =
        string.Empty;

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public DateTimeOffset? RevokedAt { get; private set; }

    public SgaIdentityUser User { get; private set; } =
        null!;

    public bool IsRevoked =>
        RevokedAt.HasValue;

    public bool IsExpired =>
        DateTimeOffset.UtcNow >= ExpiresAt;

    public bool IsActive =>
        !IsRevoked && !IsExpired;

    public void Revoke()
    {
        if (IsRevoked)
        {
            return;
        }

        RevokedAt =
            DateTimeOffset.UtcNow;
    }
}