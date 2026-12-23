using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Infra.Data;
using HomeTask.Infra.Data.Migrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace HomeTask.Tests.Infra;

public class InfrastructureMigrationRegressionTests
{
    [Fact]
    public void InitialCreateMigration_UpAndDownOperationsDefineExpectedSchema()
    {
        var migration = new InitialCreate();
        var upOperations = migration.UpOperations;
        var familyMembers = Assert.Single(
            upOperations.OfType<CreateTableOperation>(),
            operation => operation.Name == "FamilyMembers");
        var email = Assert.Single(familyMembers.Columns, column => column.Name == "Email");

        Assert.Equal("NOCASE", email.Collation);
        Assert.True(email.IsNullable);
        Assert.Equal(254, email.MaxLength);
        Assert.Equal(
            new[] { "FamilyMembers", "TaskAssignments", "Tasks" },
            upOperations.OfType<CreateTableOperation>()
                .Select(operation => operation.Name)
                .OrderBy(name => name));
        Assert.Contains(upOperations.OfType<CreateIndexOperation>(), operation =>
            operation.Name == "IX_FamilyMembers_Email" && operation.IsUnique);
        Assert.Contains(upOperations.OfType<CreateIndexOperation>(), operation =>
            operation.Name == "IX_FamilyMembers_Whatsapp" && operation.IsUnique);

        Assert.Equal(
            new[] { "FamilyMembers", "TaskAssignments", "Tasks" },
            migration.DownOperations.OfType<DropTableOperation>()
                .Select(operation => operation.Name)
                .OrderBy(name => name));
    }

    [Fact]
    public void RemoveEmailNoCaseCollationMigration_UpAndDownChangeOnlyEmailCollation()
    {
        var migration = new RemoveEmailNoCaseCollation();
        var up = Assert.IsType<AlterColumnOperation>(Assert.Single(migration.UpOperations));
        var down = Assert.IsType<AlterColumnOperation>(Assert.Single(migration.DownOperations));

        Assert.Equal("FamilyMembers", up.Table);
        Assert.Equal("Email", up.Name);
        Assert.Equal("NOCASE", up.OldColumn.Collation);
        Assert.Null(up.Collation);
        Assert.Equal(254, up.MaxLength);
        Assert.True(up.IsNullable);

        Assert.Equal("FamilyMembers", down.Table);
        Assert.Equal("Email", down.Name);
        Assert.Null(down.OldColumn.Collation);
        Assert.Equal("NOCASE", down.Collation);
        Assert.Equal(254, down.MaxLength);
        Assert.True(down.IsNullable);
    }

    [Fact]
    public void SqliteModelSnapshot_ContainsExpectedEntitiesColumnsAndRelationships()
    {
        var snapshotType = typeof(HomeTaskDbContext).Assembly.GetType(
            "HomeTask.Infra.Data.Migrations.HomeTaskDbContextModelSnapshot");
        Assert.NotNull(snapshotType);
        var snapshot = Assert.IsAssignableFrom<ModelSnapshot>(
            Activator.CreateInstance(snapshotType, nonPublic: true));
        var model = snapshot.Model;
        var familyMember = Assert.Single(model.GetEntityTypes(), entity =>
            entity.Name == typeof(FamilyMember).FullName);
        var task = Assert.Single(model.GetEntityTypes(), entity =>
            entity.Name == typeof(TaskList).FullName);
        var assignment = Assert.Single(model.GetEntityTypes(), entity =>
            entity.Name == typeof(TaskAssignment).FullName);

        Assert.Equal("FamilyMembers", familyMember.GetTableName());
        Assert.Equal("Tasks", task.GetTableName());
        Assert.Equal("TaskAssignments", assignment.GetTableName());
        Assert.Equal(typeof(DateTime), task.FindProperty("DueDate")?.ClrType);
        Assert.Equal(typeof(DateTime?), assignment.FindProperty("CompletedAt")?.ClrType);
        Assert.Contains(familyMember.GetIndexes(), index =>
            index.IsUnique && index.Properties.Select(property => property.Name).SequenceEqual(["Email"]));
        Assert.Contains(familyMember.GetIndexes(), index =>
            index.IsUnique && index.Properties.Select(property => property.Name).SequenceEqual(["Whatsapp"]));
        Assert.Equal(2, assignment.GetForeignKeys().Count());
        Assert.All(assignment.GetForeignKeys(), foreignKey =>
            Assert.Equal(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict, foreignKey.DeleteBehavior));
    }
}
