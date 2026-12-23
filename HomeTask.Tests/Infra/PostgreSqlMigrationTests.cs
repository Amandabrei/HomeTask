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
        var dueDateColumn = Assert.Single(taskTable.Columns, column => column.Name == "DueDate");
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
    public void MoveDueDateAndStatusMigrationTransfersFieldsBetweenTaskAndAssignmentTables()
    {
        var migration = new MoveDueDateAndStatusToTaskAssignments();
        var up = migration.UpOperations;
        var down = migration.DownOperations;

        Assert.Contains(up.OfType<AddColumnOperation>(), operation =>
            operation.Table == "TaskAssignments" && operation.Name == "DueDate" && operation.IsNullable);
        Assert.Contains(up.OfType<AddColumnOperation>(), operation =>
            operation.Table == "TaskAssignments" && operation.Name == "Status" && operation.IsNullable);
        Assert.Contains(up.OfType<SqlOperation>(), operation =>
            operation.Sql.Contains("UPDATE \"TaskAssignments\"", StringComparison.Ordinal));
        Assert.Contains(up.OfType<AlterColumnOperation>(), operation =>
            operation.Table == "TaskAssignments" && operation.Name == "DueDate" && !operation.IsNullable);
        Assert.Contains(up.OfType<AlterColumnOperation>(), operation =>
            operation.Table == "TaskAssignments" && operation.Name == "Status" && !operation.IsNullable);
        Assert.Contains(up.OfType<DropColumnOperation>(), operation =>
            operation.Table == "Tasks" && operation.Name == "DueDate");
        Assert.Contains(up.OfType<DropColumnOperation>(), operation =>
            operation.Table == "Tasks" && operation.Name == "Status");

        Assert.Contains(down.OfType<AddColumnOperation>(), operation =>
            operation.Table == "Tasks" && operation.Name == "DueDate" && operation.IsNullable);
        Assert.Contains(down.OfType<AddColumnOperation>(), operation =>
            operation.Table == "Tasks" && operation.Name == "Status" && operation.IsNullable);
        Assert.Contains(down.OfType<SqlOperation>(), operation =>
            operation.Sql.Contains("ORDER BY assignment.\"AssignedAt\" DESC", StringComparison.Ordinal));
        Assert.Contains(down.OfType<DropColumnOperation>(), operation =>
            operation.Table == "TaskAssignments" && operation.Name == "DueDate");
        Assert.Contains(down.OfType<DropColumnOperation>(), operation =>
            operation.Table == "TaskAssignments" && operation.Name == "Status");
    }

    [Fact]
    public void InitialMigration_TargetModelMapsDueDateAsDateOnly()
    {
        var migration = new InitialPostgreSqlCreate();

        AssertDueDateIsDateOnly(
            migration.TargetModel,
            typeof(TaskList).FullName!);
    }

    [Fact]
    public void PostgreSqlModelSnapshot_MapsDueDateAsDateOnly()
    {
        var snapshotType = typeof(InitialPostgreSqlCreate).Assembly.GetType(
            "HomeTask.PostgreSqlMigrations.Migrations.HomeTaskDbContextModelSnapshot");
        Assert.NotNull(snapshotType);
        var snapshot = Assert.IsAssignableFrom<ModelSnapshot>(
            Activator.CreateInstance(snapshotType, nonPublic: true));

        AssertDueDateIsDateOnly(
            snapshot.Model,
            typeof(TaskAssignment).FullName!);
    }

    private static void AssertDueDateIsDateOnly(IModel model, string entityName)
    {
        var taskEntity = Assert.Single(model.GetEntityTypes(),
            entity => entity.Name == entityName);
        var dueDate = taskEntity.FindProperty("DueDate");

        Assert.NotNull(dueDate);
        Assert.Equal(typeof(DateOnly), dueDate.ClrType);
        Assert.Equal("date", dueDate.GetColumnType());
    }
}
