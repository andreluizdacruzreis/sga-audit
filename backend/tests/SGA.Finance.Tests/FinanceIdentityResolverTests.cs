using System.Security.Claims;
using SGA.Infrastructure;
using Xunit;

namespace SGA.Finance.Tests;

public sealed class FinanceIdentityResolverTests
{
    // Nestes testes, as identidades devem ser rejeitadas
    // antes de qualquer acesso ao SgaDbContext.
    private static FinanceIdentityResolver CreateResolver()
        => new FinanceIdentityResolver(null!);

    private static ClaimsPrincipal Authenticated(
        params Claim[] claims)
    {
        return new ClaimsPrincipal(
            new ClaimsIdentity(claims, "TestAuth"));
    }

    [Fact]
    public async Task UsuarioNaoAutenticado_DeveSerNegado()
    {
        var principal = new ClaimsPrincipal(
            new ClaimsIdentity());

        var result = await CreateResolver()
            .ResolveLoginIdAsync(principal);

        Assert.Null(result);
    }

    [Fact]
    public async Task JwtSemSubject_DeveSerNegado()
    {
        var principal = Authenticated(
            new Claim("user_account_id", Guid.NewGuid().ToString()));

        var result = await CreateResolver()
            .ResolveLoginIdAsync(principal);

        Assert.Null(result);
    }

    [Fact]
    public async Task JwtSemContaCorporativa_DeveSerNegado()
    {
        var principal = Authenticated(
            new Claim("sub", Guid.NewGuid().ToString()));

        var result = await CreateResolver()
            .ResolveLoginIdAsync(principal);

        Assert.Null(result);
    }

    [Fact]
    public async Task JwtComSubjectsConflitantes_DeveSerNegado()
    {
        var principal = Authenticated(
            new Claim("sub", Guid.NewGuid().ToString()),
            new Claim("sub", Guid.NewGuid().ToString()),
            new Claim("user_account_id", Guid.NewGuid().ToString()));

        var result = await CreateResolver()
            .ResolveLoginIdAsync(principal);

        Assert.Null(result);
    }

    [Fact]
    public async Task JwtComContaInvalida_DeveSerNegado()
    {
        var principal = Authenticated(
            new Claim("sub", Guid.NewGuid().ToString()),
            new Claim("user_account_id", "conta-invalida"));

        var result = await CreateResolver()
            .ResolveLoginIdAsync(principal);

        Assert.Null(result);
    }

    [Fact]
    public async Task JwtComLoginVazio_DeveSerNegado()
    {
        var principal = Authenticated(
            new Claim("sub", Guid.Empty.ToString()),
            new Claim("user_account_id", Guid.NewGuid().ToString()));

        var result = await CreateResolver()
            .ResolveLoginIdAsync(principal);

        Assert.Null(result);
    }
}