using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Infra.Repositories;

namespace HomeTask.Tests.Infra;

public class TaskRepositoryTests
{
    [Fact]
    public async Task Repository_PersistsQueriesUpdatesAndDeletesTasks()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new TaskRepository(database.Context);
        var task = new TaskList("Lavar louça", "Após o jantar", DateTime.UtcNow.AddDays(1));

        await repository.AddAsync(task);

        Assert.Equal(task.Id, (await repository.GetByIdAsync(task.Id))?.Id);
        Assert.Contains((await repository.GetAllAsync()), saved => saved.Id == task.Id);

        task.NameTask = "Limpar cozinha";
        task.Description = null;
        task.DueDate = DateTime.UtcNow.AddDays(2);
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
}
