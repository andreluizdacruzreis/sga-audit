using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using SGA.Infrastructure.Identity;
using SGA.Infrastructure.Persistence;

namespace SGA.Api.Authentication;

public sealed class RefreshTokenService
{
    private readonly IConfiguration _configuration;

    public RefreshTokenService(
        IConfiguration configuration
    )
    {
        _configuration = configuration;
    }

    public async Task<IssuedRefreshToken> CreateAsync(
        Guid userId,
        SgaDbContext db,
        CancellationToken cancellationToken = default
    )
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException(
                "Usuário obrigatório.",
                nameof(userId)
            );
        }

        if (
            !int.TryParse(
                _configuration["Jwt:RefreshTokenDays"],
                out var refreshTokenDays
            )
            ||
            refreshTokenDays <= 0
        )
        {
            throw new InvalidOperationException(
                "Jwt:RefreshTokenDays inválido."
            );
        }

        var tokenBytes =
            RandomNumberGenerator.GetBytes(
                64
            );

        var refreshToken =
            Convert
                .ToBase64String(tokenBytes)
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');

        var tokenHash =
            ComputeHash(
                refreshToken
            );

        var expiresAt =
            DateTimeOffset.UtcNow
                .AddDays(
                    refreshTokenDays
                );

        var entity =
            new AuthRefreshToken(
                userId,
                tokenHash,
                expiresAt
            );

        db.AuthRefreshTokens.Add(
            entity
        );

        await db.SaveChangesAsync(
            cancellationToken
        );

        return new IssuedRefreshToken(
            refreshToken,
            expiresAt
        );
    }

    public async Task<AuthRefreshToken?> FindAsync(
        string refreshToken,
        SgaDbContext db,
        CancellationToken cancellationToken = default
    )
    {
        if (
            string.IsNullOrWhiteSpace(
                refreshToken
            )
        )
        {
            return null;
        }

        var tokenHash =
            ComputeHash(
                refreshToken
            );

        return await db.AuthRefreshTokens
            .SingleOrDefaultAsync(
                x =>
                    x.TokenHash ==
                    tokenHash,
                cancellationToken
            );
    }

    public string ComputeHash(
        string refreshToken
    )
    {
        if (
            string.IsNullOrWhiteSpace(
                refreshToken
            )
        )
        {
            throw new ArgumentException(
                "Refresh token obrigatório.",
                nameof(refreshToken)
            );
        }

        var bytes =
            Encoding.UTF8.GetBytes(
                refreshToken
            );

        var hash =
            SHA256.HashData(
                bytes
            );

        return Convert.ToHexString(
            hash
        );
    }
}

public sealed record IssuedRefreshToken(
    string RefreshToken,
    DateTimeOffset ExpiresAt
);