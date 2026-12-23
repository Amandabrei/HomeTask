using HomeTask.HomeTask.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace HomeTask.Tests.Infra;

[CollectionDefinition("PostgreSQL DbContext factory environment", DisableParallelization = true)]
public sealed class PostgreSqlDbContextFactoryEnvironmentCollection
{
}

[Collection("PostgreSQL DbContext factory environment")]
public class PostgreSqlDbContextFactoryTests
{
    private const string EnvironmentVariable = "ASPNETCORE_ENVIRONMENT";
    private const string LocalConnectionStringVariable = "ConnectionStrings__PostgreSqlLocal";
    private const string ProductionConnectionStringVariable = "ConnectionStrings__PostgreSqlProduction";

    [Fact]
    public void CreateDbContext_ProductionEnvironmentUsesPostgreSqlAndMigrationAssembly()
    {
        WithEnvironment(
            "Production",
            "Host=localhost;Database=HomeTaskTests;Username=test;Password=test",
            () =>
            {
                using var context = new HomeTaskPostgreSqlDbContextFactory().CreateDbContext([]);

                Assert.Equal("Npgsql.EntityFrameworkCore.PostgreSQL", context.Database.ProviderName);
                Assert.Contains(
                    context.Database.GetMigrations(),
                    migration => migration.EndsWith("_InitialPostgreSqlCreate", StringComparison.Ordinal));
                Assert.Equal(
                    "Host=localhost;Database=HomeTaskTests;Username=test;Password=test",
                    context.Database.GetDbConnection().ConnectionString);
            });
    }

    [Fact]
    public void CreateDbContext_UnsupportedEnvironmentThrowsAndMissingProductionConnectionStringIsExplicit()
    {
        WithEnvironment("Staging", null, () =>
        {
            var unsupported = Assert.Throws<InvalidOperationException>(
                () => new HomeTaskPostgreSqlDbContextFactory().CreateDbContext([]));
            Assert.Contains("Staging", unsupported.Message, StringComparison.Ordinal);
        });

        WithEnvironment("Production", null, () =>
        {
            var missingConnectionString = Assert.Throws<InvalidOperationException>(
                () => new HomeTaskPostgreSqlDbContextFactory().CreateDbContext([]));
            Assert.Contains("PostgreSqlProduction", missingConnectionString.Message, StringComparison.Ordinal);
        });
    }

    private static void WithEnvironment(
        string environment,
        string? productionConnectionString,
        Action action)
    {
        var originalValues = new Dictionary<string, string?>
        {
            [EnvironmentVariable] = Environment.GetEnvironmentVariable(EnvironmentVariable),
            [LocalConnectionStringVariable] = Environment.GetEnvironmentVariable(LocalConnectionStringVariable),
            [ProductionConnectionStringVariable] = Environment.GetEnvironmentVariable(ProductionConnectionStringVariable)
        };

        try
        {
            Environment.SetEnvironmentVariable(EnvironmentVariable, environment);
            Environment.SetEnvironmentVariable(LocalConnectionStringVariable, null);
            Environment.SetEnvironmentVariable(ProductionConnectionStringVariable, productionConnectionString);
            action();
        }
        finally
        {
            foreach (var (name, value) in originalValues)
            {
                Environment.SetEnvironmentVariable(name, value);
            }
        }
    }
}
