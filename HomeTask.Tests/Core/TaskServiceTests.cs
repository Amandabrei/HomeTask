using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Core.Enums;
using HomeTask.HomeTask.Core.Services;
using HomeTask.Tests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace HomeTask.Tests.Core;

public class TaskServiceTests
{
    private readonly InMemoryTaskRepository _repository = new();
    private TaskService CreateService() => new(_repository, NullLogger<TaskService>.Instance);

    [Fact]
    public async Task AddAsync_ValidTask_PersistsTask()
    {
        var task = new TaskList("Vacuum", null, DateOnly.FromDateTime(DateTime.Today).AddDays(1));

        await CreateService().AddAsync(task);

        Assert.Contains(task, _repository.Tasks);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task AddAsync_EmptyName_ThrowsArgumentException(string? name)
    {
        var task = new TaskList(name!, null, DateOnly.FromDateTime(DateTime.Today).AddDays(1));

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().AddAsync(task));
        Assert.Empty(_repository.Tasks);
    }

    [Fact]
    public async Task AddAsync_PastDueDate_ThrowsArgumentException()
    {
        var task = new TaskList("Vacuum", null, DateOnly.FromDateTime(DateTime.Today).AddDays(-1));

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => CreateService().AddAsync(task));

        Assert.Contains("não pode estar no passado", exception.Message);
        Assert.Empty(_repository.Tasks);
    }

    [Fact]
    public async Task UpdateAsync_PastDueDate_ThrowsArgumentExceptionWithoutPersisting()
    {
        var task = new TaskList("Vacuum", null, DateOnly.FromDateTime(DateTime.Today).AddDays(-1));
        _repository.Tasks.Add(task);

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().UpdateAsync(task));

        Assert.Single(_repository.Tasks);
    }

    [Fact]
    public async Task UpdateStatusAsync_ExistingTask_UpdatesStatus()
    {
        var task = new TaskList("Vacuum", null, DateOnly.FromDateTime(DateTime.Today).AddDays(1));
        _repository.Tasks.Add(task);

        var updated = await CreateService().UpdateStatusAsync(task.Id, TaskState.Completed);

        Assert.True(updated);
        Assert.Equal(TaskState.Completed, task.Status);
    }

    [Fact]
    public async Task UpdateStatusAsync_UnknownTask_ReturnsFalse()
    {
        var updated = await CreateService().UpdateStatusAsync(Guid.NewGuid(), TaskState.Completed);

        Assert.False(updated);
        Assert.Empty(_repository.Tasks);
    }

    [Fact]
    public async Task UpdateStatusAsync_UndefinedStatus_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().UpdateStatusAsync(Guid.NewGuid(), (TaskState)99));
    }

    [Fact]
    public async Task DeleteAsync_MissingTask_ThrowsKeyNotFoundException()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(() => CreateService().DeleteAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllTasks()
    {
        var first = new TaskList("Vacuum", null, DateOnly.FromDateTime(DateTime.Today).AddDays(1));
        var second = new TaskList("Dishes", null, DateOnly.FromDateTime(DateTime.Today).AddDays(2));
        _repository.Tasks.AddRange([first, second]);

        var result = await CreateService().GetAllAsync();

        Assert.Equal([first, second], result);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsMatchingTask()
    {
        var expected = new TaskList("Vacuum", null, DateOnly.FromDateTime(DateTime.Today).AddDays(1));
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
        var existing = new TaskList("Vacuum", null, DateOnly.FromDateTime(DateTime.Today).AddDays(1));
        _repository.Tasks.Add(existing);
        existing.NameTask = name!;

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().UpdateAsync(existing));

        Assert.Same(existing, Assert.Single(_repository.Tasks));
    }

    [Fact]
    public async Task UpdateAsync_ValidTask_PersistsChanges()
    {
        var task = new TaskList("Vacuum", null, DateOnly.FromDateTime(DateTime.Today).AddDays(1));
        _repository.Tasks.Add(task);
        task.NameTask = "Clean the kitchen";
        task.Description = "Wipe counters and sweep";

        await CreateService().UpdateAsync(task);

        Assert.Same(task, Assert.Single(_repository.Tasks));
        Assert.Equal("Clean the kitchen", _repository.Tasks[0].NameTask);
        Assert.Equal("Wipe counters and sweep", _repository.Tasks[0].Description);
    }

    [Fact]
    public async Task DeleteAsync_ExistingTask_RemovesOnlyThatTask()
    {
        var toDelete = new TaskList("Vacuum", null, DateOnly.FromDateTime(DateTime.Today).AddDays(1));
        var remaining = new TaskList("Dishes", null, DateOnly.FromDateTime(DateTime.Today).AddDays(2));
        _repository.Tasks.AddRange([toDelete, remaining]);

        await CreateService().DeleteAsync(toDelete.Id);

        Assert.Equal([remaining], _repository.Tasks);
    }

    [Fact]
    public async Task GetPagedAsync_ReturnsRequestedPageAndCorrectMetadata()
    {
        var first = new TaskList("Alpha", null, DateOnly.FromDateTime(DateTime.Today).AddDays(1));
        var second = new TaskList("Beta", null, DateOnly.FromDateTime(DateTime.Today).AddDays(2));
        var third = new TaskList("Zulu", null, DateOnly.FromDateTime(DateTime.Today).AddDays(3));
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
        var task = new TaskList("Alpha", null, DateOnly.FromDateTime(DateTime.Today).AddDays(1));
        _repository.Tasks.Add(task);

        var result = await CreateService().GetPagedAsync(1, 10, "NameTask", "asc", "missing");

        Assert.Equal(0, result.TotalRecords);
        Assert.Equal(0, result.TotalPages);
        Assert.Empty(result.Data);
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
