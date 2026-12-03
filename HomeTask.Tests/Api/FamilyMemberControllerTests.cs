using HomeTask.Api.Controllers;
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
    private FamilyMemberController CreateController() => new(new FamilyMemberService(_repository, NullLogger<FamilyMemberService>.Instance));

    [Fact]
    public async Task Create_ValidRequest_ReturnsCreatedResponse()
    {
        var result = await CreateController().Create(new FamilyMemberCreateRequest { Name = "Ana", Email = "ana@example.com" });

        var created = Assert.IsType<CreatedAtActionResult>(result);
        var response = Assert.IsType<global::HomeTask.HomeTask.Api.DTOs.Responses.FamilyMemberResponse>(created.Value);
        Assert.Equal(201, created.StatusCode);
        Assert.Equal("Ana", response.Name);
        Assert.Equal("ana@example.com", response.Email);
        Assert.Single(_repository.Members);
    }

    [Fact]
    public async Task Create_InvalidEmail_ReturnsBadRequestProblemDetails()
    {
        var result = await CreateController().Create(new FamilyMemberCreateRequest { Name = "Ana", Email = "invalid" });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        var problem = Assert.IsType<ProblemDetails>(badRequest.Value);
        Assert.Equal(400, problem.Status);
        Assert.Equal("Dados inválidos", problem.Title);
        Assert.Empty(_repository.Members);
    }

    [Fact]
    public async Task GetById_MissingMember_ReturnsNotFound()
    {
        var result = await CreateController().GetById(Guid.NewGuid());

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal(404, Assert.IsType<ProblemDetails>(notFound.Value).Status);
    }
}
