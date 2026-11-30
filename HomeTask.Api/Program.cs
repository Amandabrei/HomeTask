using System.Reflection;
using HomeTask.HomeTask.Core.Interfaces;
using HomeTask.HomeTask.Core.Services;
using HomeTask.HomeTask.Infra.Data;
using HomeTask.HomeTask.Infra.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var databasePath = Path.Combine(
    builder.Environment.ContentRootPath,
    "..",
    "HomeTask.db"
);

builder.Services.AddDbContext<HomeTaskDbContext>(options =>
    options.UseSqlite($"Data Source={databasePath}"));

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

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<HomeTaskDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();