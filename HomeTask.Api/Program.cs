using System.Reflection;
using HomeTask.Api.Extensions;
using HomeTask.Api.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Configuração de data e hora nos logs do console.
builder.Logging.AddSimpleConsole(options =>
{
    options.TimestampFormat = "yyyy-MM-dd HH:mm:ss.fff ";
    options.UseUtcTimestamp = false;
});

// Registra o banco de dados, serviços e repositórios.
builder.Services.AddHomeTaskApiServices(
    builder.Configuration,
    builder.Environment
);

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

var app = builder.Build();

app.UseMiddleware<RequestLoggingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
