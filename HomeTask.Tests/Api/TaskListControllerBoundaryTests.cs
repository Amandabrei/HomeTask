using HomeTask.Api.Controllers;
using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Api.DTOs.Requests;
using HomeTask.HomeTask.Core.Services;
using HomeTask.Tests.TestDoubles;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace HomeTask.Tests.Api;

public class TaskListControllerBoundaryTests
{
    [Fact]
    public async Task GetByIdAndDeleteReturnNotFoundForMissingTask()
    {
        var controller = CreateController(new InMemoryTaskRepository());

        var getResult = Assert.IsType<NotFoundObjectResult>(await controller.GetById(Guid.NewGuid()));
        var deleteResult = Assert.IsType<NotFoundObjectResult>(await controller.Delete(Guid.NewGuid()));

        Assert.Equal("Atividade não encontrada", Assert.IsType<ProblemDetails>(getResult.Value).Title);
        Assert.Equal("Atividade não encontrada", Assert.IsType<ProblemDetails>(deleteResult.Value).Title);
    }

    [Fact]
    public async Task UpdateEmptyNameReturnsBadRequest()
    {
        var repository = new InMemoryTaskRepository();
        var task = new TaskList("Tarefa", null);
        repository.Tasks.Add(task);
        var controller = CreateController(repository);

        var result = Assert.IsType<BadRequestObjectResult>(await controller.Update(task.Id, new TaskListUpdateRequest
        {
            NameTask = " ",
            Description = "Descrição"
        }));
        var problem = Assert.IsType<ProblemDetails>(result.Value);

        Assert.Equal(400, problem.Status);
        Assert.Equal("Dados inválidos", problem.Title);
    }

    [Fact]
    public async Task DeleteTaskWithAssignmentsReturnsConflict()
    {
        var repository = new InMemoryTaskRepository { HasAssignments = true };
        var task = new TaskList("Tarefa", null);
        repository.Tasks.Add(task);
        var controller = CreateController(repository);

        var result = Assert.IsType<ConflictObjectResult>(await controller.Delete(task.Id));
        var problem = Assert.IsType<ProblemDetails>(result.Value);

        Assert.Equal(409, problem.Status);
        Assert.Equal("Não foi possível excluir a atividade", problem.Title);
        Assert.Contains(task, repository.Tasks);
    }

    private static TaskListController CreateController(InMemoryTaskRepository repository)
    {
        return new TaskListController(
            new TaskService(repository, NullLogger<TaskService>.Instance),
            NullLogger<TaskListController>.Instance);
    }
}
