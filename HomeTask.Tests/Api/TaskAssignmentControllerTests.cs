using HomeTask.Api.Controllers;
using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Api.DTOs.Requests;
using HomeTask.Core.Services;
using HomeTask.HomeTask.Core.Enums;
using HomeTask.Tests.TestDoubles;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace HomeTask.Tests.Api;

public class TaskAssignmentControllerTests
{
    private readonly InMemoryTaskAssignmentRepository _assignmentRepository = new();
    private readonly InMemoryTaskRepository _taskRepository = new();
    private readonly InMemoryFamilyMemberRepository _memberRepository = new();

    private TaskAssignmentController CreateController() => new(
        new TaskAssignmentService(
            _assignmentRepository,
            _taskRepository,
            _memberRepository,
            NullLogger<TaskAssignmentService>.Instance),
        NullLogger<TaskAssignmentController>.Instance);

    [Fact]
    public async Task Update_MissingTaskReference_ReturnsNotFoundProblemDetails()
    {
        var assignment = new TaskAssignment(Guid.NewGuid(), Guid.NewGuid(), DateOnly.FromDateTime(DateTime.Today).AddDays(1));
        _assignmentRepository.Assignments.Add(assignment);

        var result = await CreateController().Update(assignment.Id, new TaskAssignmentUpdateRequest
        {
            TaskListId = Guid.NewGuid(),
            FamilyMemberId = assignment.FamilyMemberId,
            DueDate = assignment.DueDate,
            Status = TaskState.Pending
        });

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        var problem = Assert.IsType<ProblemDetails>(notFound.Value);
        Assert.Equal(404, problem.Status);
        Assert.Equal("Referência não encontrada", problem.Title);
    }

    [Fact]
    public async Task Update_MissingFamilyMemberReference_ReturnsNotFoundProblemDetails()
    {
        var task = new TaskList("Lavar louça", null);
        _taskRepository.Tasks.Add(task);
        var assignment = new TaskAssignment(task.Id, Guid.NewGuid(), DateOnly.FromDateTime(DateTime.Today).AddDays(1));
        _assignmentRepository.Assignments.Add(assignment);

        var result = await CreateController().Update(assignment.Id, new TaskAssignmentUpdateRequest
        {
            TaskListId = task.Id,
            FamilyMemberId = Guid.NewGuid(),
            DueDate = assignment.DueDate,
            Status = TaskState.Pending
        });

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        var problem = Assert.IsType<ProblemDetails>(notFound.Value);
        Assert.Equal(404, problem.Status);
        Assert.Equal("Referência não encontrada", problem.Title);
    }

    [Fact]
    public async Task Update_ValidReferences_ReturnsNoContent()
    {
        var task = new TaskList("Lavar louça", null);
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var dueDate = DateOnly.FromDateTime(DateTime.Today).AddDays(1);
        var assignment = new TaskAssignment(task.Id, member.Id, dueDate);
        _taskRepository.Tasks.Add(task);
        _memberRepository.Members.Add(member);
        _assignmentRepository.Assignments.Add(assignment);
        var requestedCompletedAt = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc);
        var updateStartedAt = DateTime.UtcNow;

        var result = await CreateController().Update(assignment.Id, new TaskAssignmentUpdateRequest
        {
            TaskListId = task.Id,
            FamilyMemberId = member.Id,
            DueDate = dueDate,
            Status = TaskState.Completed
        });
        var updateFinishedAt = DateTime.UtcNow;
        var actualCompletedAt = Assert.IsType<DateTime>(assignment.CompletedAt);

        Assert.IsType<NoContentResult>(result);
        Assert.Equal(DateTimeKind.Utc, actualCompletedAt.Kind);
        Assert.InRange(actualCompletedAt, updateStartedAt, updateFinishedAt);
        Assert.NotEqual(requestedCompletedAt, actualCompletedAt);
    }
}
