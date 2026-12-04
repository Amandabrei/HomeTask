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

    [Fact]
    public async Task GetAllAsync_ReturnsAllAssignments()
    {
        var first = new TaskAssignment(Guid.NewGuid(), Guid.NewGuid());
        var second = new TaskAssignment(Guid.NewGuid(), Guid.NewGuid());
        _assignmentRepository.Assignments.AddRange([first, second]);

        var result = await CreateService().GetAllAsync();

        Assert.Equal([first, second], result);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsMatchingAssignment()
    {
        var expected = new TaskAssignment(Guid.NewGuid(), Guid.NewGuid());
        _assignmentRepository.Assignments.Add(expected);

        var result = await CreateService().GetByIdAsync(expected.Id);

        Assert.Same(expected, result);
    }

    [Fact]
    public async Task GetByIdAsync_MissingAssignment_ReturnsNull()
    {
        var result = await CreateService().GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByTaskIdAsync_ExistingTask_ReturnsOnlyItsAssignments()
    {
        var task = new TaskList("Vacuum", null, DateTime.UtcNow.AddDays(1));
        var member = new FamilyMember("Ana", "ana@example.com");
        var matching = new TaskAssignment(task.Id, member.Id);
        var otherTaskAssignment = new TaskAssignment(Guid.NewGuid(), member.Id);
        _taskRepository.Tasks.Add(task);
        _assignmentRepository.Assignments.AddRange([matching, otherTaskAssignment]);

        var result = await CreateService().GetByTaskIdAsync(task.Id);

        Assert.Equal([matching], result);
    }

    [Fact]
    public async Task GetByFamilyMemberIdAsync_ExistingMember_ReturnsOnlyTheirAssignments()
    {
        var taskId = Guid.NewGuid();
        var member = new FamilyMember("Ana", "ana@example.com");
        var matching = new TaskAssignment(taskId, member.Id);
        var otherMemberAssignment = new TaskAssignment(taskId, Guid.NewGuid());
        _memberRepository.Members.Add(member);
        _assignmentRepository.Assignments.AddRange([matching, otherMemberAssignment]);

        var result = await CreateService().GetByFamilyMemberIdAsync(member.Id);

        Assert.Equal([matching], result);
    }

    [Fact]
    public async Task AddAsync_EmptyFamilyMemberId_ThrowsArgumentException()
    {
        var assignment = new TaskAssignment(Guid.NewGuid(), Guid.Empty);

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().AddAsync(assignment));

        Assert.Empty(_assignmentRepository.Assignments);
    }

    [Fact]
    public async Task UpdateAsync_ValidReferences_PersistsUpdatedAssignment()
    {
        var task = new TaskList("Vacuum", null, DateTime.UtcNow.AddDays(1));
        var member = new FamilyMember("Ana", "ana@example.com");
        var existing = new TaskAssignment(Guid.NewGuid(), Guid.NewGuid());
        var updated = new TaskAssignment(task.Id, member.Id) { Id = existing.Id };
        _taskRepository.Tasks.Add(task);
        _memberRepository.Members.Add(member);
        _assignmentRepository.Assignments.Add(existing);

        await CreateService().UpdateAsync(updated);

        Assert.Same(updated, Assert.Single(_assignmentRepository.Assignments));
        Assert.Equal(task.Id, updated.TaskListId);
        Assert.Equal(member.Id, updated.FamilyMemberId);
    }

    [Fact]
    public async Task UpdateAsync_EmptyTaskId_ThrowsArgumentException()
    {
        var assignment = new TaskAssignment(Guid.Empty, Guid.NewGuid());

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().UpdateAsync(assignment));

        Assert.Empty(_assignmentRepository.Assignments);
    }

    [Fact]
    public async Task UpdateAsync_EmptyFamilyMemberId_ThrowsArgumentException()
    {
        var assignment = new TaskAssignment(Guid.NewGuid(), Guid.Empty);

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().UpdateAsync(assignment));

        Assert.Empty(_assignmentRepository.Assignments);
    }

    [Fact]
    public async Task UpdateAsync_MissingTask_ThrowsKeyNotFoundException()
    {
        var assignment = new TaskAssignment(Guid.NewGuid(), Guid.NewGuid());

        await Assert.ThrowsAsync<KeyNotFoundException>(() => CreateService().UpdateAsync(assignment));

        Assert.Empty(_assignmentRepository.Assignments);
    }

    [Fact]
    public async Task UpdateAsync_MissingFamilyMember_ThrowsKeyNotFoundException()
    {
        var task = new TaskList("Vacuum", null, DateTime.UtcNow.AddDays(1));
        _taskRepository.Tasks.Add(task);
        var assignment = new TaskAssignment(task.Id, Guid.NewGuid());

        await Assert.ThrowsAsync<KeyNotFoundException>(() => CreateService().UpdateAsync(assignment));

        Assert.Empty(_assignmentRepository.Assignments);
    }

    [Fact]
    public async Task DeleteAsync_ExistingAssignment_RemovesOnlyThatAssignment()
    {
        var toDelete = new TaskAssignment(Guid.NewGuid(), Guid.NewGuid());
        var remaining = new TaskAssignment(Guid.NewGuid(), Guid.NewGuid());
        _assignmentRepository.Assignments.AddRange([toDelete, remaining]);

        await CreateService().DeleteAsync(toDelete.Id);

        Assert.Equal([remaining], _assignmentRepository.Assignments);
    }
}
