using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Core.Services;
using HomeTask.Tests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace HomeTask.Tests.Core;

public class TaskServiceTests
{
    private readonly InMemoryTaskRepository _repository = new();
    private TaskService CreateService() => new(_repository, NullLogger<TaskService>.Instance);

    [Fact]
    public async Task AddAsync_ValidTask_PersistsReusableActivity()
    {
        var before = DateTime.UtcNow;
        var task = new TaskList("Vacuum", "Clean the living room");

        await CreateService().AddAsync(task);

        var after = DateTime.UtcNow;
        Assert.Contains(task, _repository.Tasks);
        Assert.NotEqual(Guid.Empty, task.Id);
        Assert.Equal("Vacuum", task.NameTask);
        Assert.Equal("Clean the living room", task.Description);
        Assert.InRange(task.CreatedAt, before, after);
        Assert.True(task.IsActive);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task AddAsync_EmptyName_ThrowsArgumentException(string? name)
    {
        var task = new TaskList(name!, null);

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().AddAsync(task));
        Assert.Empty(_repository.Tasks);
    }

    [Fact]
    public async Task DeleteAsync_MissingTask_ThrowsKeyNotFoundException()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(() => CreateService().DeleteAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllTasks()
    {
        var first = new TaskList("Vacuum", null);
        var second = new TaskList("Dishes", null);
        _repository.Tasks.AddRange([first, second]);

        var result = await CreateService().GetAllAsync();

        Assert.Equal([first, second], result);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsMatchingTask()
    {
        var expected = new TaskList("Vacuum", null);
        _repository.Tasks.Add(expected);

        var result = await CreateService().GetByIdAsync(expected.Id);

        Assert.Same(expected, result);
    }

    [Fact]
    public async Task GetByIdAsync_MissingTask_ReturnsNull()
    {
        var result = await CreateService().GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task UpdateAsync_EmptyName_ThrowsArgumentExceptionWithoutUpdating(string? name)
    {
        var existing = new TaskList("Vacuum", null);
        _repository.Tasks.Add(existing);
        existing.NameTask = name!;

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().UpdateAsync(existing));

        Assert.Same(existing, Assert.Single(_repository.Tasks));
    }

    [Fact]
    public async Task UpdateAsync_EmptyId_ThrowsArgumentExceptionWithoutPersisting()
    {
        var task = new TaskList("Vacuum", null) { Id = Guid.Empty };

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().UpdateAsync(task));

        Assert.Empty(_repository.Tasks);
    }

    [Fact]
    public async Task UpdateAsync_ValidTaskPersistsNameDescriptionAndActiveState()
    {
        var task = new TaskList("Vacuum", null);
        _repository.Tasks.Add(task);
        task.NameTask = "Clean the kitchen";
        task.Description = "Wipe counters and sweep";
        task.IsActive = false;

        await CreateService().UpdateAsync(task);

        Assert.Same(task, Assert.Single(_repository.Tasks));
        Assert.Equal("Clean the kitchen", _repository.Tasks[0].NameTask);
        Assert.Equal("Wipe counters and sweep", _repository.Tasks[0].Description);
        Assert.False(_repository.Tasks[0].IsActive);
    }

    [Fact]
    public async Task DeleteAsync_ActivityWithAssignmentsReturnsFalseWithoutDeleting()
    {
        var task = new TaskList("Vacuum", null);
        _repository.Tasks.Add(task);
        _repository.HasAssignments = true;

        var deleted = await CreateService().DeleteAsync(task.Id);

        Assert.False(deleted);
        Assert.Same(task, Assert.Single(_repository.Tasks));
    }

    [Fact]
    public async Task DeleteAsync_ExistingTask_RemovesOnlyThatTask()
    {
        var toDelete = new TaskList("Vacuum", null);
        var remaining = new TaskList("Dishes", null);
        _repository.Tasks.AddRange([toDelete, remaining]);

        var deleted = await CreateService().DeleteAsync(toDelete.Id);

        Assert.True(deleted);
        Assert.Equal([remaining], _repository.Tasks);
    }

    [Fact]
    public async Task GetPagedAsync_ReturnsRequestedPageAndCorrectMetadata()
    {
        var first = new TaskList("Alpha", null);
        var second = new TaskList("Beta", null);
        var third = new TaskList("Zulu", null);
        _repository.Tasks.AddRange([first, second, third]);

        var result = await CreateService().GetPagedAsync(2, 2, "NameTask", "DESC", null);

        Assert.Equal(2, result.Page);
        Assert.Equal(2, result.PageSize);
        Assert.Equal(3, result.TotalRecords);
        Assert.Equal(2, result.TotalPages);
        Assert.Equal(first.Id, Assert.Single(result.Data).Id);
    }

    [Fact]
    public async Task GetPagedAsync_NoMatchesReturnsEmptyDataAndZeroPages()
    {
        var task = new TaskList("Alpha", null);
        _repository.Tasks.Add(task);

        var result = await CreateService().GetPagedAsync(1, 10, "NameTask", "asc", "missing");

        Assert.Equal(0, result.TotalRecords);
        Assert.Equal(0, result.TotalPages);
        Assert.Empty(result.Data);
    }

    [Theory]
    [InlineData("asc", false, true)]
    [InlineData("desc", true, false)]
    public async Task GetPagedAsync_SortsByActiveState(
        string sortDirection,
        bool expectedFirst,
        bool expectedLast)
    {
        var active = new TaskList("Active", null) { IsActive = true };
        var inactive = new TaskList("Inactive", null) { IsActive = false };
        _repository.Tasks.AddRange([active, inactive]);

        var result = await CreateService().GetPagedAsync(1, 10, "IsActive", sortDirection, null);

        Assert.Equal(2, result.TotalRecords);
        Assert.Equal(expectedFirst, result.Data.First().IsActive);
        Assert.Equal(expectedLast, result.Data.Last().IsActive);
    }

    [Theory]
    [InlineData(0, 10, "NameTask", "asc")]
    [InlineData(1, 0, "NameTask", "asc")]
    [InlineData(1, 101, "NameTask", "asc")]
    [InlineData(1, 10, "Unsupported", "asc")]
    [InlineData(1, 10, "NameTask", "sideways")]
    public async Task GetPagedAsync_InvalidParametersThrowArgumentException(
        int page,
        int pageSize,
        string sortBy,
        string sortDirection)
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            CreateService().GetPagedAsync(page, pageSize, sortBy, sortDirection, null));
    }
}
