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
        var task = new TaskList("Vacuum", null, DateTime.UtcNow.AddDays(1));

        await CreateService().AddAsync(task);

        Assert.Contains(task, _repository.Tasks);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task AddAsync_EmptyName_ThrowsArgumentException(string? name)
    {
        var task = new TaskList(name!, null, DateTime.UtcNow.AddDays(1));

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().AddAsync(task));
        Assert.Empty(_repository.Tasks);
    }

    [Fact]
    public async Task AddAsync_PastDueDate_ThrowsArgumentException()
    {
        var task = new TaskList("Vacuum", null, DateTime.UtcNow.AddDays(-1));

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => CreateService().AddAsync(task));

        Assert.Contains("não pode estar no passado", exception.Message);
        Assert.Empty(_repository.Tasks);
    }

    [Fact]
    public async Task UpdateAsync_PastDueDate_ThrowsArgumentExceptionWithoutPersisting()
    {
        var task = new TaskList("Vacuum", null, DateTime.UtcNow.AddDays(-1));
        _repository.Tasks.Add(task);

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().UpdateAsync(task));

        Assert.Single(_repository.Tasks);
    }

    [Fact]
    public async Task UpdateStatusAsync_ExistingTask_UpdatesStatus()
    {
        var task = new TaskList("Vacuum", null, DateTime.UtcNow.AddDays(1));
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
}
