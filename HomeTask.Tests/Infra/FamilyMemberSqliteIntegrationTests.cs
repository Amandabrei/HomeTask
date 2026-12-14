using HomeTask.Api.Controllers;
using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Api.Controllers;
using HomeTask.HomeTask.Api.DTOs.Requests;
using HomeTask.HomeTask.Core.Services;
using HomeTask.HomeTask.Infra.Repositories;
using HomeTask.Tests.TestDoubles;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using static HomeTask.HomeTask.Core.Services.FamilyMemberService;

namespace HomeTask.Tests.Infra;

public class FamilyMemberSqliteIntegrationTests
{
    [Theory]
    [InlineData("Name", "asc", "Ana", "Bia")]
    [InlineData("Name", "DESC", "Bia", "Ana")]
    [InlineData("Email", "asc", "Ana", "Bia")]
    [InlineData("Email", "desc", "Bia", "Ana")]
    [InlineData("Whatsapp", "asc", "Ana", "Bia")]
    [InlineData("Whatsapp", "desc", "Bia", "Ana")]
    [InlineData("CreatedAt", "asc", "Ana", "Bia")]
    [InlineData("CreatedAt", "desc", "Bia", "Ana")]
    [InlineData("IsActive", "asc", "Bia", "Ana")]
    [InlineData("IsActive", "desc", "Ana", "Bia")]
    public async Task GetPagedAsync_SortsByEverySupportedField(
        string sortBy,
        string sortDirection,
        string firstName,
        string secondName)
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new FamilyMemberRepository(database.Context);
        var members = CreateMembers();
        await database.Context.FamilyMembers.AddRangeAsync(members);
        await database.Context.SaveChangesAsync();

        var result = await repository.GetPagedAsync(1, 10, sortBy, sortDirection, null);

        Assert.Equal(2, result.TotalRecords);
        Assert.Collection(
            result.Data,
            member => Assert.Equal(firstName, member.Name),
            member => Assert.Equal(secondName, member.Name));
    }

    [Fact]
    public async Task GetPagedAsync_FiltersAndCountsBeforeApplyingPagination()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new FamilyMemberRepository(database.Context);
        await database.Context.FamilyMembers.AddRangeAsync(
            CreateMembers().Append(new FamilyMember("Ana Paula", "ana.paula@example.com", "5511999990003")));
        await database.Context.SaveChangesAsync();

        var firstPage = await repository.GetPagedAsync(1, 1, "Name", "asc", " Ana ");
        var secondPage = await repository.GetPagedAsync(2, 1, "Name", "asc", " Ana ");
        var noMatches = await repository.GetPagedAsync(1, 10, "Name", "asc", "missing");

        Assert.Equal(2, firstPage.TotalRecords);
        Assert.Equal("Ana", Assert.Single(firstPage.Data).Name);
        Assert.Equal(2, secondPage.TotalRecords);
        Assert.Equal("Ana Paula", Assert.Single(secondPage.Data).Name);
        Assert.Equal(0, noMatches.TotalRecords);
        Assert.Empty(noMatches.Data);
    }

    [Fact]
    public async Task GetPagedAsync_EmptyDatabaseAndUnknownSortReturnEmptyNameOrderedResults()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new FamilyMemberRepository(database.Context);

        var empty = await repository.GetPagedAsync(1, 10, "Name", "asc", null);
        await database.Context.FamilyMembers.AddRangeAsync(CreateMembers());
        await database.Context.SaveChangesAsync();
        var fallback = await repository.GetPagedAsync(1, 10, "unsupported", "desc", " ");

        Assert.Equal(0, empty.TotalRecords);
        Assert.Empty(empty.Data);
        Assert.Equal(new[] { "Ana", "Bia" }, fallback.Data.Select(member => member.Name));
    }

    [Fact]
    public async Task Repository_LookupsAndMutationsHandleMissingRecords()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new FamilyMemberRepository(database.Context);
        var missingId = Guid.NewGuid();

        Assert.Empty(await repository.GetAllAsync());
        Assert.Null(await repository.GetByIdAsync(missingId));
        Assert.Null(await repository.GetByEmailAsync("missing@example.com"));
        Assert.Null(await repository.GetByWhatsappAsync("5511999990099"));

        await repository.UpdateAsync(new FamilyMember("Missing", null, "5511999990099") { Id = missingId });
        await repository.DeleteAsync(missingId);

        Assert.Empty(await repository.GetAllAsync());
    }

    [Fact]
    public async Task FamilyMemberService_GetPagedAsyncReturnsRequestedPageAndPageCount()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new FamilyMemberRepository(database.Context);
        await database.Context.FamilyMembers.AddRangeAsync(
            CreateMembers().Append(new FamilyMember("Caio", null, "5511999990003")));
        await database.Context.SaveChangesAsync();
        var service = CreateService(repository);

        var firstPage = await service.GetPagedAsync(1, 2, "Name", "asc", null);
        var secondPage = await service.GetPagedAsync(2, 2, "Name", "asc", null);

        Assert.Equal(3, firstPage.TotalRecords);
        Assert.Equal(2, firstPage.TotalPages);
        Assert.Equal(new[] { "Ana", "Bia" }, firstPage.Data.Select(member => member.Name));
        Assert.Equal("Caio", Assert.Single(secondPage.Data).Name);
    }

    [Theory]
    [InlineData(0, 10, "Name", "asc")]
    [InlineData(1, 0, "Name", "asc")]
    [InlineData(1, 101, "Name", "asc")]
    [InlineData(1, 10, "Unknown", "asc")]
    [InlineData(1, 10, "Name", "up")]
    public async Task FamilyMemberService_GetPagedAsyncRejectsInvalidParameters(
        int page,
        int pageSize,
        string sortBy,
        string sortDirection)
    {
        var service = CreateService(new InMemoryFamilyMemberRepository());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.GetPagedAsync(page, pageSize, sortBy, sortDirection, null));
    }

    [Fact]
    public async Task FamilyMemberController_GetPagedReturnsMappedResultsAndBadRequestForInvalidPage()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new FamilyMemberRepository(database.Context);
        await database.Context.FamilyMembers.AddRangeAsync(CreateMembers());
        await database.Context.SaveChangesAsync();
        var controller = CreateController(repository);

        var success = Assert.IsType<OkObjectResult>(await controller.GetPaged(1, 1, "Name", "asc", null));
        var response = Assert.IsType<global::HomeTask.HomeTask.Core.DTOs.Responses.PagedResponse<global::HomeTask.HomeTask.Api.DTOs.Responses.FamilyMemberResponse>>(success.Value);
        var invalid = Assert.IsType<BadRequestObjectResult>(await controller.GetPaged(0));
        var problem = Assert.IsType<ProblemDetails>(invalid.Value);

        Assert.Equal(2, response.TotalRecords);
        Assert.Equal("Ana", Assert.Single(response.Data).Name);
        Assert.Equal(400, problem.Status);
        Assert.Equal("Parâmetros inválidos", problem.Title);
    }

    [Fact]
    public async Task FamilyMemberController_CreateUpdateGetAndDeleteUseSqlitePersistence()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new FamilyMemberRepository(database.Context);
        var controller = CreateController(repository);

        var created = Assert.IsType<CreatedAtActionResult>(await controller.Create(new FamilyMemberCreateRequest
        {
            Name = "Carla",
            Email = " CARLA@EXAMPLE.COM ",
            Whatsapp = "+55 (11) 99999-0003"
        }));
        var response = Assert.IsType<global::HomeTask.HomeTask.Api.DTOs.Responses.FamilyMemberResponse>(created.Value);
        var updated = Assert.IsType<OkObjectResult>(await controller.Update(response.Id, new FamilyMemberUpdateRequest
        {
            Name = "Carla Maria",
            Email = "carla.maria@example.com",
            Whatsapp = "5511988880003"
        }));
        var updatedResponse = Assert.IsType<global::HomeTask.HomeTask.Api.DTOs.Responses.FamilyMemberResponse>(updated.Value);
        var listed = Assert.IsType<OkObjectResult>(await controller.GetAll());
        var deleted = await controller.Delete(response.Id);
        var missing = await controller.GetById(response.Id);

        Assert.Equal("carla@example.com", response.Email);
        Assert.Equal("5511999990003", response.Whatsapp);
        Assert.Equal("Carla Maria", updatedResponse.Name);
        Assert.Equal("Carla Maria", Assert.Single(Assert.IsAssignableFrom<IEnumerable<global::HomeTask.HomeTask.Api.DTOs.Responses.FamilyMemberResponse>>(listed.Value)).Name);
        Assert.IsType<NoContentResult>(deleted);
        Assert.IsType<NotFoundResult>(missing);
    }

    [Theory]
    [InlineData("ana@example.com", "5511999990003", "E-mail já cadastrado")]
    [InlineData("carla@example.com", "5511999990001", "WhatsApp já cadastrado")]
    public async Task FamilyMemberController_CreateReturnsConflictForDuplicateContactDetails(
        string email,
        string whatsapp,
        string title)
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new FamilyMemberRepository(database.Context);
        await repository.AddAsync(new FamilyMember("Ana", "ana@example.com", "5511999990001"));
        var controller = CreateController(repository);

        var result = Assert.IsType<ConflictObjectResult>(await controller.Create(new FamilyMemberCreateRequest
        {
            Name = "Carla",
            Email = email,
            Whatsapp = whatsapp
        }));
        var problem = Assert.IsType<ProblemDetails>(result.Value);

        Assert.Equal(409, problem.Status);
        Assert.Equal(title, problem.Title);
        Assert.Single(await repository.GetAllAsync());
    }

    [Fact]
    public async Task FamilyMemberController_UpdateDuplicateEmailReturnsConflictWithoutPersistingChanges()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new FamilyMemberRepository(database.Context);
        var first = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var second = new FamilyMember("Bia", "bia@example.com", "5511999990002");
        await repository.AddAsync(first);
        await repository.AddAsync(second);
        var controller = CreateController(repository);

        var result = Assert.IsType<ConflictObjectResult>(await controller.Update(second.Id, new FamilyMemberUpdateRequest
        {
            Name = "Bia Maria",
            Email = "ana@example.com",
            Whatsapp = second.Whatsapp
        }));
        await database.Context.Entry(second).ReloadAsync();

        Assert.Equal("E-mail já cadastrado", Assert.IsType<ProblemDetails>(result.Value).Title);
        Assert.Equal("Bia", second.Name);
        Assert.Equal("bia@example.com", second.Email);
        Assert.Equal(2, (await repository.GetAllAsync()).Count());
    }

    [Fact]
    public async Task FamilyMemberController_GetPagedRethrowsUnexpectedRepositoryFailure()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var controller = CreateController(new FamilyMemberRepository(database.Context));
        await database.Context.DisposeAsync();

        await Assert.ThrowsAsync<ObjectDisposedException>(() => controller.GetPaged());
    }

    [Fact]
    public async Task FamilyMemberController_UpdateRejectsInvalidDataAndMissingRecords()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new FamilyMemberRepository(database.Context);
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        await repository.AddAsync(member);
        var controller = CreateController(repository);

        var invalid = Assert.IsType<BadRequestObjectResult>(await controller.Update(member.Id, new FamilyMemberUpdateRequest
        {
            Name = "A",
            Email = "ana@example.com",
            Whatsapp = "5511999990001"
        }));
        var missingUpdate = await controller.Update(Guid.NewGuid(), new FamilyMemberUpdateRequest());
        var missingDelete = await controller.Delete(Guid.NewGuid());
        await database.Context.Entry(member).ReloadAsync();

        Assert.Equal(400, Assert.IsType<ProblemDetails>(invalid.Value).Status);
        Assert.IsType<NotFoundResult>(missingUpdate);
        Assert.IsType<NotFoundResult>(missingDelete);
        Assert.Equal("Ana", (await repository.GetByIdAsync(member.Id))?.Name);
    }

    private static FamilyMember[] CreateMembers()
    {
        return
        [
            new FamilyMember("Ana", "ana@example.com", "5511999990001")
            {
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsActive = true
            },
            new FamilyMember("Bia", "bia@example.com", "5511999990002")
            {
                CreatedAt = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                IsActive = false
            }
        ];
    }

    private static FamilyMemberService CreateService(global::HomeTask.HomeTask.Core.Interfaces.IFamilyMemberRepository repository)
    {
        return new FamilyMemberService(repository, NullLogger<FamilyMemberService>.Instance);
    }

    private static FamilyMemberController CreateController(global::HomeTask.HomeTask.Core.Interfaces.IFamilyMemberRepository repository)
    {
        return new FamilyMemberController(CreateService(repository), NullLogger<FamilyMemberController>.Instance);
    }
}
