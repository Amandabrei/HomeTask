using HomeTask.Api.Controllers;
using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Api.DTOs.Requests;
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
            Description = "Após o jantar"
        });

        var created = Assert.IsType<CreatedAtActionResult>(result);
        var response = Assert.IsType<global::HomeTask.HomeTask.Api.DTOs.Responses.TaskListResponse>(created.Value);
        Assert.Equal("Lavar louça", response.NameTask);
        Assert.Equal("Após o jantar", response.Description);
        Assert.Equal(DateTimeKind.Utc, response.CreatedAt.Kind);
        Assert.True(response.IsActive);
        Assert.Single(_repository.Tasks);
    }

    [Fact]
    public async Task Create_EmptyName_ReturnsBadRequest()
    {
        var result = await CreateController().Create(new TaskListCreateRequest
        {
            NameTask = " ",
            Description = "Após o jantar"
        });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, Assert.IsType<ProblemDetails>(badRequest.Value).Status);
        Assert.Empty(_repository.Tasks);
    }

    [Fact]
    public async Task Update_MissingTask_ReturnsNotFound()
    {
        var result = await CreateController().Update(Guid.NewGuid(), new TaskListUpdateRequest
        {
            NameTask = "Lavar louça",
            Description = "Após o jantar"
        });

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal(404, Assert.IsType<ProblemDetails>(notFound.Value).Status);
    }
}
