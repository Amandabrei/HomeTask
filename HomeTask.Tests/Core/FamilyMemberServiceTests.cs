using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Core.Services;
using HomeTask.Tests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;
using static HomeTask.HomeTask.Core.Services.FamilyMemberService;

namespace HomeTask.Tests.Core;

public class FamilyMemberServiceTests
{
    private readonly InMemoryFamilyMemberRepository _repository = new();
    private FamilyMemberService CreateService() => new(_repository, NullLogger<FamilyMemberService>.Instance);

    [Fact]
    public async Task AddAsync_ValidMember_NormalizesEmailAndWhatsappAndPersists()
    {
        var member = new FamilyMember(" Ana ", "  ANA@Example.COM  ", "+55 (11) 99999-0001");

        await CreateService().AddAsync(member);

        Assert.Equal("ana@example.com", member.Email);
        Assert.Equal("5511999990001", member.Whatsapp);
        Assert.Contains(member, _repository.Members);
    }

    [Theory]
    [InlineData("+55 (11) 99999-0001", "5511999990001")]
    [InlineData("55 11 99999-0001", "5511999990001")]
    [InlineData("+5511999990001", "5511999990001")]
    public async Task AddAsync_WhatsappFormatting_NormalizesNumber(string whatsapp, string expected)
    {
        var member = new FamilyMember("Ana", "ana@example.com", whatsapp);

        await CreateService().AddAsync(member);

        Assert.Equal(expected, member.Whatsapp);
        Assert.Same(member, Assert.Single(_repository.Members));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task AddAsync_MissingWhatsapp_ThrowsArgumentException(string? whatsapp)
    {
        var member = new FamilyMember("Ana", "ana@example.com", whatsapp!);

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().AddAsync(member));
        Assert.Empty(_repository.Members);
    }

    [Theory]
    [InlineData("123")]
    [InlineData("abcdefghij")]
    [InlineData("1234567890123456")]
    public async Task AddAsync_InvalidWhatsappFormat_ThrowsArgumentException(string whatsapp)
    {
        var member = new FamilyMember("Ana", "ana@example.com", whatsapp);

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().AddAsync(member));
        Assert.Empty(_repository.Members);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task AddAsync_EmptyName_ThrowsArgumentException(string? name)
    {
        var member = new FamilyMember(name!, "ana@example.com", "5511999990001");

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().AddAsync(member));
        Assert.Empty(_repository.Members);
    }

    [Fact]
    public async Task AddAsync_DuplicateNameIgnoringCaseAndOuterWhitespace_ThrowsDuplicateNameException()
    {
        _repository.Members.Add(new FamilyMember("Ana", "ana@example.com", "5511999990001"));
        var member = new FamilyMember("  aNA  ", "bia@example.com", "5511999990002");

        await Assert.ThrowsAsync<DuplicateNameException>(() => CreateService().AddAsync(member));

        Assert.Single(_repository.Members);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task AddAsync_OptionalEmail_PersistsMember(string? email)
    {
        var member = new FamilyMember("Ana", email, "5511999990001");

        await CreateService().AddAsync(member);

        Assert.Null(member.Email);
        Assert.Same(member, Assert.Single(_repository.Members));
    }

    [Fact]
    public async Task AddAsync_DuplicateEmailIgnoringCase_ThrowsDuplicateEmailException()
    {
        _repository.Members.Add(new FamilyMember("Ana", "ana@example.com", "5511999990001"));
        var member = new FamilyMember("Bia", " ANA@EXAMPLE.COM ", "5511999990002");

        await Assert.ThrowsAsync<DuplicateEmailException>(() => CreateService().AddAsync(member));
        Assert.Single(_repository.Members);
    }

    [Fact]
    public async Task AddAsync_DuplicateWhatsapp_ThrowsDuplicateWhatsappException()
    {
        _repository.Members.Add(new FamilyMember("Ana", "ana@example.com", "5511999990001"));
        var member = new FamilyMember("Bia", "bia@example.com", "+55 (11) 99999-0001");

        await Assert.ThrowsAsync<DuplicateWhatsappException>(() => CreateService().AddAsync(member));
        Assert.Single(_repository.Members);
    }

    [Fact]
    public async Task UpdateAsync_ExistingMemberCanKeepItsOwnEmailAndWhatsapp()
    {
        var existing = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        _repository.Members.Add(existing);
        existing.Name = "Ana Maria";
        existing.Email = " ANA@EXAMPLE.COM ";
        existing.Whatsapp = "+55 (11) 99999-0001";

        await CreateService().UpdateAsync(existing);

        Assert.Equal("ana@example.com", existing.Email);
        Assert.Equal("5511999990001", existing.Whatsapp);
        Assert.Equal("Ana Maria", _repository.Members.Single().Name);
    }

    [Fact]
    public async Task UpdateAsync_MemberCanKeepItsOwnNameIgnoringCaseAndOuterWhitespace()
    {
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        _repository.Members.Add(member);
        member.Name = "  aNA  ";

        await CreateService().UpdateAsync(member);

        Assert.Equal("  aNA  ", Assert.Single(_repository.Members).Name);
    }

    [Fact]
    public async Task UpdateAsync_NameUsedByAnotherMember_ThrowsDuplicateNameException()
    {
        var first = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var second = new FamilyMember("Bia", "bia@example.com", "5511999990002");
        _repository.Members.AddRange([first, second]);
        second.Name = "  aNA  ";

        await Assert.ThrowsAsync<DuplicateNameException>(() => CreateService().UpdateAsync(second));

        Assert.Equal([first, second], _repository.Members);
    }

    [Fact]
    public async Task UpdateAsync_WhatsappUsedByAnotherMember_ThrowsDuplicateWhatsappException()
    {
        var first = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var second = new FamilyMember("Bia", "bia@example.com", "5511999990002");
        _repository.Members.AddRange([first, second]);
        second.Whatsapp = "+55 (11) 99999-0001";

        await Assert.ThrowsAsync<DuplicateWhatsappException>(() => CreateService().UpdateAsync(second));

        Assert.Equal("+55 (11) 99999-0001", second.Whatsapp);
        Assert.Equal([first, second], _repository.Members);
    }

    [Fact]
    public async Task DeleteAsync_MissingMember_IsAccepted()
    {
        await CreateService().DeleteAsync(Guid.NewGuid());

        Assert.Empty(_repository.Members);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsMatchingMember()
    {
        var expected = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        _repository.Members.Add(expected);

        var result = await CreateService().GetByIdAsync(expected.Id);

        Assert.Same(expected, result);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllMembers()
    {
        var first = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var second = new FamilyMember("Bia", "bia@example.com", "5511999990002");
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
    [InlineData("@example.com")]
    [InlineData("ana@.com")]
    [InlineData("ana@example")]
    [InlineData("not-an-email")]
    public async Task AddAsync_InvalidEmailFormat_ThrowsArgumentException(string email)
    {
        var member = new FamilyMember("Ana", email, "5511999990001");

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().AddAsync(member));

        Assert.Empty(_repository.Members);
    }

    [Fact]
    public async Task AddAsync_LocalPartLongerThan64Characters_IsPersistedByCurrentValidation()
    {
        var email = $"{new string('a', 65)}@example.com";
        var member = new FamilyMember("Ana", email, "5511999990001");

        await CreateService().AddAsync(member);

        Assert.Equal(email, member.Email);
        Assert.Same(member, Assert.Single(_repository.Members));
    }

    [Fact]
    public async Task AddAsync_EmailLongerThan254Characters_IsPersistedByCurrentValidation()
    {
        var longDomain = string.Join(".", Enumerable.Repeat(new string('b', 60), 4));
        var email = $"{new string('a', 64)}@{longDomain}";
        var member = new FamilyMember("Ana", email, "5511999990001");

        await CreateService().AddAsync(member);

        Assert.Equal(email, member.Email);
        Assert.Same(member, Assert.Single(_repository.Members));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task UpdateAsync_EmptyName_ThrowsArgumentException(string? name)
    {
        var existing = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        _repository.Members.Add(existing);
        existing.Name = name!;

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().UpdateAsync(existing));

        Assert.Same(existing, Assert.Single(_repository.Members));
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("ana@.com")]
    public async Task UpdateAsync_InvalidEmail_ThrowsArgumentException(string? email)
    {
        var existing = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        _repository.Members.Add(existing);
        existing.Email = email;

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().UpdateAsync(existing));

        Assert.Same(existing, Assert.Single(_repository.Members));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task UpdateAsync_OptionalEmail_IsAccepted(string? email)
    {
        var existing = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        _repository.Members.Add(existing);
        existing.Email = email;

        await CreateService().UpdateAsync(existing);

        Assert.Null(existing.Email);
        Assert.Same(existing, Assert.Single(_repository.Members));
    }

    [Fact]
    public async Task UpdateAsync_NewEmail_NormalizesEmailAndPersists()
    {
        var existing = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        _repository.Members.Add(existing);
        existing.Email = "  ANA.MARIA@Example.COM  ";

        await CreateService().UpdateAsync(existing);

        Assert.Equal("ana.maria@example.com", existing.Email);
        Assert.Same(existing, Assert.Single(_repository.Members));
    }

    [Fact]
    public async Task UpdateAsync_EmailUsedByAnotherMember_ThrowsDuplicateEmailException()
    {
        var first = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var second = new FamilyMember("Bia", "bia@example.com", "5511999990002");
        _repository.Members.AddRange([first, second]);
        second.Email = " ANA@EXAMPLE.COM ";

        await Assert.ThrowsAsync<DuplicateEmailException>(() => CreateService().UpdateAsync(second));

        Assert.Equal(" ANA@EXAMPLE.COM ", second.Email);
        Assert.Equal([first, second], _repository.Members);
    }

    [Fact]
    public async Task DeleteAsync_ExistingMember_RemovesOnlyThatMember()
    {
        var toDelete = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var remaining = new FamilyMember("Bia", "bia@example.com", "5511999990002");
        _repository.Members.AddRange([toDelete, remaining]);

        await CreateService().DeleteAsync(toDelete.Id);

        Assert.Equal([remaining], _repository.Members);
    }
}
