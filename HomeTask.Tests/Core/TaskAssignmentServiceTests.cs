using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Core.Services;
using HomeTask.Tests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace HomeTask.Tests.Core;

public class TaskAssignmentServiceTests
{
    private readonly InMemoryTaskAssignmentRepository _assignmentRepository = new();
    private readonly InMemoryTaskRepository _taskRepository = new();
    private readonly InMemoryFamilyMemberRepository _memberRepository = new();

    private TaskAssignmentService CreateService() => new(
        _assignmentRepository,
        _taskRepository,
        _memberRepository,
        NullLogger<TaskAssignmentService>.Instance);

    [Fact]
    public async Task AddAsync_ExistingTaskAndMember_PersistsAssignment()
    {
        var task = new TaskList("Vacuum", null, DateTime.UtcNow.AddDays(1));
        var member = new FamilyMember("Ana", "ana@example.com");
        var assignment = new TaskAssignment(task.Id, member.Id);
        _taskRepository.Tasks.Add(task);
        _memberRepository.Members.Add(member);

        await CreateService().AddAsync(assignment);

        Assert.Contains(assignment, _assignmentRepository.Assignments);
    }

    [Fact]
    public async Task AddAsync_EmptyTaskId_ThrowsArgumentException()
    {
        var assignment = new TaskAssignment(Guid.Empty, Guid.NewGuid());

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().AddAsync(assignment));
        Assert.Empty(_assignmentRepository.Assignments);
    }

    [Fact]
    public async Task AddAsync_MissingTask_ThrowsKeyNotFoundException()
    {
        var assignment = new TaskAssignment(Guid.NewGuid(), Guid.NewGuid());

        await Assert.ThrowsAsync<KeyNotFoundException>(() => CreateService().AddAsync(assignment));
        Assert.Empty(_assignmentRepository.Assignments);
    }

    [Fact]
    public async Task AddAsync_MissingFamilyMember_ThrowsKeyNotFoundException()
    {
        var task = new TaskList("Vacuum", null, DateTime.UtcNow.AddDays(1));
        _taskRepository.Tasks.Add(task);
        var assignment = new TaskAssignment(task.Id, Guid.NewGuid());

        await Assert.ThrowsAsync<KeyNotFoundException>(() => CreateService().AddAsync(assignment));
        Assert.Empty(_assignmentRepository.Assignments);
    }

    [Fact]
    public async Task GetByTaskIdAsync_MissingTask_ThrowsKeyNotFoundException()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(() => CreateService().GetByTaskIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetByFamilyMemberIdAsync_MissingMember_ThrowsKeyNotFoundException()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(() => CreateService().GetByFamilyMemberIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task DeleteAsync_MissingAssignment_ThrowsKeyNotFoundException()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(() => CreateService().DeleteAsync(Guid.NewGuid()));
    }
}
