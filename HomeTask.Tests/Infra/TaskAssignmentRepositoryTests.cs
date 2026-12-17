using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Infra.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HomeTask.Tests.Infra;

public class TaskAssignmentRepositoryTests
{
    [Fact]
    public async Task Repository_PersistsQueriesUpdatesAndDeletesAssignments()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var taskRepository = new TaskRepository(database.Context);
        var memberRepository = new FamilyMemberRepository(database.Context);
        var repository = new TaskAssignmentRepository(database.Context);
        var task = new TaskList("Lavar louça", null, DateOnly.FromDateTime(DateTime.Today).AddDays(1));
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        await taskRepository.AddAsync(task);
        await memberRepository.AddAsync(member);
        var assignment = new TaskAssignment(task.Id, member.Id);

        await repository.AddAsync(assignment);

        Assert.Equal(assignment.Id, (await repository.GetByIdAsync(assignment.Id))?.Id);
        Assert.Contains((await repository.GetAllAsync()), saved => saved.Id == assignment.Id);
        Assert.Contains((await repository.GetByTaskIdAsync(task.Id)), saved => saved.Id == assignment.Id);
        Assert.Contains((await repository.GetByFamilyMemberIdAsync(member.Id)), saved => saved.Id == assignment.Id);

        var replacementTask = new TaskList("Arrumar sala", null, DateOnly.FromDateTime(DateTime.Today).AddDays(2));
        var replacementMember = new FamilyMember("Bia", "bia@example.com", "5511999990002");
        await taskRepository.AddAsync(replacementTask);
        await memberRepository.AddAsync(replacementMember);
        assignment.TaskListId = replacementTask.Id;
        assignment.FamilyMemberId = replacementMember.Id;
        assignment.CompletedAt = DateTime.UtcNow;
        await repository.UpdateAsync(assignment);

        var updated = await repository.GetByIdAsync(assignment.Id);
        Assert.NotNull(updated);
        Assert.Equal(replacementTask.Id, updated.TaskListId);
        Assert.Equal(replacementMember.Id, updated.FamilyMemberId);
        Assert.Equal(assignment.CompletedAt, updated.CompletedAt);

        await repository.DeleteAsync(assignment.Id);

        Assert.Null(await repository.GetByIdAsync(assignment.Id));
    }

    [Fact]
    public async Task GetPagedAsync_FiltersByRelatedNamesAndSortsBeforePagination()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var taskRepository = new TaskRepository(database.Context);
        var memberRepository = new FamilyMemberRepository(database.Context);
        var repository = new TaskAssignmentRepository(database.Context);
        var laundryTask = new TaskList("Laundry", "Wash clothes", DateOnly.FromDateTime(DateTime.Today).AddDays(1));
        var kitchenTask = new TaskList("Kitchen", "Clean kitchen", DateOnly.FromDateTime(DateTime.Today).AddDays(2));
        var ana = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var bia = new FamilyMember("Bia", "bia@example.com", "5511999990002");
        await taskRepository.AddAsync(laundryTask);
        await taskRepository.AddAsync(kitchenTask);
        await memberRepository.AddAsync(ana);
        await memberRepository.AddAsync(bia);

        var laundryAssignment = new TaskAssignment(laundryTask.Id, bia.Id)
        {
            AssignedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        };
        var anaAssignment = new TaskAssignment(kitchenTask.Id, ana.Id)
        {
            AssignedAt = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc),
            CompletedAt = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc)
        };
        var unrelatedAssignment = new TaskAssignment(kitchenTask.Id, bia.Id)
        {
            AssignedAt = new DateTime(2025, 12, 31, 0, 0, 0, DateTimeKind.Utc)
        };
        await repository.AddAsync(laundryAssignment);
        await repository.AddAsync(anaAssignment);
        await repository.AddAsync(unrelatedAssignment);

        var taskNameMatch = await repository.GetPagedAsync(1, 10, "TaskName", "asc", "laund");
        var memberNameMatch = await repository.GetPagedAsync(1, 10, "TaskName", "asc", "ANA");
        var paged = await repository.GetPagedAsync(1, 1, "AssignedAt", "desc", null);

        var taskMatch = Assert.Single(taskNameMatch.Data);
        Assert.Equal(laundryAssignment.Id, taskMatch.Id);
        Assert.Equal("Laundry", taskMatch.TaskName);
        Assert.Equal("Bia", taskMatch.FamilyMemberName);
        Assert.Equal(laundryTask.DueDate, taskMatch.TaskDueDate);
        Assert.Equal(1, taskNameMatch.TotalRecords);

        var memberMatch = Assert.Single(memberNameMatch.Data);
        Assert.Equal(anaAssignment.Id, memberMatch.Id);
        Assert.Equal(kitchenTask.DueDate, memberMatch.TaskDueDate);
        Assert.Equal(1, memberNameMatch.TotalRecords);

        Assert.Equal(3, paged.TotalRecords);
        Assert.Equal(anaAssignment.Id, Assert.Single(paged.Data).Id);
    }

    [Fact]
    public async Task AddAsync_MissingRelatedEntityViolatesForeignKey()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new TaskAssignmentRepository(database.Context);

        await Assert.ThrowsAsync<DbUpdateException>(() => repository.AddAsync(new TaskAssignment(Guid.NewGuid(), Guid.NewGuid())));
    }
}
