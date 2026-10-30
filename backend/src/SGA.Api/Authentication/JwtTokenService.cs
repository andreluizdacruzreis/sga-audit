using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using SGA.Domain.Entities;
using SGA.Infrastructure.Identity;

namespace SGA.Api.Authentication;

public sealed class JwtTokenService
{
    private readonly IConfiguration _configuration;

    public JwtTokenService(
        IConfiguration configuration
    )
    {
        _configuration = configuration;
    }

    public IssuedAccessToken CreateAccessToken(
        SgaIdentityUser identityUser,
        UserAccount userAccount,
        IReadOnlyCollection<string> roles
    )
    {
        var issuer =
            _configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException(
                "Jwt:Issuer não configurado."
            );

        var audience =
            _configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException(
                "Jwt:Audience não configurado."
            );

        var keyValue =
            _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "Jwt:Key não configurado."
            );

        if (
            !int.TryParse(
                _configuration["Jwt:AccessTokenMinutes"],
                out var accessTokenMinutes
            )
            ||
            accessTokenMinutes <= 0
        )
        {
            throw new InvalidOperationException(
                "Jwt:AccessTokenMinutes inválido."
            );
        }

        byte[] keyBytes;

        try
        {
            keyBytes =
                Convert.FromBase64String(
                    keyValue
                );
        }
        catch (FormatException)
        {
            throw new InvalidOperationException(
                "Jwt:Key deve estar em Base64."
            );
        }

        var signingKey =
            new SymmetricSecurityKey(
                keyBytes
            );

        var credentials =
            new SigningCredentials(
                signingKey,
                SecurityAlgorithms.HmacSha256
            );

        var now =
            DateTime.UtcNow;

        var expiresAt =
            now.AddMinutes(
                accessTokenMinutes
            );

        var claims =
            new List<Claim>
            {
                new(
                    JwtRegisteredClaimNames.Sub,
                    identityUser.Id.ToString()
                ),

                new(
                    JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString()
                ),

                new(
                    JwtRegisteredClaimNames.Email,
                    userAccount.CorporateEmail
                ),

                new(
                    "preferred_username",
                    userAccount.CorporateEmail
                ),

                new(
                    ClaimTypes.Name,
                    userAccount.CorporateEmail
                ),

                new("security_stamp", identityUser.SecurityStamp ?? string.Empty),
                new("must_change_password", identityUser.MustChangePassword ? "true" : "false"),

                new(
                    "user_account_id",
                    userAccount.Id.ToString()
                )
            };

        foreach (
            var role
            in roles.Distinct(
                StringComparer.OrdinalIgnoreCase
            )
        )
        {
            claims.Add(
                new Claim(
                    "roles",
                    role
                )
            );
        }

        var token =
            new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: now,
                expires: expiresAt,
                signingCredentials: credentials
            );

        var tokenValue =
            new JwtSecurityTokenHandler()
                .WriteToken(token);

        return new IssuedAccessToken(
            tokenValue,
            expiresAt
        );
    }
}

public sealed record IssuedAccessToken(
    string AccessToken,
    DateTime ExpiresAt
);