using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SGA.Infrastructure;
using SGA.Infrastructure.Persistence;
using SGA.Infrastructure.Persistence.Finance;
using Xunit;

namespace SGA.Finance.Tests;

public sealed class FinanceAuthorizationRulesTests
{
    private static FinanceDbContext CreateDb(SqliteConnection connection)
    {
        var options = new DbContextOptionsBuilder<FinanceDbContext>()
            .UseSqlite(connection)
            .Options;

        var db = new FinanceDbContext(options);
        db.Database.EnsureCreated();
        return db;
    }

    [Theory]
    [InlineData(true,  false, false, false, false, true)]
    [InlineData(true,  false, false, false, true,  false)]
    [InlineData(true,  true,  true,  false, false, false)]
    [InlineData(true,  true,  false, true,  false, false)]
    public async Task Personal_DeveRespeitarConcessoes(
        bool canRead,
        bool canWrite,
        bool revoked,
        bool anotherLogin,
        bool requestWrite,
        bool expected)
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        using var db = CreateDb(connection);

        var owner = Guid.NewGuid();
        var login = Guid.NewGuid();

        db.PersonalGrants.Add(new FinancePersonalGrant
        {
            Id = Guid.NewGuid(),
            OwnerUserId = owner,
            GranteeLoginId = login,
            GrantedByLoginId = login,
            CanRead = canRead,
            CanWrite = canWrite,
            GrantedAt = DateTime.UtcNow,
            RevokedAt = revoked ? DateTime.UtcNow : null
        });

        await db.SaveChangesAsync();

        var service = new FinanceAuthorizationService(db);

        var requestingLogin = anotherLogin
            ? Guid.NewGuid()
            : login;

        var allowed = await service.CanAccessPersonalAsync(
            owner, requestingLogin, requestWrite);

        Assert.Equal(expected, allowed);
    }

    [Theory]
    // Empresa ativa, vinculo valido e permissao de leitura.
    [InlineData(true, false, false, true, false, false, false, false, true)]
    // Empresa inativa.
    [InlineData(false, false, false, true, false, false, false, false, false)]
    // Vinculo revogado.
    [InlineData(true, true, false, true, false, false, false, false, false)]
    // Concessao revogada.
    [InlineData(true, false, true, true, false, false, false, false, false)]
    // Leitura nao autoriza escrita.
    [InlineData(true, false, false, true, false, false, true, false, false)]
    // Leitura nao autoriza aprovacao.
    [InlineData(true, false, false, true, false, false, false, true, false)]
    // Escrita permitida.
    [InlineData(true, false, false, true, true, false, true, false, true)]
    // Aprovacao permitida.
    [InlineData(true, false, false, true, false, true, false, true, true)]
    // Login de outra pessoa.
    [InlineData(true, false, false, true, true, true, false, false, false)]
    public async Task Business_DeveRespeitarConcessoes(
        bool active,
        bool memberRevoked,
        bool grantRevoked,
        bool canRead,
        bool canWrite,
        bool canApprove,
        bool requestWrite,
        bool requestApprove,
        bool expected)
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        using var db = CreateDb(connection);

        var companyId = Guid.NewGuid();
        var loginId = Guid.NewGuid();

        db.Companies.Add(new FinanceCompany
        {
            Id = companyId,
            Name = "Empresa de Teste",
            IsActive = active,
            CreatedAt = DateTime.UtcNow,
            CreatedByLoginId = loginId
        });

        db.CompanyMembers.Add(new FinanceCompanyMember
        {
            Id = Guid.NewGuid(),
            CompanyId = companyId,
            LoginId = loginId,
            GrantedByLoginId = loginId,
            GrantedAt = DateTime.UtcNow,
            RevokedAt = memberRevoked ? DateTime.UtcNow : null
        });

        db.BusinessGrants.Add(new FinanceBusinessGrant
        {
            Id = Guid.NewGuid(),
            CompanyId = companyId,
            LoginId = loginId,
            GrantedByLoginId = loginId,
            GrantedAt = DateTime.UtcNow,
            CanRead = canRead,
            CanWrite = canWrite,
            CanApprove = canApprove,
            RevokedAt = grantRevoked ? DateTime.UtcNow : null
        });

        await db.SaveChangesAsync();

        var service = new FinanceAuthorizationService(db);

        // O ultimo caso simula outro login.
        var requestingLogin =
            canRead && canWrite && canApprove
            && !requestWrite && !requestApprove
                ? Guid.NewGuid()
                : loginId;

        var allowed = await service.CanAccessBusinessAsync(
            companyId,
            requestingLogin,
            requestWrite,
            requestApprove);

        Assert.Equal(expected, allowed);
    }
}