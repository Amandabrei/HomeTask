using HomeTask.Core.Domain.Entities;
using HomeTask.Core.Services;
using HomeTask.HomeTask.Core.Enums;
using HomeTask.Tests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace HomeTask.Tests.Core;

public class TaskAssignmentServiceTests
{
    private readonly InMemoryTaskRepository _taskRepository = new();
    private readonly InMemoryFamilyMemberRepository _memberRepository = new();
    private readonly InMemoryTaskAssignmentRepository _assignmentRepository;

    public TaskAssignmentServiceTests()
    {
        _assignmentRepository = new(_taskRepository, _memberRepository);
    }

    private TaskAssignmentService CreateService() => new(
        _assignmentRepository,
        _taskRepository,
        _memberRepository,
        NullLogger<TaskAssignmentService>.Instance);

    [Fact]
    public async Task GetPagedAsync_FiltersByRelatedNamesAndAppliesOrderingAndPagination()
    {
        var laundryTask = new TaskList("Laundry", "Wash clothes");
        var kitchenTask = new TaskList("Kitchen", "Clean kitchen");
        var ana = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var bia = new FamilyMember("Bia", "bia@example.com", "5511999990002");
        _taskRepository.Tasks.AddRange([laundryTask, kitchenTask]);
        _memberRepository.Members.AddRange([ana, bia]);

        var taskNameMatch = new TaskAssignment(laundryTask.Id, bia.Id, DateOnly.FromDateTime(DateTime.Today).AddDays(1))
        {
            AssignedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        };
        var memberNameMatch = new TaskAssignment(kitchenTask.Id, ana.Id, DateOnly.FromDateTime(DateTime.Today).AddDays(2))
        {
            AssignedAt = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc),
            Status = TaskState.Completed,
            CompletedAt = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc)
        };
        var unrelated = new TaskAssignment(kitchenTask.Id, bia.Id, DateOnly.FromDateTime(DateTime.Today).AddDays(3))
        {
            AssignedAt = new DateTime(2025, 12, 31, 0, 0, 0, DateTimeKind.Utc)
        };
        _assignmentRepository.Assignments.AddRange([taskNameMatch, memberNameMatch, unrelated]);

        var byTaskName = await CreateService().GetPagedAsync(1, 10, "laund", "TaskName", "asc");
        var byMemberName = await CreateService().GetPagedAsync(1, 10, "ANA", "TaskName", "asc");
        var paged = await CreateService().GetPagedAsync(1, 1, null, "AssignedAt", "desc");

        var taskMatch = Assert.Single(byTaskName.Data);
        Assert.Equal(taskNameMatch.Id, taskMatch.Id);
        Assert.Equal("Laundry", taskMatch.TaskName);
        Assert.Equal("Bia", taskMatch.FamilyMemberName);
        Assert.Equal(taskNameMatch.DueDate, taskMatch.DueDate);
        Assert.Equal(TaskState.Pending, taskMatch.Status);
        Assert.Equal(1, byTaskName.TotalRecords);

        var memberMatch = Assert.Single(byMemberName.Data);
        Assert.Equal(memberNameMatch.Id, memberMatch.Id);
        Assert.Equal(memberNameMatch.DueDate, memberMatch.DueDate);
        Assert.Equal(TaskState.Completed, memberMatch.Status);
        Assert.Equal(1, byMemberName.TotalRecords);

        Assert.Equal(3, paged.TotalRecords);
        Assert.Equal(3, paged.TotalPages);
        Assert.Equal(memberNameMatch.Id, Assert.Single(paged.Data).Id);
    }

    [Fact]
    public async Task GetPagedAsync_DefaultSortUsesAssignedAtAscending()
    {
        var task = new TaskList("Task", null);
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        _taskRepository.Tasks.Add(task);
        _memberRepository.Members.Add(member);
        var earlier = new TaskAssignment(task.Id, member.Id, DateOnly.FromDateTime(DateTime.Today).AddDays(1))
        {
            AssignedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        };
        var later = new TaskAssignment(task.Id, member.Id, DateOnly.FromDateTime(DateTime.Today).AddDays(2))
        {
            AssignedAt = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc)
        };
        _assignmentRepository.Assignments.AddRange([later, earlier]);

        var result = await CreateService().GetPagedAsync(1, 10, null, null, null);

        Assert.Equal(earlier.Id, result.Data.First().Id);
        Assert.Equal(2, result.TotalRecords);
    }

    [Fact]
    public async Task GetAllForExportAsync_DefaultSortUsesAssignedAtAscending()
    {
        var task = new TaskList("Task", null);
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        _taskRepository.Tasks.Add(task);
        _memberRepository.Members.Add(member);
        var earlier = new TaskAssignment(task.Id, member.Id, DateOnly.FromDateTime(DateTime.Today).AddDays(1))
        {
            AssignedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        };
        var later = new TaskAssignment(task.Id, member.Id, DateOnly.FromDateTime(DateTime.Today).AddDays(2))
        {
            AssignedAt = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc)
        };
        _assignmentRepository.Assignments.AddRange([later, earlier]);

        var result = await CreateService().GetAllForExportAsync(null, null, null);

        Assert.Equal([earlier.Id, later.Id], result.Select(item => item.Id));
    }

    [Fact]
    public async Task GetAllForExportAsync_FiltersByRelatedNamesSortsAndReturnsAllMatches()
    {
        var laundryTask = new TaskList("Laundry", "Wash clothes");
        var kitchenTask = new TaskList("Kitchen", "Clean kitchen");
        var ana = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var bia = new FamilyMember("Bia", "bia@example.com", "5511999990002");
        _taskRepository.Tasks.AddRange([laundryTask, kitchenTask]);
        _memberRepository.Members.AddRange([ana, bia]);

        var taskNameMatch = new TaskAssignment(laundryTask.Id, bia.Id, DateOnly.FromDateTime(DateTime.Today).AddDays(1))
        {
            AssignedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        };
        var memberNameMatch = new TaskAssignment(kitchenTask.Id, ana.Id, DateOnly.FromDateTime(DateTime.Today).AddDays(2))
        {
            AssignedAt = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc),
            Status = TaskState.Completed,
            CompletedAt = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc)
        };
        var unrelated = new TaskAssignment(kitchenTask.Id, bia.Id, DateOnly.FromDateTime(DateTime.Today).AddDays(3))
        {
            AssignedAt = new DateTime(2025, 12, 31, 0, 0, 0, DateTimeKind.Utc)
        };
        _assignmentRepository.Assignments.AddRange([taskNameMatch, memberNameMatch, unrelated]);

        var byTaskName = await CreateService().GetAllForExportAsync("laund", "TaskName", "asc");
        var byMemberName = await CreateService().GetAllForExportAsync("ANA", "TaskName", "asc");
        var all = await CreateService().GetAllForExportAsync(null, "AssignedAt", "desc");

        var taskNameExport = Assert.Single(byTaskName);
        Assert.Equal(taskNameMatch.Id, taskNameExport.Id);
        Assert.Equal(taskNameMatch.DueDate, taskNameExport.DueDate);
        Assert.Equal(TaskState.Pending, taskNameExport.Status);
        var memberNameExport = Assert.Single(byMemberName);
        Assert.Equal(memberNameMatch.Id, memberNameExport.Id);
        Assert.Equal(memberNameMatch.DueDate, memberNameExport.DueDate);
        Assert.Equal(TaskState.Completed, memberNameExport.Status);
        Assert.Equal(
            [memberNameMatch.Id, taskNameMatch.Id, unrelated.Id],
            all.Select(item => item.Id));
    }

    [Fact]
    public async Task AddAsync_ExistingTaskAndMember_PersistsPendingAssignmentWithOwnDueDate()
    {
        var task = new TaskList("Vacuum", null);
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var dueDate = DateOnly.FromDateTime(DateTime.Today).AddDays(1);
        var assignment = new TaskAssignment(task.Id, member.Id, dueDate)
        {
            Status = TaskState.Completed,
            CompletedAt = DateTime.UtcNow.AddDays(-1)
        };
        _taskRepository.Tasks.Add(task);
        _memberRepository.Members.Add(member);
        var startedAt = DateTime.UtcNow;

        await CreateService().AddAsync(assignment);

        var finishedAt = DateTime.UtcNow;
        Assert.Same(assignment, Assert.Single(_assignmentRepository.Assignments));
        Assert.Equal(dueDate, assignment.DueDate);
        Assert.Equal(TaskState.Pending, assignment.Status);
        Assert.Null(assignment.CompletedAt);
        Assert.Equal(DateTimeKind.Utc, assignment.AssignedAt.Kind);
        Assert.InRange(assignment.AssignedAt, startedAt, finishedAt);
    }

    [Fact]
    public async Task AddAsync_AllowsRepeatedAssignmentToSameMemberWithIndependentDueDates()
    {
        var task = new TaskList("Vacuum", null);
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var firstDueDate = DateOnly.FromDateTime(DateTime.Today).AddDays(1);
        _taskRepository.Tasks.Add(task);
        _memberRepository.Members.Add(member);

        var first = await CreateService().AddAsync(new TaskAssignment(task.Id, member.Id, firstDueDate));
        var second = await CreateService().AddAsync(new TaskAssignment(task.Id, member.Id, firstDueDate.AddDays(1)));

        Assert.Equal(2, _assignmentRepository.Assignments.Count);
        Assert.NotEqual(first.Id, second.Id);
        Assert.Equal(task.Id, second.TaskListId);
        Assert.Equal(member.Id, second.FamilyMemberId);
        Assert.Equal(firstDueDate, first.DueDate);
        Assert.Equal(firstDueDate.AddDays(1), second.DueDate);
        Assert.All(_assignmentRepository.Assignments, assignment => Assert.Equal(TaskState.Pending, assignment.Status));
    }

    [Fact]
    public async Task AddAsync_InactiveTaskThrowsInvalidOperationException()
    {
        var task = new TaskList("Vacuum", null) { IsActive = false };
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        _taskRepository.Tasks.Add(task);
        _memberRepository.Members.Add(member);

        await Assert.ThrowsAsync<InvalidOperationException>(() => CreateService().AddAsync(
            new TaskAssignment(task.Id, member.Id, DateOnly.FromDateTime(DateTime.Today).AddDays(1))));

        Assert.Empty(_assignmentRepository.Assignments);
    }

    [Fact]
    public async Task AddAsync_MissingDueDateThrowsArgumentException()
    {
        var task = new TaskList("Vacuum", null);
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        _taskRepository.Tasks.Add(task);
        _memberRepository.Members.Add(member);

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().AddAsync(
            new TaskAssignment(task.Id, member.Id, DateOnly.MinValue)));

        Assert.Empty(_assignmentRepository.Assignments);
    }

    [Fact]
    public async Task AddAsync_EmptyTaskId_ThrowsArgumentException()
    {
        var assignment = new TaskAssignment(Guid.Empty, Guid.NewGuid(), DateOnly.FromDateTime(DateTime.Today).AddDays(1));

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().AddAsync(assignment));
        Assert.Empty(_assignmentRepository.Assignments);
    }

    [Fact]
    public async Task AddAsync_MissingTask_ThrowsKeyNotFoundException()
    {
        var assignment = new TaskAssignment(Guid.NewGuid(), Guid.NewGuid(), DateOnly.FromDateTime(DateTime.Today).AddDays(1));

        await Assert.ThrowsAsync<KeyNotFoundException>(() => CreateService().AddAsync(assignment));
        Assert.Empty(_assignmentRepository.Assignments);
    }

    [Fact]
    public async Task AddAsync_MissingFamilyMember_ThrowsKeyNotFoundException()
    {
        var task = new TaskList("Vacuum", null);
        _taskRepository.Tasks.Add(task);
        var assignment = new TaskAssignment(task.Id, Guid.NewGuid(), DateOnly.FromDateTime(DateTime.Today).AddDays(1));

        await Assert.ThrowsAsync<KeyNotFoundException>(() => CreateService().AddAsync(assignment));
        Assert.Empty(_assignmentRepository.Assignments);
    }

    [Fact]
    public async Task GetByTaskIdAsync_UnknownTaskReturnsEmptyAssignments()
    {
        Assert.Empty(await CreateService().GetByTaskIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetByTaskIdAsync_EmptyIdThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().GetByTaskIdAsync(Guid.Empty));
    }

    [Fact]
    public async Task GetByFamilyMemberIdAsync_UnknownMemberReturnsEmptyAssignments()
    {
        Assert.Empty(await CreateService().GetByFamilyMemberIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetByFamilyMemberIdAsync_EmptyIdThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().GetByFamilyMemberIdAsync(Guid.Empty));
    }

    [Fact]
    public async Task DeleteAsync_EmptyIdThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().DeleteAsync(Guid.Empty));
    }

    [Fact]
    public async Task DeleteAsync_MissingAssignmentReturnsFalse()
    {
        Assert.False(await CreateService().DeleteAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllAssignments()
    {
        var dueDate = DateOnly.FromDateTime(DateTime.Today).AddDays(1);
        var first = new TaskAssignment(Guid.NewGuid(), Guid.NewGuid(), dueDate);
        var second = new TaskAssignment(Guid.NewGuid(), Guid.NewGuid(), dueDate.AddDays(1));
        _assignmentRepository.Assignments.AddRange([first, second]);

        var result = await CreateService().GetAllAsync();

        Assert.Equal([first, second], result);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsMatchingAssignment()
    {
        var expected = new TaskAssignment(Guid.NewGuid(), Guid.NewGuid(), DateOnly.FromDateTime(DateTime.Today).AddDays(1));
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
        var task = new TaskList("Vacuum", null);
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var dueDate = DateOnly.FromDateTime(DateTime.Today).AddDays(1);
        var matching = new TaskAssignment(task.Id, member.Id, dueDate);
        var otherTaskAssignment = new TaskAssignment(Guid.NewGuid(), member.Id, dueDate.AddDays(1));
        _taskRepository.Tasks.Add(task);
        _assignmentRepository.Assignments.AddRange([matching, otherTaskAssignment]);

        var result = await CreateService().GetByTaskIdAsync(task.Id);

        Assert.Equal([matching], result);
    }

    [Fact]
    public async Task GetByFamilyMemberIdAsync_ExistingMember_ReturnsOnlyTheirAssignments()
    {
        var taskId = Guid.NewGuid();
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var dueDate = DateOnly.FromDateTime(DateTime.Today).AddDays(1);
        var matching = new TaskAssignment(taskId, member.Id, dueDate);
        var otherMemberAssignment = new TaskAssignment(taskId, Guid.NewGuid(), dueDate.AddDays(1));
        _memberRepository.Members.Add(member);
        _assignmentRepository.Assignments.AddRange([matching, otherMemberAssignment]);

        var result = await CreateService().GetByFamilyMemberIdAsync(member.Id);

        Assert.Equal([matching], result);
    }

    [Fact]
    public async Task AddAsync_EmptyFamilyMemberId_ThrowsArgumentException()
    {
        var assignment = new TaskAssignment(Guid.NewGuid(), Guid.Empty, DateOnly.FromDateTime(DateTime.Today).AddDays(1));

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().AddAsync(assignment));

        Assert.Empty(_assignmentRepository.Assignments);
    }

    [Fact]
    public async Task UpdateAsync_ValidReferences_PersistsUpdatedAssignment()
    {
        var task = new TaskList("Vacuum", null);
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var originalAssignedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var existing = new TaskAssignment(Guid.NewGuid(), Guid.NewGuid(), DateOnly.FromDateTime(DateTime.Today))
        {
            AssignedAt = originalAssignedAt
        };
        var updated = new TaskAssignment(task.Id, member.Id, DateOnly.FromDateTime(DateTime.Today).AddDays(2))
        {
            Id = existing.Id,
            Status = TaskState.Completed,
            CompletedAt = DateTime.MinValue
        };
        _taskRepository.Tasks.Add(task);
        _memberRepository.Members.Add(member);
        _assignmentRepository.Assignments.Add(existing);
        var updateStartedAt = DateTime.UtcNow;

        await CreateService().UpdateAsync(updated);

        var updateFinishedAt = DateTime.UtcNow;
        Assert.Same(updated, Assert.Single(_assignmentRepository.Assignments));
        Assert.Equal(task.Id, updated.TaskListId);
        Assert.Equal(member.Id, updated.FamilyMemberId);
        Assert.Equal(DateOnly.FromDateTime(DateTime.Today).AddDays(2), updated.DueDate);
        Assert.Equal(originalAssignedAt, updated.AssignedAt);
        Assert.Equal(TaskState.Completed, updated.Status);
        Assert.NotNull(updated.CompletedAt);
        Assert.Equal(DateTimeKind.Utc, updated.CompletedAt!.Value.Kind);
        Assert.InRange(updated.CompletedAt.Value, updateStartedAt, updateFinishedAt);
    }

    [Fact]
    public async Task UpdateAsync_CompatibilityOverloadCompletesAndReopensAssignment()
    {
        var task = new TaskList("Vacuum", null);
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var assignment = new TaskAssignment(task.Id, member.Id, DateOnly.FromDateTime(DateTime.Today).AddDays(1));
        _taskRepository.Tasks.Add(task);
        _memberRepository.Members.Add(member);
        _assignmentRepository.Assignments.Add(assignment);
        var startedAt = DateTime.UtcNow;

        Assert.True(await CreateService().UpdateAsync(assignment.Id, task.Id, member.Id, markCompleted: true));

        var finishedAt = DateTime.UtcNow;
        Assert.Equal(TaskState.Completed, assignment.Status);
        Assert.NotNull(assignment.CompletedAt);
        Assert.Equal(DateTimeKind.Utc, assignment.CompletedAt!.Value.Kind);
        Assert.InRange(assignment.CompletedAt.Value, startedAt, finishedAt);

        Assert.True(await CreateService().UpdateAsync(assignment.Id, task.Id, member.Id, markCompleted: false));

        Assert.Equal(TaskState.Pending, assignment.Status);
        Assert.Null(assignment.CompletedAt);
    }

    [Fact]
    public async Task UpdateAsync_CompatibilityOverloadReturnsFalseForMissingAssignment()
    {
        var task = new TaskList("Vacuum", null);
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        _taskRepository.Tasks.Add(task);
        _memberRepository.Members.Add(member);

        Assert.False(await CreateService().UpdateAsync(Guid.NewGuid(), task.Id, member.Id, markCompleted: true));
    }

    [Fact]
    public async Task UpdateAsync_CompatibilityOverloadRejectsEmptyId()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().UpdateAsync(
            Guid.Empty,
            Guid.NewGuid(),
            Guid.NewGuid(),
            markCompleted: true));
    }

    [Fact]
    public async Task UpdateAsync_ReopeningAssignmentClearsCompletedAt()
    {
        var task = new TaskList("Vacuum", null);
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var assignedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var dueDate = DateOnly.FromDateTime(DateTime.Today).AddDays(1);
        var existing = new TaskAssignment(task.Id, member.Id, dueDate)
        {
            AssignedAt = assignedAt,
            Status = TaskState.Completed,
            CompletedAt = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc)
        };
        var reopened = new TaskAssignment(task.Id, member.Id, dueDate.AddDays(1))
        {
            Id = existing.Id,
            Status = TaskState.Pending,
            CompletedAt = DateTime.UtcNow
        };
        _taskRepository.Tasks.Add(task);
        _memberRepository.Members.Add(member);
        _assignmentRepository.Assignments.Add(existing);

        await CreateService().UpdateAsync(reopened);

        Assert.Equal(TaskState.Pending, reopened.Status);
        Assert.Null(reopened.CompletedAt);
        Assert.Equal(assignedAt, reopened.AssignedAt);
        Assert.Equal(dueDate.AddDays(1), reopened.DueDate);
    }

    [Fact]
    public async Task UpdateAsync_InactiveTaskCannotReceiveMovedAssignment()
    {
        var activeTask = new TaskList("Current task", null);
        var inactiveTask = new TaskList("Inactive task", null) { IsActive = false };
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var existing = new TaskAssignment(activeTask.Id, member.Id, DateOnly.FromDateTime(DateTime.Today).AddDays(1));
        var moved = new TaskAssignment(inactiveTask.Id, member.Id, DateOnly.FromDateTime(DateTime.Today).AddDays(2))
        {
            Id = existing.Id
        };
        _taskRepository.Tasks.AddRange([activeTask, inactiveTask]);
        _memberRepository.Members.Add(member);
        _assignmentRepository.Assignments.Add(existing);

        await Assert.ThrowsAsync<InvalidOperationException>(() => CreateService().UpdateAsync(moved));

        Assert.Same(existing, Assert.Single(_assignmentRepository.Assignments));
        Assert.Equal(activeTask.Id, existing.TaskListId);
    }

    [Fact]
    public async Task UpdateAsync_InvalidStatusThrowsArgumentException()
    {
        var task = new TaskList("Task", null);
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var existing = new TaskAssignment(task.Id, member.Id, DateOnly.FromDateTime(DateTime.Today).AddDays(1));
        var invalid = new TaskAssignment(task.Id, member.Id, existing.DueDate)
        {
            Id = existing.Id,
            Status = (TaskState)42
        };
        _taskRepository.Tasks.Add(task);
        _memberRepository.Members.Add(member);
        _assignmentRepository.Assignments.Add(existing);

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().UpdateAsync(invalid));

        Assert.Same(existing, Assert.Single(_assignmentRepository.Assignments));
    }

    [Fact]
    public async Task UpdateAsync_MissingAssignmentThrowsKeyNotFoundException()
    {
        var task = new TaskList("Task", null);
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        _taskRepository.Tasks.Add(task);
        _memberRepository.Members.Add(member);
        var assignment = new TaskAssignment(task.Id, member.Id, DateOnly.FromDateTime(DateTime.Today).AddDays(1));

        await Assert.ThrowsAsync<KeyNotFoundException>(() => CreateService().UpdateAsync(assignment));

        Assert.Empty(_assignmentRepository.Assignments);
    }

    [Fact]
    public async Task UpdateAsync_EmptyTaskId_ThrowsArgumentException()
    {
        var assignment = new TaskAssignment(Guid.Empty, Guid.NewGuid(), DateOnly.FromDateTime(DateTime.Today).AddDays(1));

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().UpdateAsync(assignment));

        Assert.Empty(_assignmentRepository.Assignments);
    }

    [Fact]
    public async Task UpdateAsync_EmptyFamilyMemberId_ThrowsArgumentException()
    {
        var assignment = new TaskAssignment(Guid.NewGuid(), Guid.Empty, DateOnly.FromDateTime(DateTime.Today).AddDays(1));

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().UpdateAsync(assignment));

        Assert.Empty(_assignmentRepository.Assignments);
    }

    [Fact]
    public async Task UpdateAsync_MissingTask_ThrowsKeyNotFoundException()
    {
        var dueDate = DateOnly.FromDateTime(DateTime.Today).AddDays(1);
        var existing = new TaskAssignment(Guid.NewGuid(), Guid.NewGuid(), dueDate);
        var assignment = new TaskAssignment(Guid.NewGuid(), existing.FamilyMemberId, dueDate) { Id = existing.Id };
        _assignmentRepository.Assignments.Add(existing);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => CreateService().UpdateAsync(assignment));

        Assert.Same(existing, Assert.Single(_assignmentRepository.Assignments));
    }

    [Fact]
    public async Task UpdateAsync_MissingFamilyMember_ThrowsKeyNotFoundException()
    {
        var task = new TaskList("Vacuum", null);
        _taskRepository.Tasks.Add(task);
        var dueDate = DateOnly.FromDateTime(DateTime.Today).AddDays(1);
        var existing = new TaskAssignment(task.Id, Guid.NewGuid(), dueDate);
        var assignment = new TaskAssignment(task.Id, Guid.NewGuid(), dueDate) { Id = existing.Id };
        _assignmentRepository.Assignments.Add(existing);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => CreateService().UpdateAsync(assignment));

        Assert.Same(existing, Assert.Single(_assignmentRepository.Assignments));
    }

    [Fact]
    public async Task DeleteAsync_ExistingAssignment_RemovesOnlyThatAssignment()
    {
        var dueDate = DateOnly.FromDateTime(DateTime.Today).AddDays(1);
        var toDelete = new TaskAssignment(Guid.NewGuid(), Guid.NewGuid(), dueDate);
        var remaining = new TaskAssignment(Guid.NewGuid(), Guid.NewGuid(), dueDate.AddDays(1));
        _assignmentRepository.Assignments.AddRange([toDelete, remaining]);

        await CreateService().DeleteAsync(toDelete.Id);

        Assert.Equal([remaining], _assignmentRepository.Assignments);
    }
}
