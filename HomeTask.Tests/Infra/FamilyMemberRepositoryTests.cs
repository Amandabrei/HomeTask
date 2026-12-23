using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Infra.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HomeTask.Tests.Infra;

public class FamilyMemberRepositoryTests
{
    [Fact]
    public async Task Repository_PersistsQueriesUpdatesAndDeletesMembers()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new FamilyMemberRepository(database.Context);
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");

        await repository.AddAsync(member);

        Assert.Equal(member.Id, (await repository.GetByIdAsync(member.Id))?.Id);
        Assert.Equal(member.Id, (await repository.GetByEmailAsync("ana@example.com"))?.Id);
        Assert.Equal(member.Id, (await repository.GetByWhatsappAsync("5511999990001"))?.Id);
        Assert.Contains((await repository.GetAllAsync()), saved => saved.Id == member.Id);

        member.Name = "Ana Maria";
        member.Email = "ana.maria@example.com";
        member.IsActive = false;
        await repository.UpdateAsync(member);

        var updated = await repository.GetByIdAsync(member.Id);
        Assert.NotNull(updated);
        Assert.Equal("Ana Maria", updated.Name);
        Assert.Equal("ana.maria@example.com", updated.Email);
        Assert.False(updated.IsActive);

        await repository.DeleteAsync(member.Id);

        Assert.Null(await repository.GetByIdAsync(member.Id));
    }

    [Fact]
    public async Task GetByNameAsync_IgnoresCaseAndOuterWhitespace()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new FamilyMemberRepository(database.Context);
        var member = new FamilyMember("  Ana  ", "ana@example.com", "5511999990001");
        await repository.AddAsync(member);

        var result = await repository.GetByNameAsync(" aNA ");

        Assert.Equal(member.Id, result?.Id);
    }

    [Fact]
    public async Task AddAsync_DuplicateEmailViolatesUniqueConstraint()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new FamilyMemberRepository(database.Context);
        await repository.AddAsync(new FamilyMember("Ana", "ana@example.com", "5511999990001"));

        await Assert.ThrowsAsync<DbUpdateException>(() => repository.AddAsync(new FamilyMember("Bia", "ana@example.com", "5511999990002")));
    }
}
