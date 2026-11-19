using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SGA.Infrastructure;
using Xunit;

namespace SGA.Finance.Tests;

public sealed class FinanceConnectionSecurityTests
{
    private static void ValidateConfiguration(
        string sgaUser,
        string financeUser,
        string financeDatabase)
    {
        var values = new Dictionary<string, string?>
        {
            ["ConnectionStrings:SgaDb"] =
                $"Host=localhost;Database=SGA-HOMOLOG;Username={sgaUser};Password=fake",
            ["ConnectionStrings:FinanceDb"] =
                $"Host=localhost;Database={financeDatabase};Username={financeUser};Password=fake"
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(values)
            .Build();

        var services = new ServiceCollection();

        services.AddInfrastructure(configuration);
    }

    [Fact]
    public void FinanceDb_NaoDeveAceitarAdministrador()
    {
        Assert.Throws<InvalidOperationException>(() =>
            ValidateConfiguration(
                "brgaapsql", "brgaapsql", "SGA-HOMOLOG"));
    }

    [Fact]
    public void FinanceDb_NaoDeveAceitarProducao()
    {
        Assert.Throws<InvalidOperationException>(() =>
            ValidateConfiguration(
                "brgaapsql", "sga_finance_runtime", "SGA-PROD"));
    }

    [Fact]
    public void FinanceDb_NaoDeveCompartilharIdentidade()
    {
        Assert.Throws<InvalidOperationException>(() =>
            ValidateConfiguration(
                "sga_finance_runtime",
                "sga_finance_runtime",
                "SGA-HOMOLOG"));
    }

    [Fact]
    public void FinanceDb_DeveAceitarConectorExclusivoEmHomologacao()
    {
        var exception = Record.Exception(() =>
            ValidateConfiguration(
                "brgaapsql",
                "sga_finance_connector",
                "SGA-HOMOLOG"));

        Assert.Null(exception);
    }

    [Fact]
    public void FinanceDb_NaoDeveAceitarRuntimeComoLogin()
    {
        Assert.Throws<InvalidOperationException>(() =>
            ValidateConfiguration(
                "brgaapsql",
                "sga_finance_runtime",
                "SGA-HOMOLOG"));
    }
}