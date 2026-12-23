using HomeTask.Core.Domain.Entities;
using HomeTask.PostgreSqlMigrations.Migrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace HomeTask.Tests.Infra;

public class PostgreSqlMigrationTargetModelTests
{
    [Fact]
    public void MoveDueDateAndStatusMigration_TargetModelDefinesPostMigrationSchema()
    {
        var model = new MoveDueDateAndStatusToTaskAssignments().TargetModel;
        var familyMember = Assert.Single(model.GetEntityTypes(), entity =>
            entity.Name == typeof(FamilyMember).FullName);
        var task = Assert.Single(model.GetEntityTypes(), entity =>
            entity.Name == typeof(TaskList).FullName);
        var assignment = Assert.Single(model.GetEntityTypes(), entity =>
            entity.Name == typeof(TaskAssignment).FullName);
        var dueDate = Assert.IsAssignableFrom<IProperty>(
            assignment.FindProperty(nameof(TaskAssignment.DueDate)));
        var status = Assert.IsAssignableFrom<IProperty>(
            assignment.FindProperty(nameof(TaskAssignment.Status)));

        Assert.Equal(3, model.GetEntityTypes().Count());
        Assert.Equal("FamilyMembers", familyMember.GetTableName());
        Assert.Equal("Tasks", task.GetTableName());
        Assert.Equal("TaskAssignments", assignment.GetTableName());
        Assert.Equal(typeof(DateOnly), dueDate.ClrType);
        Assert.Equal("date", dueDate.GetColumnType());
        Assert.Equal(typeof(int), status.ClrType);
        Assert.Equal("integer", status.GetColumnType());
        Assert.Null(task.FindProperty("DueDate"));
        Assert.Null(task.FindProperty("Status"));
        Assert.Contains(assignment.GetIndexes(), index =>
            index.Properties.Select(property => property.Name).SequenceEqual([nameof(TaskAssignment.TaskListId)]));
        Assert.Contains(assignment.GetIndexes(), index =>
            index.Properties.Select(property => property.Name).SequenceEqual([nameof(TaskAssignment.FamilyMemberId)]));
        Assert.Equal(2, assignment.GetForeignKeys().Count());
        Assert.All(assignment.GetForeignKeys(), foreignKey =>
            Assert.Equal(DeleteBehavior.Restrict, foreignKey.DeleteBehavior));
    }
}
