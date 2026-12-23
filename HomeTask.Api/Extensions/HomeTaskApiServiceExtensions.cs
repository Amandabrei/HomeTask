using HomeTask.Core.Services;
using HomeTask.HomeTask.Core.Interfaces;
using HomeTask.HomeTask.Core.Services;
using HomeTask.HomeTask.Infra.Data;
using HomeTask.HomeTask.Infra.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HomeTask.Api.Extensions;

public static class HomeTaskApiServiceExtensions
{
    public static IServiceCollection AddHomeTaskApiServices(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        if (environment.IsEnvironment("Testing"))
        {
            var databasePath = Path.GetFullPath(
                Path.Combine(
                    environment.ContentRootPath,
                    "..",
                    "HomeTask.db"
                )
            );

            services.AddDbContext<HomeTaskDbContext>(options =>
                options.UseSqlite($"Data Source={databasePath}"));
        }
        else
        {
            var connectionStringName = environment.IsDevelopment()
                ? "PostgreSqlLocal"
                : environment.IsProduction()
                    ? "PostgreSqlProduction"
                    : throw new InvalidOperationException(
                        $"O ambiente '{environment.EnvironmentName}' não possui um provedor de banco configurado."
                    );

            var connectionString = configuration.GetConnectionString(
                connectionStringName
            );

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    $"A connection string 'ConnectionStrings:{connectionStringName}' não foi configurada."
                );
            }

            services.AddDbContext<HomeTaskDbContext>(options =>
                options.UseNpgsql(
                    connectionString,
                    npgsqlOptions =>
                        npgsqlOptions.MigrationsAssembly(
                            "HomeTask.PostgreSqlMigrations"
                        )
                ));
        }

        services.AddScoped<FamilyMemberService>();
        services.AddScoped<TaskService>();
        services.AddScoped<TaskAssignmentService>();

        services.AddScoped<IFamilyMemberRepository, FamilyMemberRepository>();
        services.AddScoped<ITaskRepository, TaskRepository>();
        services.AddScoped<ITaskAssignmentRepository, TaskAssignmentRepository>();

        return services;
    }
}
