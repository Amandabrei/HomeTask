using HomeTask.Api.Controllers;
using HomeTask.Core.Domain.Entities;
using HomeTask.Core.Services;
using HomeTask.HomeTask.Api.DTOs.Responses;
using HomeTask.HomeTask.Core.Enums;
using HomeTask.Tests.TestDoubles;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace HomeTask.Tests.Api;

public class TaskAssignmentControllerRetrievalTests
{
    private readonly InMemoryTaskRepository _taskRepository = new();
    private readonly InMemoryFamilyMemberRepository _memberRepository = new();
    private readonly InMemoryTaskAssignmentRepository _assignmentRepository;

    public TaskAssignmentControllerRetrievalTests()
    {
        _assignmentRepository = new(_taskRepository, _memberRepository);
    }

    [Fact]
    public async Task GetByTaskId_ReturnsMappedAssignmentsForRequestedTask()
    {
        var (task, member, assignment, unrelated) = AddAssignments();

        var result = Assert.IsType<OkObjectResult>(
            await CreateController().GetByTaskId(task.Id));
        var responses = Assert.IsAssignableFrom<IEnumerable<TaskAssignmentResponse>>(result.Value);
        var response = Assert.Single(responses);

        Assert.Equal(assignment.Id, response.Id);
        Assert.Equal(task.Id, response.TaskListId);
        Assert.Equal(member.Id, response.FamilyMemberId);
        Assert.Equal(assignment.DueDate, response.DueDate);
        Assert.Equal(assignment.Status, response.Status);
        Assert.Equal(assignment.AssignedAt, response.AssignedAt);
        Assert.Equal(assignment.CompletedAt, response.CompletedAt);
        Assert.NotEqual(assignment.Id, unrelated.Id);
    }

    [Fact]
    public async Task GetByFamilyMemberId_ReturnsMappedAssignmentsForRequestedMember()
    {
        var (task, member, assignment, unrelated) = AddAssignments();

        var result = Assert.IsType<OkObjectResult>(
            await CreateController().GetByFamilyMemberId(member.Id));
        var responses = Assert.IsAssignableFrom<IEnumerable<TaskAssignmentResponse>>(result.Value);
        var response = Assert.Single(responses);

        Assert.Equal(assignment.Id, response.Id);
        Assert.Equal(task.Id, response.TaskListId);
        Assert.Equal(member.Id, response.FamilyMemberId);
        Assert.Equal(assignment.DueDate, response.DueDate);
        Assert.Equal(assignment.Status, response.Status);
        Assert.Equal(assignment.AssignedAt, response.AssignedAt);
        Assert.Equal(assignment.CompletedAt, response.CompletedAt);
        Assert.NotEqual(assignment.Id, unrelated.Id);
    }

    [Fact]
    public async Task GetByTaskId_EmptyIdReturnsBadRequestProblemDetails()
    {
        var result = Assert.IsType<BadRequestObjectResult>(
            await CreateController().GetByTaskId(Guid.Empty));
        var problem = Assert.IsType<ProblemDetails>(result.Value);

        Assert.Equal(400, problem.Status);
        Assert.Equal("Identificador inválido", problem.Title);
        Assert.Contains("obrigatório", problem.Detail, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task GetByFamilyMemberId_EmptyIdReturnsBadRequestProblemDetails()
    {
        var result = Assert.IsType<BadRequestObjectResult>(
            await CreateController().GetByFamilyMemberId(Guid.Empty));
        var problem = Assert.IsType<ProblemDetails>(result.Value);

        Assert.Equal(400, problem.Status);
        Assert.Equal("Identificador inválido", problem.Title);
        Assert.Contains("obrigatório", problem.Detail, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Update_MissingAssignmentReturnsNotFoundProblemDetails()
    {
        var result = Assert.IsType<NotFoundObjectResult>(
            await CreateController().Update(Guid.NewGuid(), null!));
        var problem = Assert.IsType<ProblemDetails>(result.Value);

        Assert.Equal(404, problem.Status);
        Assert.Equal("Atribuição não encontrada", problem.Title);
        Assert.Contains("identificador informado", problem.Detail, StringComparison.OrdinalIgnoreCase);
    }

    private TaskAssignmentController CreateController() => new(
        new TaskAssignmentService(
            _assignmentRepository,
            _taskRepository,
            _memberRepository,
            NullLogger<TaskAssignmentService>.Instance),
        NullLogger<TaskAssignmentController>.Instance);

    private (TaskList Task, FamilyMember Member, TaskAssignment Assignment, TaskAssignment Unrelated)
        AddAssignments()
    {
        var task = new TaskList("Lavar louça", "Após o jantar");
        var otherTask = new TaskList("Limpar cozinha", null);
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var otherMember = new FamilyMember("Bia", "bia@example.com", "5511999990002");
        _taskRepository.Tasks.AddRange([task, otherTask]);
        _memberRepository.Members.AddRange([member, otherMember]);

        var assignment = new TaskAssignment(task.Id, member.Id, new DateOnly(2026, 12, 24))
        {
            AssignedAt = new DateTime(2026, 12, 20, 10, 0, 0, DateTimeKind.Utc),
            Status = TaskState.Completed,
            CompletedAt = new DateTime(2026, 12, 21, 10, 0, 0, DateTimeKind.Utc)
        };
        var unrelated = new TaskAssignment(otherTask.Id, otherMember.Id, new DateOnly(2026, 12, 25));
        _assignmentRepository.Assignments.AddRange([assignment, unrelated]);
        return (task, member, assignment, unrelated);
    }
}
