using HomeTask.Core.Domain.Entities;
using HomeTask.PostgreSqlMigrations.Migrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace HomeTask.Tests.Infra;

public class PostgreSqlMigrationTests
{
    [Fact]
    public void InitialMigration_UpAndDownContainExpectedSchemaOperations()
    {
        var migration = new InitialPostgreSqlCreate();

        var upOperations = migration.UpOperations;
        var taskTable = Assert.IsType<CreateTableOperation>(
            Assert.Single(upOperations.OfType<CreateTableOperation>(), operation => operation.Name == "Tasks"));
        var dueDateColumn = Assert.Single(taskTable.Columns, column => column.Name == nameof(TaskList.DueDate));
        var downOperations = migration.DownOperations;

        Assert.Equal(typeof(DateOnly), dueDateColumn.ClrType);
        Assert.Equal("date", dueDateColumn.ColumnType);
        Assert.Equal(
            new[] { "FamilyMembers", "TaskAssignments", "Tasks" },
            upOperations.OfType<CreateTableOperation>().Select(operation => operation.Name).OrderBy(name => name));
        Assert.Contains(upOperations.OfType<CreateIndexOperation>(), operation => operation.Name == "IX_TaskAssignments_TaskListId");
        Assert.Contains(upOperations.OfType<CreateIndexOperation>(), operation => operation.Name == "IX_TaskAssignments_FamilyMemberId");
        Assert.Equal(
            new[] { "FamilyMembers", "TaskAssignments", "Tasks" },
            downOperations.OfType<DropTableOperation>().Select(operation => operation.Name).OrderBy(name => name));
    }

    [Fact]
    public void InitialMigration_TargetModelMapsDueDateAsDateOnly()
    {
        var migration = new InitialPostgreSqlCreate();

        AssertDueDateIsDateOnly(migration.TargetModel);
    }

    [Fact]
    public void PostgreSqlModelSnapshot_MapsDueDateAsDateOnly()
    {
        var snapshotType = typeof(InitialPostgreSqlCreate).Assembly.GetType(
            "HomeTask.PostgreSqlMigrations.Migrations.HomeTaskDbContextModelSnapshot");
        Assert.NotNull(snapshotType);
        var snapshot = Assert.IsAssignableFrom<ModelSnapshot>(
            Activator.CreateInstance(snapshotType, nonPublic: true));

        AssertDueDateIsDateOnly(snapshot.Model);
    }

    private static void AssertDueDateIsDateOnly(IModel model)
    {
        var taskEntity = Assert.Single(model.GetEntityTypes(),
            entity => entity.Name == typeof(TaskList).FullName);
        var dueDate = taskEntity.FindProperty(nameof(TaskList.DueDate));

        Assert.NotNull(dueDate);
        Assert.Equal(typeof(DateOnly), dueDate.ClrType);
        Assert.Equal("date", dueDate.GetColumnType());
    }
}
