using HomeTask.Front.Controllers;
using HomeTask.Front.Models.Tasks;
using HomeTask.Front.Services;
using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Core.Services;
using HomeTask.HomeTask.Infra.Repositories;
using HomeTask.Tests.Infra;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Logging.Abstractions;
using System.Reflection;

namespace HomeTask.Tests.Front;

public class TaskListMvcControllerTests
{
    [Fact]
    public async Task Create_PostPersistsTaskAndRedirectsToTaskList()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var taskService = new TaskService(
            new TaskRepository(database.Context),
            NullLogger<TaskService>.Instance);
        var adapter = new TaskListApiService(taskService);
        var controller = new TaskListController(adapter)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), new TestTempDataProvider())
        };
        var model = new TaskListCreateModel
        {
            NameTask = "Cadastrar pelo MVC",
            Description = "Criada pelo formulário de tarefas"
        };

        var result = await controller.Create(model);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(TaskListController.Index), redirect.ActionName);
        Assert.Equal("Tarefa cadastrada com sucesso!", controller.TempData["Success"]);

        var page = await adapter.GetPagedAsync(1, 10, "NameTask", "asc", null);
        var createdTask = Assert.Single(page.Data);
        Assert.Equal(model.NameTask, createdTask.NameTask);
        Assert.Equal(model.Description, createdTask.Description);
        Assert.True(createdTask.IsActive);

        var postRoute = typeof(TaskListController)
            .GetMethod(nameof(TaskListController.Create), new[] { typeof(TaskListCreateModel) })?
            .GetCustomAttribute<HttpPostAttribute>();
        Assert.Equal("/TaskList/Create", postRoute?.Template);
        Assert.Equal("TaskListMvcCreate", postRoute?.Name);
    }

    [Fact]
    public async Task Delete_PostDeletesTaskAndRedirectsToTaskList()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var taskService = new TaskService(
            new TaskRepository(database.Context),
            NullLogger<TaskService>.Instance);
        var adapter = new TaskListApiService(taskService);
        var task = Assert.IsType<TaskListResponseModel>(await adapter.CreateAsync(new TaskListCreateModel
        {
            NameTask = "Excluir pelo MVC",
            Description = "Tarefa sem atribuições"
        }));
        var controller = new TaskListController(adapter)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), new TestTempDataProvider())
        };

        var result = await controller.DeleteConfirmed(task.Id);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(TaskListController.Index), redirect.ActionName);
        Assert.Equal("Tarefa excluída com sucesso!", controller.TempData["Success"]);
        Assert.Null(await adapter.GetByIdAsync(task.Id));

        var postMethod = typeof(TaskListController)
            .GetMethod(nameof(TaskListController.DeleteConfirmed), new[] { typeof(Guid) });
        var postRoute = postMethod?.GetCustomAttribute<HttpPostAttribute>();
        Assert.Equal("/TaskList/Delete", postRoute?.Template);
        Assert.Equal("TaskListMvcDelete", postRoute?.Name);
        Assert.NotNull(postMethod?.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
    }

    [Fact]
    public async Task Delete_PostRedirectsWithConflictMessageWhenTaskHasAssignments()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var taskService = new TaskService(
            new TaskRepository(database.Context),
            NullLogger<TaskService>.Instance);
        var adapter = new TaskListApiService(taskService);
        var task = Assert.IsType<TaskListResponseModel>(await adapter.CreateAsync(new TaskListCreateModel
        {
            NameTask = "Tarefa atribuída",
            Description = "Não pode ser excluída"
        }));
        var member = new FamilyMember(
            "Ana",
            "ana@example.com",
            "5511999990001");
        await new FamilyMemberRepository(database.Context).AddAsync(member);
        await new TaskAssignmentRepository(database.Context).AddAsync(
            new TaskAssignment(task.Id, member.Id, DateOnly.FromDateTime(DateTime.Today).AddDays(1)));
        var controller = new TaskListController(adapter)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), new TestTempDataProvider())
        };

        var result = await controller.DeleteConfirmed(task.Id);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(TaskListController.Index), redirect.ActionName);
        Assert.Equal(
            "Não foi possível excluir a tarefa. Remova as atribuições antes de excluí-la.",
            controller.TempData["Error"]);
        Assert.NotNull(await adapter.GetByIdAsync(task.Id));
    }

    private sealed class TestTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) =>
            new Dictionary<string, object>();

        public void SaveTempData(HttpContext context, IDictionary<string, object> values)
        {
        }
    }
}
