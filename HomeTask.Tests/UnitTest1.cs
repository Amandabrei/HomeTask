using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Core.Enums;

namespace HomeTask.Tests;

public class EntityTests
{
    [Fact]
    public void FamilyMemberConstructor_InitializesIdentityAndActiveState()
    {
        var before = DateTime.UtcNow;

        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");

        var after = DateTime.UtcNow;
        Assert.NotEqual(Guid.Empty, member.Id);
        Assert.Equal("Ana", member.Name);
        Assert.Equal("ana@example.com", member.Email);
        Assert.Equal("5511999990001", member.Whatsapp);
        Assert.InRange(member.CreatedAt, before, after);
        Assert.True(member.IsActive);
    }

    [Fact]
    public void TaskListConstructor_InitializesReusableActivity()
    {
        var before = DateTime.UtcNow;

        var task = new TaskList("Lavar louça", "Após o jantar");

        var after = DateTime.UtcNow;
        Assert.NotEqual(Guid.Empty, task.Id);
        Assert.Equal("Lavar louça", task.NameTask);
        Assert.Equal("Após o jantar", task.Description);
        Assert.InRange(task.CreatedAt, before, after);
        Assert.True(task.IsActive);
    }

    [Fact]
    public void TaskAssignmentConstructor_InitializesPendingAssignmentWithDueDate()
    {
        var taskId = Guid.NewGuid();
        var memberId = Guid.NewGuid();
        var dueDate = DateOnly.FromDateTime(DateTime.Today).AddDays(1);
        var before = DateTime.UtcNow;

        var assignment = new TaskAssignment(taskId, memberId, dueDate);

        var after = DateTime.UtcNow;
        Assert.NotEqual(Guid.Empty, assignment.Id);
        Assert.Equal(taskId, assignment.TaskListId);
        Assert.Equal(memberId, assignment.FamilyMemberId);
        Assert.InRange(assignment.AssignedAt, before, after);
        Assert.Equal(dueDate, assignment.DueDate);
        Assert.Equal(TaskState.Pending, assignment.Status);
        Assert.Null(assignment.CompletedAt);
    }
}
