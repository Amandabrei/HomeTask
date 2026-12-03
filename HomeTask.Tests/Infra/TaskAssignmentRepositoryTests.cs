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
        var task = new TaskList("Lavar louça", null, DateTime.UtcNow.AddDays(1));
        var member = new FamilyMember("Ana", "ana@example.com");
        await taskRepository.AddAsync(task);
        await memberRepository.AddAsync(member);
        var assignment = new TaskAssignment(task.Id, member.Id);

        await repository.AddAsync(assignment);

        Assert.Equal(assignment.Id, (await repository.GetByIdAsync(assignment.Id))?.Id);
        Assert.Contains((await repository.GetAllAsync()), saved => saved.Id == assignment.Id);
        Assert.Contains((await repository.GetByTaskIdAsync(task.Id)), saved => saved.Id == assignment.Id);
        Assert.Contains((await repository.GetByFamilyMemberIdAsync(member.Id)), saved => saved.Id == assignment.Id);

        var replacementTask = new TaskList("Arrumar sala", null, DateTime.UtcNow.AddDays(2));
        var replacementMember = new FamilyMember("Bia", "bia@example.com");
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
    public async Task AddAsync_MissingRelatedEntityViolatesForeignKey()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new TaskAssignmentRepository(database.Context);

        await Assert.ThrowsAsync<DbUpdateException>(() => repository.AddAsync(new TaskAssignment(Guid.NewGuid(), Guid.NewGuid())));
    }
}
