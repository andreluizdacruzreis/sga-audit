using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using SGA.Infrastructure;
using SGA.Infrastructure.Persistence;
using SGA.Infrastructure.Persistence.Finance;
using Xunit;

namespace SGA.Finance.Tests;

public sealed class FinancialAccountServiceTests
{
    private static FinanceDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<FinanceDbContext>()
            .UseNpgsql(
                "Host=localhost;Database=finance_test_offline;Username=unused")
            .Options;

        return new FinanceDbContext(options);
    }

    private static FinancialAccountService CreateService()
        => new FinancialAccountService(null!, null!, null!);

    [Fact]
    public void Conta_DeveUtilizarSchemaFinanceiro()
    {
        using var db = CreateContext();

        var entity = db.Model.FindEntityType(typeof(FinancialAccount));

        Assert.NotNull(entity);
        Assert.Equal("finance_security", entity.GetSchema());
        Assert.Equal("financial_accounts", entity.GetTableName());

        var key = entity.FindPrimaryKey();
        Assert.NotNull(key);
        Assert.Contains(key.Properties, p => p.Name == "Id");
    }

    [Theory]
    [InlineData("Id", "id")]
    [InlineData("Scope", "scope")]
    [InlineData("OwnerUserId", "owner_user_id")]
    [InlineData("CompanyId", "company_id")]
    [InlineData("Name", "name")]
    [InlineData("Institution", "institution")]
    [InlineData("AccountType", "account_type")]
    [InlineData("CurrencyCode", "currency_code")]
    [InlineData("IsActive", "is_active")]
    [InlineData("CreatedAt", "created_at")]
    [InlineData("UpdatedAt", "updated_at")]
    [InlineData("CreatedByLoginId", "created_by_login_id")]
    public void Conta_ColunaDeveEstarMapeadaCorretamente(
        string propertyName, string expectedColumn)
    {
        using var db = CreateContext();

        var entity = db.Model.FindEntityType(typeof(FinancialAccount));
        Assert.NotNull(entity);

        var property = entity.FindProperty(propertyName);
        Assert.NotNull(property);

        var table = StoreObjectIdentifier.Table(
            "financial_accounts", "finance_security");

        Assert.Equal(
            expectedColumn,
            property.GetColumnName(table));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("A")]
    public async Task Cadastro_NomeInvalido_DeveRejeitar(string? name)
    {
        var input = new FinancialAccountInput(
            name!, "Banco teste", "checking");

        await Assert.ThrowsAsync<ArgumentException>(() =>
            CreateService().CreatePersonalAsync(
                null!, input, CancellationToken.None));
    }

    [Fact]
    public async Task Cadastro_NomeAcimaDoLimite_DeveRejeitar()
    {
        var input = new FinancialAccountInput(
            new string('A', 151), null, "checking");

        await Assert.ThrowsAsync<ArgumentException>(() =>
            CreateService().CreatePersonalAsync(
                null!, input, CancellationToken.None));
    }

    [Fact]
    public async Task Cadastro_InstituicaoAcimaDoLimite_DeveRejeitar()
    {
        var input = new FinancialAccountInput(
            "Conta teste", new string('B', 151), "checking");

        await Assert.ThrowsAsync<ArgumentException>(() =>
            CreateService().CreatePersonalAsync(
                null!, input, CancellationToken.None));
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid")]
    [InlineData("credit_card")]
    public async Task Cadastro_TipoInvalido_DeveRejeitar(string type)
    {
        var input = new FinancialAccountInput(
            "Conta teste", null, type);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            CreateService().CreatePersonalAsync(
                null!, input, CancellationToken.None));
    }

    [Fact]
    public async Task Edicao_DadosInvalidos_DeveRejeitar()
    {
        var input = new FinancialAccountInput(
            "A", null, "checking");

        await Assert.ThrowsAsync<ArgumentException>(() =>
            CreateService().UpdatePersonalAsync(
                null!, Guid.NewGuid(), input, CancellationToken.None));
    }
}