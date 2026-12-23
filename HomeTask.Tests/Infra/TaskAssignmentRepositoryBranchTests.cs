using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Core.Enums;
using HomeTask.HomeTask.Infra.Repositories;

namespace HomeTask.Tests.Infra;

public class TaskAssignmentRepositoryBranchTests
{
    [Theory]
    [InlineData("TaskName", "asc", "Alpha")]
    [InlineData("TaskName", "desc", "Zulu")]
    [InlineData("FamilyMemberName", "asc", "Zulu")]
    [InlineData("FamilyMemberName", "desc", "Alpha")]
    [InlineData("AssignedAt", "asc", "Zulu")]
    [InlineData("AssignedAt", "desc", "Alpha")]
    [InlineData("DueDate", "asc", "Zulu")]
    [InlineData("DueDate", "desc", "Alpha")]
    [InlineData("CompletedAt", "asc", "Zulu")]
    [InlineData("CompletedAt", "desc", "Alpha")]
    public async Task GetPagedAsync_SortsEverySupportedFieldInBothDirections(
        string sortBy,
        string sortDirection,
        string expectedFirstTask)
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new TaskAssignmentRepository(database.Context);
        var records = await AddAssignmentsAsync(database.Context);

        var result = await repository.GetPagedAsync(1, 1, sortBy, sortDirection, null);

        var first = Assert.Single(result.Data);
        Assert.Equal(3, result.TotalRecords);
        Assert.Equal(records[expectedFirstTask].Task.NameTask, first.TaskName);
        Assert.Equal(records[expectedFirstTask].Assignment.DueDate, first.DueDate);
        Assert.Equal(records[expectedFirstTask].Assignment.Status, first.Status);
    }

    [Fact]
    public async Task GetPagedAsyncAndExport_SortByStatusInBothDirections()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new TaskAssignmentRepository(database.Context);
        await AddAssignmentsAsync(database.Context);

        var ascendingPage = await repository.GetPagedAsync(1, 10, "Status", "asc", null);
        var descendingPage = await repository.GetPagedAsync(1, 10, "Status", "desc", null);
        var ascendingExport = await repository.GetAllForExportAsync("Status", "asc", null);
        var descendingExport = await repository.GetAllForExportAsync("Status", "desc", null);
        var ascendingStatuses = new[] { TaskState.Pending, TaskState.Completed, TaskState.Completed };
        var descendingStatuses = ascendingStatuses.Reverse();

        Assert.Equal(ascendingStatuses, ascendingPage.Data.Select(item => item.Status));
        Assert.Equal(descendingStatuses, descendingPage.Data.Select(item => item.Status));
        Assert.Equal(ascendingStatuses, ascendingExport.Select(item => item.Status));
        Assert.Equal(descendingStatuses, descendingExport.Select(item => item.Status));
    }

    [Fact]
    public async Task GetAllForExportAsync_FiltersByRelatedNamesSortsAndReturnsAllMatches()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new TaskAssignmentRepository(database.Context);
        await AddAssignmentsAsync(database.Context);

        var byTaskName = await repository.GetAllForExportAsync("TaskName", "asc", "alp");
        var byFamilyMemberName = await repository.GetAllForExportAsync("TaskName", "asc", "zoe");
        var all = await repository.GetAllForExportAsync("AssignedAt", "desc", null);
        var whitespaceFilter = await repository.GetAllForExportAsync("TaskName", "asc", "   ");
        var noMatches = await repository.GetAllForExportAsync("TaskName", "asc", "no such task or member");

        var taskNameMatch = Assert.Single(byTaskName);
        Assert.Equal("Alpha", taskNameMatch.TaskName);
        Assert.Equal(DateOnly.FromDateTime(DateTime.Today).AddDays(3), taskNameMatch.DueDate);
        var familyMemberMatch = Assert.Single(byFamilyMemberName);
        Assert.Equal("Alpha", familyMemberMatch.TaskName);
        Assert.Equal(DateOnly.FromDateTime(DateTime.Today).AddDays(3), familyMemberMatch.DueDate);
        Assert.Equal(new[] { "Alpha", "Beta", "Zulu" }, all.Select(item => item.TaskName));
        Assert.Equal(
            new DateOnly[]
            {
                DateOnly.FromDateTime(DateTime.Today).AddDays(3),
                DateOnly.FromDateTime(DateTime.Today).AddDays(2),
                DateOnly.FromDateTime(DateTime.Today).AddDays(1)
            },
            all.Select(item => item.DueDate));
        Assert.Equal(3, whitespaceFilter.Count());
        Assert.Empty(noMatches);
    }

    [Theory]
    [InlineData("TaskName", "asc", "Alpha")]
    [InlineData("TaskName", "desc", "Zulu")]
    [InlineData("FamilyMemberName", "asc", "Zulu")]
    [InlineData("FamilyMemberName", "desc", "Alpha")]
    [InlineData("AssignedAt", "asc", "Zulu")]
    [InlineData("AssignedAt", "desc", "Alpha")]
    [InlineData("DueDate", "asc", "Zulu")]
    [InlineData("DueDate", "desc", "Alpha")]
    [InlineData("CompletedAt", "asc", "Zulu")]
    [InlineData("CompletedAt", "desc", "Alpha")]
    [InlineData("Unsupported", "desc", "Alpha")]
    public async Task GetAllForExportAsync_SortsEverySupportedFieldAndUsesFallback(
        string sortBy,
        string sortDirection,
        string expectedFirstTask)
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new TaskAssignmentRepository(database.Context);
        await AddAssignmentsAsync(database.Context);

        var result = await repository.GetAllForExportAsync(sortBy, sortDirection, null);

        Assert.Equal(3, result.Count());
        Assert.Equal(expectedFirstTask, result.First().TaskName);
    }

    [Fact]
    public async Task GetPagedAsync_WhitespaceAndUnknownSortUseNameOrderAndOutOfRangePageIsEmpty()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new TaskAssignmentRepository(database.Context);
        await AddAssignmentsAsync(database.Context);

        var fallback = await repository.GetPagedAsync(1, 10, "unknown", "desc", "   ");
        var beyondEnd = await repository.GetPagedAsync(4, 1, "TaskName", "asc", null);
        var noMatch = await repository.GetPagedAsync(1, 10, "TaskName", "asc", "no such task or member");

        Assert.Equal(new[] { "Alpha", "Beta", "Zulu" }, fallback.Data.Select(item => item.TaskName));
        Assert.Equal(3, fallback.TotalRecords);
        Assert.Equal(3, beyondEnd.TotalRecords);
        Assert.Empty(beyondEnd.Data);
        Assert.Equal(0, noMatch.TotalRecords);
        Assert.Empty(noMatch.Data);
    }

    [Fact]
    public async Task MissingAssignmentLookupsAndMutationsReturnEmptyOrLeaveDataUnchanged()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new TaskAssignmentRepository(database.Context);
        var records = await AddAssignmentsAsync(database.Context);
        var existing = records["Alpha"].Assignment;
        var missingId = Guid.NewGuid();

        Assert.Null(await repository.GetByIdAsync(missingId));
        Assert.Empty(await repository.GetByTaskIdAsync(Guid.NewGuid()));
        Assert.Empty(await repository.GetByFamilyMemberIdAsync(Guid.NewGuid()));

        await repository.UpdateAsync(new TaskAssignment(
            existing.TaskListId,
            existing.FamilyMemberId,
            existing.DueDate)
        {
            Id = missingId,
            Status = TaskState.Completed,
            CompletedAt = DateTime.UtcNow
        });
        await repository.DeleteAsync(missingId);

        var persisted = await repository.GetByIdAsync(existing.Id);
        Assert.NotNull(persisted);
        Assert.Equal(existing.TaskListId, persisted.TaskListId);
        Assert.Equal(existing.CompletedAt, persisted.CompletedAt);
        Assert.Equal(3, (await repository.GetAllAsync()).Count());
    }

    private static async Task<Dictionary<string, (TaskList Task, FamilyMember Member, TaskAssignment Assignment)>>
        AddAssignmentsAsync(global::HomeTask.HomeTask.Infra.Data.HomeTaskDbContext context)
    {
        var tasks = new[]
        {
            new TaskList("Alpha", null),
            new TaskList("Beta", null),
            new TaskList("Zulu", null)
        };
        var members = new[]
        {
            new FamilyMember("Zoe", "zoe@example.com", "5511999990001"),
            new FamilyMember("Bia", "bia@example.com", "5511999990002"),
            new FamilyMember("Ana", "ana@example.com", "5511999990003")
        };
        await context.Tasks.AddRangeAsync(tasks);
        await context.FamilyMembers.AddRangeAsync(members);
        await context.SaveChangesAsync();

        var assignments = new Dictionary<string, (TaskList, FamilyMember, TaskAssignment)>
        {
            ["Alpha"] = (tasks[0], members[0], new TaskAssignment(tasks[0].Id, members[0].Id, DateOnly.FromDateTime(DateTime.Today).AddDays(3))
            {
                AssignedAt = new DateTime(2026, 3, 3, 0, 0, 0, DateTimeKind.Utc),
                Status = TaskState.Completed,
                CompletedAt = new DateTime(2026, 3, 5, 0, 0, 0, DateTimeKind.Utc)
            }),
            ["Beta"] = (tasks[1], members[1], new TaskAssignment(tasks[1].Id, members[1].Id, DateOnly.FromDateTime(DateTime.Today).AddDays(2))
            {
                AssignedAt = new DateTime(2026, 3, 2, 0, 0, 0, DateTimeKind.Utc),
                Status = TaskState.Completed,
                CompletedAt = new DateTime(2026, 3, 4, 0, 0, 0, DateTimeKind.Utc)
            }),
            ["Zulu"] = (tasks[2], members[2], new TaskAssignment(tasks[2].Id, members[2].Id, DateOnly.FromDateTime(DateTime.Today).AddDays(1))
            {
                AssignedAt = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc)
            })
        };
        await context.TaskAssignments.AddRangeAsync(assignments.Values.Select(value => value.Item3));
        await context.SaveChangesAsync();
        return assignments;
    }
}
