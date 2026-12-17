using HomeTask.Api.Controllers;
using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Api.DTOs.Requests;
using HomeTask.HomeTask.Core.Services;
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
        var assignment = new TaskAssignment(Guid.NewGuid(), Guid.NewGuid());
        _assignmentRepository.Assignments.Add(assignment);

        var result = await CreateController().Update(assignment.Id, new TaskAssignmentUpdateRequest
        {
            TaskListId = Guid.NewGuid(),
            FamilyMemberId = assignment.FamilyMemberId
        });

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        var problem = Assert.IsType<ProblemDetails>(notFound.Value);
        Assert.Equal(404, problem.Status);
        Assert.Equal("Referência não encontrada", problem.Title);
    }

    [Fact]
    public async Task Update_MissingFamilyMemberReference_ReturnsNotFoundProblemDetails()
    {
        var task = new TaskList("Lavar louça", null, DateOnly.FromDateTime(DateTime.Today).AddDays(1));
        _taskRepository.Tasks.Add(task);
        var assignment = new TaskAssignment(task.Id, Guid.NewGuid());
        _assignmentRepository.Assignments.Add(assignment);

        var result = await CreateController().Update(assignment.Id, new TaskAssignmentUpdateRequest
        {
            TaskListId = task.Id,
            FamilyMemberId = Guid.NewGuid()
        });

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        var problem = Assert.IsType<ProblemDetails>(notFound.Value);
        Assert.Equal(404, problem.Status);
        Assert.Equal("Referência não encontrada", problem.Title);
    }

    [Fact]
    public async Task Update_ValidReferences_ReturnsNoContent()
    {
        var task = new TaskList("Lavar louça", null, DateOnly.FromDateTime(DateTime.Today).AddDays(1));
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var assignment = new TaskAssignment(task.Id, member.Id);
        _taskRepository.Tasks.Add(task);
        _memberRepository.Members.Add(member);
        _assignmentRepository.Assignments.Add(assignment);
        var completedAt = DateTime.UtcNow;

        var result = await CreateController().Update(assignment.Id, new TaskAssignmentUpdateRequest
        {
            TaskListId = task.Id,
            FamilyMemberId = member.Id,
            CompletedAt = completedAt
        });

        Assert.IsType<NoContentResult>(result);
        Assert.Equal(completedAt, assignment.CompletedAt);
    }
}
