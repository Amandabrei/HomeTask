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
}
