using System.Reflection;
using HomeTask.Api.Middlewares;
using HomeTask.HomeTask.Core.Interfaces;
using HomeTask.HomeTask.Core.Services;
using HomeTask.HomeTask.Infra.Data;
using HomeTask.HomeTask.Infra.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuração de data e hora nos logs do console.
builder.Logging.AddSimpleConsole(options =>
{
    options.TimestampFormat = "yyyy-MM-dd HH:mm:ss.fff ";
    options.UseUtcTimestamp = false;
});

if (builder.Environment.IsEnvironment("Testing"))
{
    var databasePath = Path.GetFullPath(
        Path.Combine(
            builder.Environment.ContentRootPath,
            "..",
            "HomeTask.db"
        )
    );

    builder.Services.AddDbContext<HomeTaskDbContext>(options =>
        options.UseSqlite($"Data Source={databasePath}"));
}
else
{
    var connectionStringName = builder.Environment.IsDevelopment()
        ? "PostgreSqlLocal"
        : builder.Environment.IsProduction()
            ? "PostgreSqlProduction"
            : throw new InvalidOperationException(
                $"O ambiente '{builder.Environment.EnvironmentName}' não possui um provedor de banco configurado."
            );
    var connectionString = builder.Configuration
        .GetConnectionString(connectionStringName);

    if (string.IsNullOrWhiteSpace(connectionString))
    {
        throw new InvalidOperationException(
            $"A connection string 'ConnectionStrings:{connectionStringName}' não foi configurada."
        );
    }

    builder.Services.AddDbContext<HomeTaskDbContext>(options =>
        options.UseNpgsql(
            connectionString,
            npgsqlOptions =>
                npgsqlOptions.MigrationsAssembly(
                    "HomeTask.PostgreSqlMigrations"
                )
        ));
}

builder.Services.AddControllers();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "HomeTask API",
        Version = "v1",
        Description = "API para gerenciamento de tarefas e organização familiar. "
                    + "Permite cadastrar membros, criar tarefas e atribuí-las aos integrantes da família."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    options.IncludeXmlComments(xmlPath);
});

builder.Services.AddScoped<FamilyMemberService>();
builder.Services.AddScoped<TaskService>();
builder.Services.AddScoped<TaskAssignmentService>();

builder.Services.AddScoped<IFamilyMemberRepository, FamilyMemberRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<ITaskAssignmentRepository, TaskAssignmentRepository>();

var app = builder.Build();

app.UseMiddleware<RequestLoggingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
