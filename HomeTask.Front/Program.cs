using HomeTask.HomeTask.Api.Controllers;
using HomeTask.Api.Extensions;
using HomeTask.Api.Middlewares;
using HomeTask.Front.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddSimpleConsole(options =>
{
    options.TimestampFormat = "yyyy-MM-dd HH:mm:ss.fff ";
    options.UseUtcTimestamp = false;
});

// Registra o banco de dados, serviços e repositórios da API.
builder.Services.AddHomeTaskApiServices(
    builder.Configuration,
    builder.Environment
);

// Registra os controllers MVC e os controllers da API.
builder.Services
    .AddControllersWithViews()
    .AddApplicationPart(typeof(FamilyMemberController).Assembly);

builder.Services.AddScoped<FamilyMemberApiService>();
builder.Services.AddScoped<TaskListApiService>();
builder.Services.AddScoped<TaskAssignmentApiService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Disponibiliza os endpoints da API.
app.MapControllers();

// Mantém as rotas MVC do Front.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
