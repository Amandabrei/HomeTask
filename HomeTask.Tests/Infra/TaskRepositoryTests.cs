using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Core.Enums;
using HomeTask.HomeTask.Infra.Data;
using HomeTask.HomeTask.Infra.Repositories;

namespace HomeTask.Tests.Infra;

public class TaskRepositoryTests
{
    [Theory]
    [InlineData("NameTask", "asc", "Alpha,Beta,Zulu")]
    [InlineData("NameTask", "desc", "Zulu,Beta,Alpha")]
    [InlineData("Description", "asc", "Beta,Zulu,Alpha")]
    [InlineData("Description", "desc", "Alpha,Zulu,Beta")]
    [InlineData("CreatedAt", "asc", "Zulu,Beta,Alpha")]
    [InlineData("CreatedAt", "desc", "Alpha,Beta,Zulu")]
    [InlineData("DueDate", "asc", "Zulu,Beta,Alpha")]
    [InlineData("DueDate", "desc", "Alpha,Beta,Zulu")]
    [InlineData("Status", "asc", "Beta,Zulu,Alpha")]
    [InlineData("Status", "desc", "Alpha,Zulu,Beta")]
    public async Task GetPagedAsync_SortsEverySupportedFieldInBothDirections(
        string sortBy,
        string sortDirection,
        string expectedNames)
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new TaskRepository(database.Context);
        await AddTasksAsync(database.Context);

        var result = await repository.GetPagedAsync(1, 10, sortBy, sortDirection, null);

        Assert.Equal(3, result.TotalRecords);
        Assert.Equal(expectedNames.Split(','), result.Data.Select(task => task.NameTask));
    }

    [Fact]
    public async Task GetPagedAsync_FiltersBeforeCountingAndPaginatesResults()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new TaskRepository(database.Context);
        await AddTasksAsync(database.Context);

        var filtered = await repository.GetPagedAsync(1, 1, "NameTask", "asc", " alp ");
        var secondPage = await repository.GetPagedAsync(2, 1, "NameTask", "asc", "   ");
        var beyondEnd = await repository.GetPagedAsync(4, 1, "NameTask", "asc", null);
        var noMatches = await repository.GetPagedAsync(1, 10, "NameTask", "asc", "missing");

        Assert.Equal(1, filtered.TotalRecords);
        Assert.Equal("Alpha", Assert.Single(filtered.Data).NameTask);
        Assert.Equal(3, secondPage.TotalRecords);
        Assert.Equal("Beta", Assert.Single(secondPage.Data).NameTask);
        Assert.Equal(3, beyondEnd.TotalRecords);
        Assert.Empty(beyondEnd.Data);
        Assert.Equal(0, noMatches.TotalRecords);
        Assert.Empty(noMatches.Data);
    }

    [Theory]
    [InlineData("asc", false, true)]
    [InlineData("desc", true, false)]
    public async Task GetPagedAsync_SortsByIsActiveInBothDirections(
        string sortDirection,
        bool expectedFirst,
        bool expectedLast)
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new TaskRepository(database.Context);
        await AddTasksAsync(database.Context);

        var result = await repository.GetPagedAsync(1, 10, "IsActive", sortDirection, null);

        Assert.Equal(3, result.TotalRecords);
        Assert.Equal(expectedFirst, result.Data.First().IsActive);
        Assert.Equal(expectedLast, result.Data.Last().IsActive);
    }

    [Fact]
    public async Task GetPagedAsync_EmptyRepositoryAndUnsupportedSortReturnEmptyResults()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new TaskRepository(database.Context);

        var empty = await repository.GetPagedAsync(1, 10, "NameTask", "asc", null);

        Assert.Equal(0, empty.TotalRecords);
        Assert.Empty(empty.Data);

        await AddTasksAsync(database.Context);
        var fallback = await repository.GetPagedAsync(1, 10, "unsupported", "desc", null);

        Assert.Equal(3, fallback.TotalRecords);
        Assert.Equal(new[] { "Alpha", "Beta", "Zulu" }, fallback.Data.Select(task => task.NameTask));
    }

    [Fact]
    public async Task Repository_PersistsQueriesUpdatesAndDeletesTasks()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new TaskRepository(database.Context);
        var task = new TaskList("Lavar louça", "Após o jantar", DateOnly.FromDateTime(DateTime.Today).AddDays(1));

        await repository.AddAsync(task);

        Assert.Equal(task.Id, (await repository.GetByIdAsync(task.Id))?.Id);
        Assert.Contains((await repository.GetAllAsync()), saved => saved.Id == task.Id);

        task.NameTask = "Limpar cozinha";
        task.Description = null;
        task.DueDate = DateOnly.FromDateTime(DateTime.Today).AddDays(2);
        task.IsActive = false;
        await repository.UpdateAsync(task);

        var updated = await repository.GetByIdAsync(task.Id);
        Assert.NotNull(updated);
        Assert.Equal("Limpar cozinha", updated.NameTask);
        Assert.Null(updated.Description);
        Assert.Equal(task.DueDate, updated.DueDate);
        Assert.False(updated.IsActive);

        await repository.DeleteAsync(task.Id);

        Assert.Null(await repository.GetByIdAsync(task.Id));
    }

    private static async Task AddTasksAsync(HomeTaskDbContext context)
    {
        var tasks = new[]
        {
            new TaskList("Alpha", "Zulu", DateOnly.FromDateTime(DateTime.Today).AddDays(3))
            {
                CreatedAt = new DateTime(2026, 3, 3, 0, 0, 0, DateTimeKind.Utc),
                Status = TaskState.Completed,
                IsActive = true
            },
            new TaskList("Beta", "Alpha", DateOnly.FromDateTime(DateTime.Today).AddDays(2))
            {
                CreatedAt = new DateTime(2026, 3, 2, 0, 0, 0, DateTimeKind.Utc),
                Status = TaskState.Pending,
                IsActive = false
            },
            new TaskList("Zulu", "Mike", DateOnly.FromDateTime(DateTime.Today).AddDays(1))
            {
                CreatedAt = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc),
                Status = TaskState.InProgress,
                IsActive = false
            }
        };

        await context.Tasks.AddRangeAsync(tasks);
        await context.SaveChangesAsync();
    }
}
