using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Core.Services;
using HomeTask.Tests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace HomeTask.Tests.Core;

public class FamilyMemberServiceTests
{
    private readonly InMemoryFamilyMemberRepository _repository = new();
    private FamilyMemberService CreateService() => new(_repository, NullLogger<FamilyMemberService>.Instance);

    [Fact]
    public async Task AddAsync_ValidMember_NormalizesEmailAndPersists()
    {
        var member = new FamilyMember(" Ana ", "  ANA@Example.COM  ");

        await CreateService().AddAsync(member);

        Assert.Equal("ana@example.com", member.Email);
        Assert.Contains(member, _repository.Members);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task AddAsync_EmptyName_ThrowsArgumentException(string? name)
    {
        var member = new FamilyMember(name!, "ana@example.com");

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().AddAsync(member));
        Assert.Empty(_repository.Members);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-an-email")]
    [InlineData("a..b@example.com")]
    public async Task AddAsync_InvalidEmail_ThrowsArgumentException(string? email)
    {
        var member = new FamilyMember("Ana", email);

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().AddAsync(member));
        Assert.Empty(_repository.Members);
    }

    [Fact]
    public async Task AddAsync_DuplicateEmailIgnoringCase_ThrowsDuplicateEmailException()
    {
        _repository.Members.Add(new FamilyMember("Ana", "ana@example.com"));
        var member = new FamilyMember("Bia", " ANA@EXAMPLE.COM ");

        await Assert.ThrowsAsync<DuplicateEmailException>(() => CreateService().AddAsync(member));
        Assert.Single(_repository.Members);
    }

    [Fact]
    public async Task UpdateAsync_ExistingMemberCanKeepItsOwnEmail()
    {
        var existing = new FamilyMember("Ana", "ana@example.com");
        _repository.Members.Add(existing);
        existing.Name = "Ana Maria";
        existing.Email = " ANA@EXAMPLE.COM ";

        await CreateService().UpdateAsync(existing);

        Assert.Equal("ana@example.com", existing.Email);
        Assert.Equal("Ana Maria", _repository.Members.Single().Name);
    }

    [Fact]
    public async Task DeleteAsync_MissingMember_ThrowsKeyNotFoundException()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(() => CreateService().DeleteAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsMatchingMember()
    {
        var expected = new FamilyMember("Ana", "ana@example.com");
        _repository.Members.Add(expected);

        var result = await CreateService().GetByIdAsync(expected.Id);

        Assert.Same(expected, result);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllMembers()
    {
        var first = new FamilyMember("Ana", "ana@example.com");
        var second = new FamilyMember("Bia", "bia@example.com");
        _repository.Members.AddRange([first, second]);

        var result = await CreateService().GetAllAsync();

        Assert.Equal([first, second], result);
    }

    [Fact]
    public async Task GetByIdAsync_MissingMember_ReturnsNull()
    {
        var result = await CreateService().GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Theory]
    [InlineData(" ")]
    [InlineData("a..b@example.com")]
    [InlineData("ana@-example.com")]
    [InlineData("ana@example")]
    public async Task AddAsync_InvalidEmailFormat_ThrowsArgumentException(string email)
    {
        var member = new FamilyMember("Ana", email);

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().AddAsync(member));

        Assert.Empty(_repository.Members);
    }

    [Fact]
    public async Task AddAsync_LocalPartLongerThan64Characters_ThrowsArgumentException()
    {
        var email = $"{new string('a', 65)}@example.com";

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().AddAsync(new FamilyMember("Ana", email)));

        Assert.Empty(_repository.Members);
    }

    [Fact]
    public async Task AddAsync_EmailLongerThan254Characters_ThrowsArgumentException()
    {
        var longDomain = string.Join(".", Enumerable.Repeat(new string('b', 60), 4));
        var email = $"{new string('a', 64)}@{longDomain}";

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().AddAsync(new FamilyMember("Ana", email)));

        Assert.Empty(_repository.Members);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task UpdateAsync_EmptyName_ThrowsArgumentException(string? name)
    {
        var existing = new FamilyMember("Ana", "ana@example.com");
        _repository.Members.Add(existing);
        existing.Name = name!;

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().UpdateAsync(existing));

        Assert.Same(existing, Assert.Single(_repository.Members));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-an-email")]
    public async Task UpdateAsync_InvalidEmail_ThrowsArgumentException(string? email)
    {
        var existing = new FamilyMember("Ana", "ana@example.com");
        _repository.Members.Add(existing);
        existing.Email = email;

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().UpdateAsync(existing));

        Assert.Same(existing, Assert.Single(_repository.Members));
    }

    [Fact]
    public async Task UpdateAsync_NewEmail_NormalizesEmailAndPersists()
    {
        var existing = new FamilyMember("Ana", "ana@example.com");
        _repository.Members.Add(existing);
        existing.Email = "  ANA.MARIA@Example.COM  ";

        await CreateService().UpdateAsync(existing);

        Assert.Equal("ana.maria@example.com", existing.Email);
        Assert.Same(existing, Assert.Single(_repository.Members));
    }

    [Fact]
    public async Task UpdateAsync_EmailUsedByAnotherMember_ThrowsDuplicateEmailException()
    {
        var first = new FamilyMember("Ana", "ana@example.com");
        var second = new FamilyMember("Bia", "bia@example.com");
        _repository.Members.AddRange([first, second]);
        second.Email = " ANA@EXAMPLE.COM ";

        await Assert.ThrowsAsync<DuplicateEmailException>(() => CreateService().UpdateAsync(second));

        Assert.Equal(" ANA@EXAMPLE.COM ", second.Email);
        Assert.Equal([first, second], _repository.Members);
    }

    [Fact]
    public async Task DeleteAsync_ExistingMember_RemovesOnlyThatMember()
    {
        var toDelete = new FamilyMember("Ana", "ana@example.com");
        var remaining = new FamilyMember("Bia", "bia@example.com");
        _repository.Members.AddRange([toDelete, remaining]);

        await CreateService().DeleteAsync(toDelete.Id);

        Assert.Equal([remaining], _repository.Members);
    }
}
