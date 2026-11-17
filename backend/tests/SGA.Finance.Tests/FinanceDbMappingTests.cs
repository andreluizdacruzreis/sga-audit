using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using SGA.Infrastructure.Persistence;
using SGA.Infrastructure.Persistence.Finance;
using Xunit;

namespace SGA.Finance.Tests;

public sealed class FinanceDbMappingTests
{
    private static FinanceDbContext CreateContext()
    {
        // Apenas configuracao do provedor.
        // Nenhuma conexao PostgreSQL sera aberta.
        var options = new DbContextOptionsBuilder<FinanceDbContext>()
            .UseNpgsql(
                "Host=localhost;Database=finance_test_offline;Username=unused")
            .Options;

        return new FinanceDbContext(options);
    }

    [Theory]
    [InlineData(typeof(FinanceCompany), "companies")]
    [InlineData(typeof(FinanceCompanyMember), "company_members")]
    [InlineData(typeof(FinancePersonalGrant), "personal_grants")]
    [InlineData(typeof(FinanceBusinessGrant), "business_grants")]
    [InlineData(typeof(FinanceAccessAudit), "access_audit")]
    public void Entidade_DeveUtilizarTabelaFinanceira(
        Type entityType,
        string expectedTable)
    {
        using var db = CreateContext();

        var entity = db.Model.FindEntityType(entityType);

        Assert.NotNull(entity);
        Assert.Equal("finance_security", entity.GetSchema());
        Assert.Equal(expectedTable, entity.GetTableName());

        var primaryKey = entity.FindPrimaryKey();
        Assert.NotNull(primaryKey);
        Assert.Contains(primaryKey.Properties, p => p.Name == "Id");
    }

    [Theory]
    [InlineData(typeof(FinanceCompany), "companies", "IsActive", "is_active")]
    [InlineData(typeof(FinanceCompanyMember), "company_members", "RevokedAt", "revoked_at")]
    [InlineData(typeof(FinancePersonalGrant), "personal_grants", "OwnerUserId", "owner_user_id")]
    [InlineData(typeof(FinanceBusinessGrant), "business_grants", "CanApprove", "can_approve")]
    [InlineData(typeof(FinanceAccessAudit), "access_audit", "Details", "details")]
    public void Propriedade_DeveUtilizarColunaCorreta(
        Type entityType,
        string table,
        string propertyName,
        string expectedColumn)
    {
        using var db = CreateContext();

        var entity = db.Model.FindEntityType(entityType);

        Assert.NotNull(entity);

        var property = entity.FindProperty(propertyName);

        Assert.NotNull(property);

        var storeObject = StoreObjectIdentifier.Table(
            table, "finance_security");

        Assert.Equal(
            expectedColumn,
            property.GetColumnName(storeObject));
    }
}