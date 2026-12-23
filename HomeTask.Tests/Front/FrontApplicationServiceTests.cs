using System.Net;
using HomeTask.Front.Models.FamilyMembers;
using HomeTask.Front.Models.TaskAssignments;
using HomeTask.Front.Models.Tasks;
using HomeTask.Front.Services;
using HomeTask.HomeTask.Core.Enums;
using HomeTask.Core.Services;
using HomeTask.HomeTask.Core.Services;
using HomeTask.HomeTask.Infra.Repositories;
using HomeTask.Tests.Infra;
using Microsoft.Extensions.Logging.Abstractions;

namespace HomeTask.Tests.Front;

public class FrontApplicationServiceTests
{
    [Fact]
    public async Task FamilyMemberServiceMapsCrudAndPagedResults()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var applicationService = new FamilyMemberService(
            new FamilyMemberRepository(database.Context),
            NullLogger<FamilyMemberService>.Instance);
        var service = new FamilyMemberApiService(applicationService);

        var created = Assert.IsType<FamilyMemberResponseModel>(await service.CreateAsync(
            new FamilyMemberCreateModel
            {
                Name = "Marina",
                Email = "marina@example.com",
                Whatsapp = "5511999990001"
            }));
        var page = await service.GetPagedAsync(1, 10, "Name", "asc", "Marina");

        Assert.Equal("Marina", created.Name);
        Assert.Equal(created.Id, Assert.Single(page.Data).Id);
        Assert.Equal(1, page.TotalRecords);

        var conflict = await Assert.ThrowsAsync<ApiProblemException>(
            () => service.CreateAsync(new FamilyMemberCreateModel
            {
                Name = "Outro nome",
                Email = "marina@example.com",
                Whatsapp = "5511999990002"
            }));
        Assert.Equal(HttpStatusCode.Conflict, conflict.StatusCode);

        await service.UpdateAsync(created.Id, new FamilyMemberUpdateModel
        {
            Name = "Marina Silva",
            Email = "marina.silva@example.com",
            Whatsapp = "5511999990002"
        });
        var updated = await service.GetByIdAsync(created.Id);

        Assert.Equal("Marina Silva", updated?.Name);
        Assert.Equal("marina.silva@example.com", updated?.Email);
        Assert.Equal("5511999990002", updated?.Whatsapp);

        await service.DeleteAsync(created.Id);
        Assert.Null(await service.GetByIdAsync(created.Id));

        var invalidPage = await Assert.ThrowsAsync<ApiProblemException>(
            () => service.GetPagedAsync(0, 10, "Name", "asc", null));
        Assert.Equal(HttpStatusCode.BadRequest, invalidPage.StatusCode);

        var missingUpdate = await Assert.ThrowsAsync<ApiProblemException>(
            () => service.UpdateAsync(Guid.NewGuid(), new FamilyMemberUpdateModel()));
        Assert.Equal(HttpStatusCode.NotFound, missingUpdate.StatusCode);
        Assert.Equal("Não foi possível concluir a operação.", missingUpdate.Message);
    }

    [Fact]
    public async Task TaskListServiceMapsCrudAndPagedResults()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var applicationService = new TaskService(
            new TaskRepository(database.Context),
            NullLogger<TaskService>.Instance);
        var service = new TaskListApiService(applicationService);

        var created = Assert.IsType<TaskListResponseModel>(await service.CreateAsync(
            new TaskListCreateModel
            {
                NameTask = "Organizar jardim",
                Description = "Regar plantas"
            }));

        Assert.Equal("Organizar jardim", created.NameTask);
        Assert.Equal("Regar plantas", created.Description);
        Assert.Equal(DateTimeKind.Utc, created.CreatedAt.Kind);
        Assert.True(created.IsActive);

        var page = await service.GetPagedAsync(1, 10, "NameTask", "asc", "jardim");
        Assert.Equal(created.Id, Assert.Single(page.Data).Id);
        Assert.Equal(1, page.TotalRecords);

        await service.UpdateAsync(created.Id, new TaskListUpdateModel
        {
            NameTask = "Organizar quintal",
            Description = "Regar plantas e flores"
        });
        var updated = await service.GetByIdAsync(created.Id);

        Assert.Equal("Organizar quintal", updated?.NameTask);
        Assert.Equal("Regar plantas e flores", updated?.Description);
        Assert.Equal(created.CreatedAt, updated?.CreatedAt);
        Assert.True(await service.DeleteAsync(created.Id));
        Assert.Null(await service.GetByIdAsync(created.Id));
    }

    [Fact]
    public async Task TaskAssignmentServiceMapsRelationsExportAndCompletionChanges()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var familyMemberService = new FamilyMemberApiService(new FamilyMemberService(
            new FamilyMemberRepository(database.Context),
            NullLogger<FamilyMemberService>.Instance));
        var taskListService = new TaskListApiService(new TaskService(
            new TaskRepository(database.Context),
            NullLogger<TaskService>.Instance));
        var assignmentService = new TaskAssignmentApiService(new TaskAssignmentService(
            new TaskAssignmentRepository(database.Context),
            new TaskRepository(database.Context),
            new FamilyMemberRepository(database.Context),
            NullLogger<TaskAssignmentService>.Instance));
        var member = Assert.IsType<FamilyMemberResponseModel>(await familyMemberService.CreateAsync(
            new FamilyMemberCreateModel
            {
                Name = "Bia",
                Email = "bia@example.com",
                Whatsapp = "5511999990002"
            }));
        var task = Assert.IsType<TaskListResponseModel>(await taskListService.CreateAsync(
            new TaskListCreateModel
            {
                NameTask = "Limpar varanda",
                Description = ""
            }));
        var dueDate = DateOnly.FromDateTime(DateTime.Today).AddDays(3);
        var assignmentStartedAt = DateTime.UtcNow;
        var assignment = Assert.IsType<TaskAssignmentResponseModel>(await assignmentService.CreateAsync(
            new TaskAssignmentCreateModel
            {
                TaskListId = task.Id,
                FamilyMemberId = member.Id,
                DueDate = dueDate
            }));
        var assignmentFinishedAt = DateTime.UtcNow;
        var secondAssignment = Assert.IsType<TaskAssignmentResponseModel>(await assignmentService.CreateAsync(
            new TaskAssignmentCreateModel
            {
                TaskListId = task.Id,
                FamilyMemberId = member.Id,
                DueDate = dueDate.AddDays(1)
            }));

        Assert.Equal(dueDate, assignment.DueDate);
        Assert.Equal(TaskState.Pending, assignment.Status);
        Assert.Null(assignment.CompletedAt);
        Assert.Equal(DateTimeKind.Utc, assignment.AssignedAt.Kind);
        Assert.InRange(assignment.AssignedAt, assignmentStartedAt, assignmentFinishedAt);
        Assert.NotEqual(assignment.Id, secondAssignment.Id);
        Assert.NotEqual(assignment.DueDate, secondAssignment.DueDate);

        var page = await assignmentService.GetPagedAsync(1, 10, "DueDate", "asc", "varanda");
        var export = await assignmentService.GetAllForExportAsync("DueDate", "asc", "varanda");
        var taskAssignments = await assignmentService.GetByTaskIdAsync(task.Id);
        var memberAssignments = await assignmentService.GetByFamilyMemberIdAsync(member.Id);

        Assert.Equal(2, page.TotalRecords);
        Assert.Equal(2, page.Data.Count);
        Assert.All(page.Data, item => Assert.Equal("Limpar varanda", item.TaskName));
        Assert.All(page.Data, item => Assert.Equal("Bia", item.FamilyMemberName));
        Assert.Equal(2, export.Count);
        Assert.Equal(2, taskAssignments.Count);
        Assert.Equal(2, memberAssignments.Count);
        Assert.Equal(assignment.Id, export[0].Id);
        Assert.Contains(taskAssignments, item => item.Id == secondAssignment.Id);

        var completionUpdateStartedAt = DateTime.UtcNow;
        await assignmentService.UpdateAsync(assignment.Id, new TaskAssignmentUpdateModel
        {
            TaskListId = task.Id,
            FamilyMemberId = member.Id,
            DueDate = dueDate.AddDays(2),
            Status = TaskState.Completed
        });
        var completionUpdateFinishedAt = DateTime.UtcNow;
        var completed = await assignmentService.GetByIdAsync(assignment.Id);

        Assert.Equal(dueDate.AddDays(2), completed?.DueDate);
        Assert.Equal(TaskState.Completed, completed?.Status);
        Assert.NotNull(completed?.CompletedAt);
        Assert.Equal(DateTimeKind.Utc, completed!.CompletedAt!.Value.Kind);
        Assert.InRange(completed.CompletedAt.Value, completionUpdateStartedAt, completionUpdateFinishedAt);

        await assignmentService.UpdateAsync(assignment.Id, new TaskAssignmentUpdateModel
        {
            TaskListId = task.Id,
            FamilyMemberId = member.Id,
            DueDate = dueDate.AddDays(2),
            Status = TaskState.Pending
        });
        var reopened = await assignmentService.GetByIdAsync(assignment.Id);
        Assert.Equal(TaskState.Pending, reopened?.Status);
        Assert.Null(reopened?.CompletedAt);

        var missingReference = await Assert.ThrowsAsync<ApiProblemException>(
            () => assignmentService.CreateAsync(new TaskAssignmentCreateModel
            {
                TaskListId = Guid.NewGuid(),
                FamilyMemberId = member.Id,
                DueDate = dueDate
            }));
        Assert.Equal(HttpStatusCode.NotFound, missingReference.StatusCode);
        Assert.False(await taskListService.DeleteAsync(task.Id));

        await assignmentService.DeleteAsync(assignment.Id);
        await assignmentService.DeleteAsync(secondAssignment.Id);
        Assert.Null(await assignmentService.GetByIdAsync(assignment.Id));
        Assert.True(await taskListService.DeleteAsync(task.Id));
    }
}
