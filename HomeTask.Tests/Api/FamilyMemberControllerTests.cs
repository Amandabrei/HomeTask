using HomeTask.HomeTask.Api.Controllers;
using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Api.DTOs.Requests;
using HomeTask.HomeTask.Core.Services;
using HomeTask.Tests.TestDoubles;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace HomeTask.Tests.Api;

public class FamilyMemberControllerTests
{
    private readonly InMemoryFamilyMemberRepository _repository = new();
    private FamilyMemberController CreateController() => new(
        new FamilyMemberService(_repository, NullLogger<FamilyMemberService>.Instance),
        NullLogger<FamilyMemberController>.Instance);

    [Fact]
    public async Task Create_ValidRequest_ReturnsCreatedResponse()
    {
        var result = await CreateController().Create(new FamilyMemberCreateRequest
        {
            Name = "Ana",
            Email = "ana@example.com",
            Whatsapp = "+55 (11) 99999-0001"
        });

        var created = Assert.IsType<CreatedAtActionResult>(result);
        var response = Assert.IsType<global::HomeTask.HomeTask.Api.DTOs.Responses.FamilyMemberResponse>(created.Value);
        Assert.Equal(201, created.StatusCode);
        Assert.Equal("Ana", response.Name);
        Assert.Equal("ana@example.com", response.Email);
        Assert.Equal("5511999990001", response.Whatsapp);
        Assert.Single(_repository.Members);
    }

    [Fact]
    public async Task Create_InvalidWhatsapp_ReturnsBadRequestProblemDetails()
    {
        var result = await CreateController().Create(new FamilyMemberCreateRequest
        {
            Name = "Ana",
            Email = "ana@example.com",
            Whatsapp = "123"
        });

        AssertBadRequest(result);
        Assert.Empty(_repository.Members);
    }

    [Fact]
    public async Task Create_MissingWhatsapp_ReturnsBadRequestProblemDetails()
    {
        var result = await CreateController().Create(new FamilyMemberCreateRequest
        {
            Name = "Ana",
            Email = "ana@example.com"
        });

        AssertBadRequest(result);
        Assert.Empty(_repository.Members);
    }

    [Fact]
    public async Task Create_InvalidEmail_ReturnsBadRequestProblemDetails()
    {
        var result = await CreateController().Create(new FamilyMemberCreateRequest
        {
            Name = "Ana",
            Email = "invalid",
            Whatsapp = "5511999990001"
        });

        AssertBadRequest(result);
        Assert.Empty(_repository.Members);
    }

    [Fact]
    public async Task Create_DuplicateWhatsapp_ReturnsConflict()
    {
        _repository.Members.Add(new FamilyMember("Ana", "ana@example.com", "5511999990001"));

        var result = await CreateController().Create(new FamilyMemberCreateRequest
        {
            Name = "Bia",
            Email = "bia@example.com",
            Whatsapp = "+55 (11) 99999-0001"
        });

        var conflict = Assert.IsType<ConflictObjectResult>(result);
        var problem = Assert.IsType<ProblemDetails>(conflict.Value);
        Assert.Equal(409, problem.Status);
        Assert.Equal("WhatsApp já cadastrado", problem.Title);
        Assert.Single(_repository.Members);
    }

    [Fact]
    public async Task Create_DuplicateName_ReturnsConflict()
    {
        _repository.Members.Add(new FamilyMember("Ana", "ana@example.com", "5511999990001"));

        var result = await CreateController().Create(new FamilyMemberCreateRequest
        {
            Name = "  aNA  ",
            Email = "bia@example.com",
            Whatsapp = "5511999990002"
        });

        var conflict = Assert.IsType<ConflictObjectResult>(result);
        var problem = Assert.IsType<ProblemDetails>(conflict.Value);
        Assert.Equal(409, problem.Status);
        Assert.Equal("Nome já cadastrado", problem.Title);
        Assert.Single(_repository.Members);
    }

    [Fact]
    public async Task Update_DuplicateWhatsapp_ReturnsConflict()
    {
        var first = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var second = new FamilyMember("Bia", "bia@example.com", "5511999990002");
        _repository.Members.AddRange([first, second]);

        var result = await CreateController().Update(second.Id, new FamilyMemberUpdateRequest
        {
            Name = "Bia",
            Email = "bia@example.com",
            Whatsapp = "+55 (11) 99999-0001"
        });

        var conflict = Assert.IsType<ConflictObjectResult>(result);
        var problem = Assert.IsType<ProblemDetails>(conflict.Value);
        Assert.Equal(409, problem.Status);
        Assert.Equal("WhatsApp já cadastrado", problem.Title);
        Assert.Equal(2, _repository.Members.Count);
    }

    [Fact]
    public async Task Update_DuplicateName_ReturnsConflict()
    {
        var first = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var second = new FamilyMember("Bia", "bia@example.com", "5511999990002");
        _repository.Members.AddRange([first, second]);

        var result = await CreateController().Update(second.Id, new FamilyMemberUpdateRequest
        {
            Name = " aNA ",
            Email = "bia@example.com",
            Whatsapp = "5511999990002"
        });

        var conflict = Assert.IsType<ConflictObjectResult>(result);
        var problem = Assert.IsType<ProblemDetails>(conflict.Value);
        Assert.Equal(409, problem.Status);
        Assert.Equal("Nome já cadastrado", problem.Title);
        Assert.Equal(2, _repository.Members.Count);
    }

    [Fact]
    public async Task Update_ValidRequest_ReturnsOkAndPersistsChanges()
    {
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        _repository.Members.Add(member);

        var result = await CreateController().Update(member.Id, new FamilyMemberUpdateRequest
        {
            Name = "Ana Maria",
            Email = "ana.maria@example.com",
            Whatsapp = "+55 (11) 98888-0001"
        });

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<global::HomeTask.HomeTask.Api.DTOs.Responses.FamilyMemberResponse>(ok.Value);
        Assert.Equal("Ana Maria", response.Name);
        Assert.Equal("ana.maria@example.com", response.Email);
        Assert.Equal("5511988880001", response.Whatsapp);
        Assert.Equal("5511988880001", member.Whatsapp);
    }

    [Fact]
    public async Task GetById_MissingMember_ReturnsNotFound()
    {
        var result = await CreateController().GetById(Guid.NewGuid());

        Assert.IsType<NotFoundResult>(result);
    }

    private static void AssertBadRequest(IActionResult result)
    {
        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        var problem = Assert.IsType<ProblemDetails>(badRequest.Value);
        Assert.Equal(400, problem.Status);
        Assert.Equal("Dados inválidos", problem.Title);
    }
}
