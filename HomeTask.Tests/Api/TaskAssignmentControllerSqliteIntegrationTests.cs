using HomeTask.Api.Controllers;
using HomeTask.Core.Domain.Entities;
using HomeTask.Core.Models.Responses;
using HomeTask.HomeTask.Api.DTOs.Requests;
using HomeTask.Core.Services;
using HomeTask.HomeTask.Core.Enums;
using HomeTask.HomeTask.Core.Services;
using HomeTask.HomeTask.Infra.Repositories;
using HomeTask.Tests.Infra;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace HomeTask.Tests.Api;

public class TaskAssignmentControllerSqliteIntegrationTests
{
    [Fact]
    public async Task GetAllReturnsEmptyListWhenDatabaseHasNoAssignments()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var controller = CreateController(database.Context);

        var result = Assert.IsType<OkObjectResult>(await controller.GetAll());
        var assignments = Assert.IsAssignableFrom<IEnumerable<global::HomeTask.HomeTask.Api.DTOs.Responses.TaskAssignmentResponse>>(result.Value);

        Assert.Empty(assignments);
    }

    [Fact]
    public async Task GetByIdAndGetAllReturnPersistedAssignment()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var records = await AddAssignmentAsync(database.Context);
        var controller = CreateController(database.Context);

        var byId = Assert.IsType<OkObjectResult>(await controller.GetById(records.Assignment.Id));
        var response = Assert.IsType<global::HomeTask.HomeTask.Api.DTOs.Responses.TaskAssignmentResponse>(byId.Value);
        var all = Assert.IsAssignableFrom<IEnumerable<global::HomeTask.HomeTask.Api.DTOs.Responses.TaskAssignmentResponse>>(
            Assert.IsType<OkObjectResult>(await controller.GetAll()).Value);
        var missing = Assert.IsType<NotFoundObjectResult>(await controller.GetById(Guid.NewGuid()));

        Assert.Equal(records.Assignment.Id, response.Id);
        Assert.Equal(records.Task.Id, response.TaskListId);
        Assert.Equal(records.Member.Id, response.FamilyMemberId);
        Assert.Equal(records.Assignment.Id, Assert.Single(all).Id);
        Assert.Equal(404, Assert.IsType<ProblemDetails>(missing.Value).Status);
    }

    [Fact]
    public async Task GetPagedReturnsJoinedDataAndBadRequestForInvalidPage()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var records = await AddAssignmentAsync(database.Context);
        var controller = CreateController(database.Context);

        var success = Assert.IsType<OkObjectResult>(await controller.GetPaged(1, 1, "TaskName", "asc", "Lavar"));
        var response = Assert.IsType<global::HomeTask.Core.Models.Responses.PagedResponse<TaskAssignmentPagedItem>>(success.Value);
        var item = Assert.Single(response.Data);
        var invalid = Assert.IsType<BadRequestObjectResult>(await controller.GetPaged(0));

        Assert.Equal(1, response.TotalRecords);
        Assert.Equal(1, response.TotalPages);
        Assert.Equal(records.Task.NameTask, item.TaskName);
        Assert.Equal(records.Member.Name, item.FamilyMemberName);
        Assert.Equal(records.Assignment.DueDate, item.DueDate);
        Assert.Equal(records.Assignment.Status, item.Status);
        Assert.Equal(400, Assert.IsType<ProblemDetails>(invalid.Value).Status);
    }

    [Fact]
    public async Task GetPagedRethrowsUnexpectedRepositoryFailure()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var controller = CreateController(database.Context);
        await database.Context.DisposeAsync();

        await Assert.ThrowsAsync<ObjectDisposedException>(() => controller.GetPaged());
    }

    [Fact]
    public async Task GetByTaskAndMemberReturnsAssignmentsOrNotFound()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var records = await AddAssignmentAsync(database.Context);
        var controller = CreateController(database.Context);

        var byTask = Assert.IsAssignableFrom<IEnumerable<global::HomeTask.HomeTask.Api.DTOs.Responses.TaskAssignmentResponse>>(
            Assert.IsType<OkObjectResult>(await controller.GetByTaskId(records.Task.Id)).Value);
        var byMember = Assert.IsAssignableFrom<IEnumerable<global::HomeTask.HomeTask.Api.DTOs.Responses.TaskAssignmentResponse>>(
            Assert.IsType<OkObjectResult>(await controller.GetByFamilyMemberId(records.Member.Id)).Value);
        var unknownTask = Assert.IsType<OkObjectResult>(await controller.GetByTaskId(Guid.NewGuid()));
        var unknownMember = Assert.IsType<OkObjectResult>(await controller.GetByFamilyMemberId(Guid.NewGuid()));

        Assert.Equal(records.Assignment.Id, Assert.Single(byTask).Id);
        Assert.Equal(records.Assignment.Id, Assert.Single(byMember).Id);
        Assert.Empty(Assert.IsAssignableFrom<IEnumerable<global::HomeTask.HomeTask.Api.DTOs.Responses.TaskAssignmentResponse>>(unknownTask.Value));
        Assert.Empty(Assert.IsAssignableFrom<IEnumerable<global::HomeTask.HomeTask.Api.DTOs.Responses.TaskAssignmentResponse>>(unknownMember.Value));
    }

    [Fact]
    public async Task CreatePersistsAssignmentAndMapsInvalidOrMissingReferences()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var records = await AddReferencesAsync(database.Context);
        var controller = CreateController(database.Context);

        var dueDate = DateOnly.FromDateTime(DateTime.Today).AddDays(2);
        var created = Assert.IsType<CreatedAtActionResult>(await controller.Create(new TaskAssignmentCreateRequest
        {
            TaskListId = records.Task.Id,
            FamilyMemberId = records.Member.Id,
            DueDate = dueDate
        }));
        var response = Assert.IsType<global::HomeTask.HomeTask.Api.DTOs.Responses.TaskAssignmentResponse>(created.Value);
        var invalid = Assert.IsType<BadRequestObjectResult>(await controller.Create(new TaskAssignmentCreateRequest
        {
            TaskListId = Guid.Empty,
            FamilyMemberId = records.Member.Id,
            DueDate = dueDate
        }));
        var missing = Assert.IsType<NotFoundObjectResult>(await controller.Create(new TaskAssignmentCreateRequest
        {
            TaskListId = Guid.NewGuid(),
            FamilyMemberId = records.Member.Id,
            DueDate = dueDate
        }));
        var persisted = await new TaskAssignmentRepository(database.Context).GetByIdAsync(response.Id);

        Assert.Equal(records.Task.Id, response.TaskListId);
        Assert.Equal(records.Member.Id, response.FamilyMemberId);
        Assert.Equal(dueDate, response.DueDate);
        Assert.Equal(TaskState.Pending, response.Status);
        Assert.Null(response.CompletedAt);
        Assert.Equal(response.Id, persisted?.Id);
        Assert.Equal(400, Assert.IsType<ProblemDetails>(invalid.Value).Status);
        Assert.Equal(404, Assert.IsType<ProblemDetails>(missing.Value).Status);
    }

    [Fact]
    public async Task UpdateValidatesReferencesPersistsChangesAndHandlesMissingAssignment()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var original = await AddAssignmentAsync(database.Context);
        var replacement = await AddReferencesAsync(database.Context, "Arrumar sala", "Bia");
        var controller = CreateController(database.Context);
        var updateStartedAt = DateTime.UtcNow;
        var updatedDueDate = DateOnly.FromDateTime(DateTime.Today).AddDays(4);

        var updated = await controller.Update(original.Assignment.Id, new TaskAssignmentUpdateRequest
        {
            TaskListId = replacement.Task.Id,
            FamilyMemberId = replacement.Member.Id,
            DueDate = updatedDueDate,
            Status = TaskState.Completed
        });
        var updateFinishedAt = DateTime.UtcNow;
        var actualCompletedAt = Assert.IsType<DateTime>(original.Assignment.CompletedAt);
        var invalid = Assert.IsType<BadRequestObjectResult>(await controller.Update(original.Assignment.Id, new TaskAssignmentUpdateRequest
        {
            TaskListId = Guid.Empty,
            FamilyMemberId = replacement.Member.Id,
            DueDate = updatedDueDate,
            Status = TaskState.Pending
        }));
        var missingReference = Assert.IsType<NotFoundObjectResult>(await controller.Update(original.Assignment.Id, new TaskAssignmentUpdateRequest
        {
            TaskListId = Guid.NewGuid(),
            FamilyMemberId = replacement.Member.Id,
            DueDate = updatedDueDate,
            Status = TaskState.Pending
        }));
        var missingAssignment = Assert.IsType<NotFoundObjectResult>(await controller.Update(Guid.NewGuid(), new TaskAssignmentUpdateRequest()));
        await database.Context.Entry(original.Assignment).ReloadAsync();
        var persisted = await new TaskAssignmentRepository(database.Context).GetByIdAsync(original.Assignment.Id);

        Assert.IsType<NoContentResult>(updated);
        Assert.Equal(replacement.Task.Id, persisted?.TaskListId);
        Assert.Equal(replacement.Member.Id, persisted?.FamilyMemberId);
        Assert.Equal(updatedDueDate, persisted?.DueDate);
        Assert.Equal(TaskState.Completed, persisted?.Status);
        Assert.Equal(DateTimeKind.Utc, actualCompletedAt.Kind);
        Assert.InRange(actualCompletedAt, updateStartedAt, updateFinishedAt);
        Assert.Equal(actualCompletedAt, persisted?.CompletedAt);
        Assert.Equal(400, Assert.IsType<ProblemDetails>(invalid.Value).Status);
        Assert.Equal(404, Assert.IsType<ProblemDetails>(missingReference.Value).Status);
        Assert.Equal("Atribuição não encontrada", Assert.IsType<ProblemDetails>(missingAssignment.Value).Title);
    }

    [Fact]
    public async Task DeleteRemovesAssignmentAndReturnsNotFoundWhenRepeated()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var records = await AddAssignmentAsync(database.Context);
        var controller = CreateController(database.Context);

        var deleted = await controller.Delete(records.Assignment.Id);
        var missing = Assert.IsType<NotFoundObjectResult>(await controller.Delete(records.Assignment.Id));

        Assert.IsType<NoContentResult>(deleted);
        Assert.Null(await new TaskAssignmentRepository(database.Context).GetByIdAsync(records.Assignment.Id));
        Assert.Equal(404, Assert.IsType<ProblemDetails>(missing.Value).Status);
    }

    private static TaskAssignmentController CreateController(global::HomeTask.HomeTask.Infra.Data.HomeTaskDbContext context)
    {
        var assignmentRepository = new TaskAssignmentRepository(context);
        var taskRepository = new TaskRepository(context);
        var memberRepository = new FamilyMemberRepository(context);
        var service = new TaskAssignmentService(
            assignmentRepository,
            taskRepository,
            memberRepository,
            NullLogger<TaskAssignmentService>.Instance);
        return new TaskAssignmentController(service, NullLogger<TaskAssignmentController>.Instance);
    }

    private static async Task<(TaskList Task, FamilyMember Member, TaskAssignment Assignment)> AddAssignmentAsync(
        global::HomeTask.HomeTask.Infra.Data.HomeTaskDbContext context)
    {
        var records = await AddReferencesAsync(context);
        var assignment = new TaskAssignment(
            records.Task.Id,
            records.Member.Id,
            DateOnly.FromDateTime(DateTime.Today).AddDays(1));
        await new TaskAssignmentRepository(context).AddAsync(assignment);
        return (records.Task, records.Member, assignment);
    }

    private static async Task<(TaskList Task, FamilyMember Member)> AddReferencesAsync(
        global::HomeTask.HomeTask.Infra.Data.HomeTaskDbContext context,
        string taskName = "Lavar louça",
        string memberName = "Ana")
    {
        var task = new TaskList(taskName, "Depois do jantar");
        var whatsapp = memberName == "Ana" ? "5511999990001" : "5511999990002";
        var member = new FamilyMember(memberName, $"{memberName.ToLowerInvariant()}@example.com", whatsapp);
        await new TaskRepository(context).AddAsync(task);
        await new FamilyMemberRepository(context).AddAsync(member);
        return (task, member);
    }
}
