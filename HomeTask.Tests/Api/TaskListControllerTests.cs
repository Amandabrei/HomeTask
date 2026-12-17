using HomeTask.Api.Controllers;
using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Api.DTOs.Requests;
using HomeTask.HomeTask.Core.Enums;
using HomeTask.HomeTask.Core.Services;
using HomeTask.Tests.TestDoubles;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace HomeTask.Tests.Api;

public class TaskListControllerTests
{
    private readonly InMemoryTaskRepository _repository = new();
    private TaskListController CreateController() => new(
        new TaskService(_repository, NullLogger<TaskService>.Instance),
        NullLogger<TaskListController>.Instance);

    [Fact]
    public async Task Create_ValidRequest_ReturnsCreatedResponse()
    {
        var result = await CreateController().Create(new TaskListCreateRequest
        {
            NameTask = "Lavar louça",
            Description = "Após o jantar",
            DueDate = DateOnly.FromDateTime(DateTime.Today).AddDays(1)
        });

        var created = Assert.IsType<CreatedAtActionResult>(result);
        var response = Assert.IsType<global::HomeTask.HomeTask.Api.DTOs.Responses.TaskListResponse>(created.Value);
        Assert.Equal("Lavar louça", response.NameTask);
        Assert.Equal(DateOnly.FromDateTime(DateTime.Today).AddDays(1), response.DueDate);
        Assert.Equal(TaskState.Pending, response.Status);
        Assert.Single(_repository.Tasks);
    }

    [Fact]
    public async Task UpdateStatus_InvalidStatus_ReturnsBadRequest()
    {
        var result = await CreateController().UpdateStatus(Guid.NewGuid(), new UpdateTaskStatusRequest { Status = (TaskState)42 });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, Assert.IsType<ProblemDetails>(badRequest.Value).Status);
    }

    [Fact]
    public async Task UpdateStatus_MissingTask_ReturnsNotFound()
    {
        var result = await CreateController().UpdateStatus(Guid.NewGuid(), new UpdateTaskStatusRequest { Status = TaskState.Completed });

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal(404, Assert.IsType<ProblemDetails>(notFound.Value).Status);
    }
}
