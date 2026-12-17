using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace HomeTask.HomeTask.Infra.Data
{
    public class HomeTaskPostgreSqlDbContextFactory
        : IDesignTimeDbContextFactory<HomeTaskDbContext>
    {
        public HomeTaskDbContext CreateDbContext(string[] args)
        {
            var environment = Environment.GetEnvironmentVariable(
                "ASPNETCORE_ENVIRONMENT") ?? "Development";
            var connectionStringName = environment switch
            {
                "Development" => "PostgreSqlLocal",
                "Production" => "PostgreSqlProduction",
                _ => throw new InvalidOperationException(
                    $"The environment '{environment}' is not supported for PostgreSQL design-time operations.")
            };
            var connectionString = Environment.GetEnvironmentVariable(
                $"ConnectionStrings__{connectionStringName}");

            if (string.IsNullOrWhiteSpace(connectionString)
                && environment == "Development")
            {
                var configuration = new ConfigurationBuilder()
                    .AddUserSecrets<HomeTaskPostgreSqlDbContextFactory>(optional: true)
                    .Build();
                connectionString = configuration.GetConnectionString(connectionStringName);
            }

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    $"Configure 'ConnectionStrings:{connectionStringName}' in User Secrets (Development) or 'ConnectionStrings__{connectionStringName}' in the environment before using PostgreSQL design-time tooling.");
            }

            var optionsBuilder =
                new DbContextOptionsBuilder<HomeTaskDbContext>();

            optionsBuilder.UseNpgsql(
                connectionString,
                options =>
                    options.MigrationsAssembly(
                        "HomeTask.PostgreSqlMigrations"
                    )
            );

            return new HomeTaskDbContext(optionsBuilder.Options);
        }
    }
}
