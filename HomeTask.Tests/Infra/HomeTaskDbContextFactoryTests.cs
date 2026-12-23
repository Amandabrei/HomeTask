using HomeTask.HomeTask.Infra.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HomeTask.Tests.Infra;

[CollectionDefinition("DbContext factory current directory", DisableParallelization = true)]
public sealed class DbContextFactoryCurrentDirectoryCollection
{
}

[Collection("DbContext factory current directory")]
public class HomeTaskDbContextFactoryTests
{
    [Fact]
    public async Task CreateDbContext_ConfiguresSqliteAndMigratesOnlyItsTemporaryDatabase()
    {
        var temporaryRoot = Path.Combine(
            Path.GetTempPath(),
            $"HomeTaskDbContextFactoryTests-{Guid.NewGuid():N}");
        var workingDirectory = Path.Combine(temporaryRoot, "working");
        Directory.CreateDirectory(workingDirectory);
        var originalDirectory = Directory.GetCurrentDirectory();
        HomeTaskDbContext? context = null;

        try
        {
            Directory.SetCurrentDirectory(workingDirectory);
            context = new HomeTaskDbContextFactory().CreateDbContext([]);
            Directory.SetCurrentDirectory(originalDirectory);

            var connectionString = new SqliteConnectionStringBuilder(
                context.Database.GetDbConnection().ConnectionString);
            var expectedDatabasePath = Path.Combine(temporaryRoot, "HomeTask.db");

            Assert.Equal("Microsoft.EntityFrameworkCore.Sqlite", context.Database.ProviderName);
            Assert.Equal(expectedDatabasePath, Path.GetFullPath(connectionString.DataSource));
            Assert.False(File.Exists(expectedDatabasePath));

            await context.DisposeAsync();
            var options = new DbContextOptionsBuilder<HomeTaskDbContext>()
                .UseSqlite($"Data Source={expectedDatabasePath}")
                .ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning))
                .Options;
            context = new HomeTaskDbContext(options);
            await context.Database.MigrateAsync();

            Assert.True(File.Exists(expectedDatabasePath));
            await context.Database.OpenConnectionAsync();
            var tables = new List<string>();
            await using (var command = context.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = "SELECT name FROM sqlite_master WHERE type = 'table'";
                await using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    tables.Add(reader.GetString(0));
                }
            }

            Assert.Contains("FamilyMembers", tables);
            Assert.Contains("Tasks", tables);
            Assert.Contains("TaskAssignments", tables);
            await context.Database.CloseConnectionAsync();
        }
        finally
        {
            Directory.SetCurrentDirectory(originalDirectory);
            if (context is not null)
            {
                await context.DisposeAsync();
            }

            SqliteConnection.ClearAllPools();
            if (Directory.Exists(temporaryRoot))
            {
                Directory.Delete(temporaryRoot, recursive: true);
            }
        }
    }
}
