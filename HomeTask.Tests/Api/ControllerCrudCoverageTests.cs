using HomeTask.Api.Controllers;
using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Api.Controllers;
using HomeTask.HomeTask.Api.DTOs.Requests;
using HomeTask.HomeTask.Core.Enums;
using HomeTask.Core.Services;
using HomeTask.HomeTask.Core.Services;
using HomeTask.Tests.TestDoubles;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace HomeTask.Tests.Api;

public class FamilyMemberControllerCrudTests
{
    private readonly InMemoryFamilyMemberRepository _repository = new();
    private FamilyMemberController CreateController() => new(
        new FamilyMemberService(_repository, NullLogger<FamilyMemberService>.Instance),
        NullLogger<FamilyMemberController>.Instance);

    [Fact]
    public async Task GetAll_ReturnsMappedMembers()
    {
        _repository.Members.Add(new FamilyMember("Ana", "ana@example.com", "5511999990001"));

        var result = Assert.IsType<OkObjectResult>(await CreateController().GetAll());
        var response = Assert.IsAssignableFrom<IEnumerable<global::HomeTask.HomeTask.Api.DTOs.Responses.FamilyMemberResponse>>(result.Value);
        Assert.Equal("Ana", Assert.Single(response).Name);
    }

    [Fact]
    public async Task GetById_ExistingMember_ReturnsMappedMember()
    {
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        _repository.Members.Add(member);

        var result = Assert.IsType<OkObjectResult>(await CreateController().GetById(member.Id));
        var response = Assert.IsType<global::HomeTask.HomeTask.Api.DTOs.Responses.FamilyMemberResponse>(result.Value);
        Assert.Equal(member.Id, response.Id);
    }

    [Fact]
    public async Task Update_ExistingMember_ReturnsNoContentAndPersistsChanges()
    {
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        _repository.Members.Add(member);

        var result = await CreateController().Update(member.Id, new FamilyMemberUpdateRequest { Name = "Ana Maria", Email = " ANA.MARIA@EXAMPLE.COM ", Whatsapp = "5511999990001" });

        Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Ana Maria", member.Name);
        Assert.Equal("ana.maria@example.com", member.Email);
    }

    [Fact]
    public async Task Update_MissingMember_ReturnsNotFound()
    {
        var result = await CreateController().Update(Guid.NewGuid(), new FamilyMemberUpdateRequest { Name = "Ana", Email = "ana@example.com", Whatsapp = "5511999990001" });

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_ExistingMember_ReturnsNoContentAndRemovesMember()
    {
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        _repository.Members.Add(member);

        var result = await CreateController().Delete(member.Id);

        Assert.IsType<NoContentResult>(result);
        Assert.Empty(_repository.Members);
    }
}

public class TaskListControllerCrudTests
{
    private readonly InMemoryTaskRepository _repository = new();
    private TaskListController CreateController() => new(
        new TaskService(_repository, NullLogger<TaskService>.Instance),
        NullLogger<TaskListController>.Instance);

    [Fact]
    public async Task GetAll_ReturnsMappedTasks()
    {
        _repository.Tasks.Add(new TaskList("Lavar louça", "Após o jantar"));

        var result = Assert.IsType<OkObjectResult>(await CreateController().GetAll());
        var response = Assert.IsAssignableFrom<IEnumerable<global::HomeTask.HomeTask.Api.DTOs.Responses.TaskListResponse>>(result.Value);
        var taskResponse = Assert.Single(response);
        Assert.Equal("Lavar louça", taskResponse.NameTask);
        Assert.Equal("Após o jantar", taskResponse.Description);
        Assert.True(taskResponse.IsActive);
    }

    [Fact]
    public async Task GetById_ExistingTask_ReturnsMappedTask()
    {
        var task = new TaskList("Lavar louça", "Após o jantar");
        _repository.Tasks.Add(task);

        var result = Assert.IsType<OkObjectResult>(await CreateController().GetById(task.Id));
        var response = Assert.IsType<global::HomeTask.HomeTask.Api.DTOs.Responses.TaskListResponse>(result.Value);
        Assert.Equal(task.Id, response.Id);
        Assert.Equal(task.NameTask, response.NameTask);
        Assert.Equal(task.Description, response.Description);
    }

    [Fact]
    public async Task Update_ExistingTask_ReturnsNoContentAndPersistsChanges()
    {
        var task = new TaskList("Lavar louça", null);
        _repository.Tasks.Add(task);

        var result = await CreateController().Update(task.Id, new TaskListUpdateRequest
        {
            NameTask = "Limpar cozinha",
            Description = "Depois do jantar"
        });

        Assert.IsType<NoContentResult>(result);
        Assert.Equal("Limpar cozinha", task.NameTask);
        Assert.Equal("Depois do jantar", task.Description);
    }

    [Fact]
    public async Task Update_MissingTask_ReturnsNotFound()
    {
        var result = await CreateController().Update(Guid.NewGuid(), new TaskListUpdateRequest
        {
            NameTask = "Lavar louça"
        });

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Create_EmptyName_ReturnsBadRequest()
    {
        var result = await CreateController().Create(new TaskListCreateRequest
        {
            NameTask = " "
        });

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Empty(_repository.Tasks);
    }

    [Fact]
    public async Task GetPaged_ReturnsMappedPageAndPaginationMetadata()
    {
        var alpha = new TaskList("Alpha", "Primeira");
        var beta = new TaskList("Beta", "Segunda");
        var gamma = new TaskList("Gamma", "Terceira");
        _repository.Tasks.AddRange([alpha, beta, gamma]);

        var result = Assert.IsType<OkObjectResult>(await CreateController().GetPaged(2, 1, "NameTask", "desc", null));
        var response = Assert.IsType<global::HomeTask.Core.Models.Responses.PagedResponse<global::HomeTask.HomeTask.Api.DTOs.Responses.TaskListResponse>>(result.Value);
        var task = Assert.Single(response.Data);

        Assert.Equal(2, response.Page);
        Assert.Equal(1, response.PageSize);
        Assert.Equal(3, response.TotalRecords);
        Assert.Equal(3, response.TotalPages);
        Assert.Equal(beta.Id, task.Id);
        Assert.Equal(beta.NameTask, task.NameTask);
    }

    [Theory]
    [InlineData(0, 10, "NameTask", "asc")]
    [InlineData(1, 0, "NameTask", "asc")]
    [InlineData(1, 101, "NameTask", "asc")]
    [InlineData(1, 10, "Unknown", "asc")]
    [InlineData(1, 10, "NameTask", "sideways")]
    public async Task GetPaged_InvalidParameters_ReturnsBadRequest(
        int page,
        int pageSize,
        string sortBy,
        string sortDirection)
    {
        var result = Assert.IsType<BadRequestObjectResult>(
            await CreateController().GetPaged(page, pageSize, sortBy, sortDirection));
        var problem = Assert.IsType<ProblemDetails>(result.Value);

        Assert.Equal(400, problem.Status);
        Assert.Equal("Parâmetros inválidos", problem.Title);
    }

    [Fact]
    public async Task GetPaged_UnexpectedRepositoryFailureIsRethrown()
    {
        _repository.GetPagedException = new InvalidOperationException("Repository failure");

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateController().GetPaged());

        Assert.Equal("Repository failure", exception.Message);
    }

    [Fact]
    public async Task Delete_ExistingTask_ReturnsNoContentAndRemovesTask()
    {
        var task = new TaskList("Lavar louça", null);
        _repository.Tasks.Add(task);

        var result = await CreateController().Delete(task.Id);

        Assert.IsType<NoContentResult>(result);
        Assert.Empty(_repository.Tasks);
    }
}

public class TaskAssignmentControllerCrudTests
{
    private readonly InMemoryTaskRepository _taskRepository = new();
    private readonly InMemoryFamilyMemberRepository _memberRepository = new();
    private readonly InMemoryTaskAssignmentRepository _assignmentRepository;

    public TaskAssignmentControllerCrudTests()
    {
        _assignmentRepository = new(_taskRepository, _memberRepository);
    }

    private TaskAssignmentController CreateController() => new(
        new TaskAssignmentService(
            _assignmentRepository,
            _taskRepository,
            _memberRepository,
            NullLogger<TaskAssignmentService>.Instance),
        NullLogger<TaskAssignmentController>.Instance);

    [Fact]
    public async Task GetAll_ReturnsMappedAssignments()
    {
        var assignment = AddValidAssignment();

        var result = Assert.IsType<OkObjectResult>(await CreateController().GetAll());
        var response = Assert.IsAssignableFrom<IEnumerable<global::HomeTask.HomeTask.Api.DTOs.Responses.TaskAssignmentResponse>>(result.Value);
        Assert.Equal(assignment.Id, Assert.Single(response).Id);
    }

    [Fact]
    public async Task GetById_ExistingAssignment_ReturnsMappedAssignment()
    {
        var assignment = AddValidAssignment();

        var result = Assert.IsType<OkObjectResult>(await CreateController().GetById(assignment.Id));
        var response = Assert.IsType<global::HomeTask.HomeTask.Api.DTOs.Responses.TaskAssignmentResponse>(result.Value);
        Assert.Equal(assignment.Id, response.Id);
    }

    [Fact]
    public async Task GetById_MissingAssignment_ReturnsNotFound()
    {
        Assert.IsType<NotFoundObjectResult>(await CreateController().GetById(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetByTaskId_ExistingTask_ReturnsAssignments()
    {
        var assignment = AddValidAssignment();

        var result = Assert.IsType<OkObjectResult>(await CreateController().GetByTaskId(assignment.TaskListId));
        var response = Assert.IsAssignableFrom<IEnumerable<global::HomeTask.HomeTask.Api.DTOs.Responses.TaskAssignmentResponse>>(result.Value);
        Assert.Equal(assignment.Id, Assert.Single(response).Id);
    }

    [Fact]
    public async Task GetByTaskIdAndMemberId_EmptyIdsReturnBadRequest()
    {
        var controller = CreateController();

        Assert.IsType<BadRequestObjectResult>(await controller.GetByTaskId(Guid.Empty));
        Assert.IsType<BadRequestObjectResult>(await controller.GetByFamilyMemberId(Guid.Empty));
    }

    [Fact]
    public async Task GetByTaskId_UnknownTaskReturnsEmptyAssignments()
    {
        var result = Assert.IsType<OkObjectResult>(await CreateController().GetByTaskId(Guid.NewGuid()));
        var response = Assert.IsAssignableFrom<IEnumerable<global::HomeTask.HomeTask.Api.DTOs.Responses.TaskAssignmentResponse>>(result.Value);
        Assert.Empty(response);
    }

    [Fact]
    public async Task GetByFamilyMemberId_ExistingMember_ReturnsAssignments()
    {
        var assignment = AddValidAssignment();

        var result = Assert.IsType<OkObjectResult>(await CreateController().GetByFamilyMemberId(assignment.FamilyMemberId));
        var response = Assert.IsAssignableFrom<IEnumerable<global::HomeTask.HomeTask.Api.DTOs.Responses.TaskAssignmentResponse>>(result.Value);
        Assert.Equal(assignment.Id, Assert.Single(response).Id);
    }

    [Fact]
    public async Task GetByFamilyMemberId_UnknownMemberReturnsEmptyAssignments()
    {
        var result = Assert.IsType<OkObjectResult>(await CreateController().GetByFamilyMemberId(Guid.NewGuid()));
        var response = Assert.IsAssignableFrom<IEnumerable<global::HomeTask.HomeTask.Api.DTOs.Responses.TaskAssignmentResponse>>(result.Value);
        Assert.Empty(response);
    }

    [Fact]
    public async Task Create_MissingTaskReference_ReturnsNotFound()
    {
        var result = await CreateController().Create(new TaskAssignmentCreateRequest
        {
            TaskListId = Guid.NewGuid(),
            FamilyMemberId = Guid.NewGuid(),
            DueDate = DateOnly.FromDateTime(DateTime.Today).AddDays(1)
        });

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Create_EmptyTaskId_ReturnsBadRequest()
    {
        var result = await CreateController().Create(new TaskAssignmentCreateRequest
        {
            TaskListId = Guid.Empty,
            FamilyMemberId = Guid.NewGuid(),
            DueDate = DateOnly.FromDateTime(DateTime.Today).AddDays(1)
        });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Create_InactiveTaskReturnsConflict()
    {
        var task = new TaskList("Inactive", null) { IsActive = false };
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        _taskRepository.Tasks.Add(task);
        _memberRepository.Members.Add(member);

        var result = Assert.IsType<ConflictObjectResult>(await CreateController().Create(new TaskAssignmentCreateRequest
        {
            TaskListId = task.Id,
            FamilyMemberId = member.Id,
            DueDate = DateOnly.FromDateTime(DateTime.Today).AddDays(1)
        }));
        var problem = Assert.IsType<ProblemDetails>(result.Value);

        Assert.Equal(409, problem.Status);
        Assert.Empty(_assignmentRepository.Assignments);
    }

    [Fact]
    public async Task GetAllForExport_ReturnsAllProjectedAssignments()
    {
        var assignment = AddValidAssignment();

        var result = Assert.IsType<OkObjectResult>(await CreateController().GetAllForExport());
        var exported = Assert.IsAssignableFrom<IEnumerable<global::HomeTask.Core.Models.Responses.TaskAssignmentPagedItem>>(result.Value);
        var item = Assert.Single(exported);

        Assert.Equal(assignment.Id, item.Id);
        Assert.Equal("Lavar louça", item.TaskName);
        Assert.Equal("Ana", item.FamilyMemberName);
        Assert.Equal(assignment.DueDate, item.DueDate);
        Assert.Equal(assignment.Status, item.Status);
    }

    [Theory]
    [InlineData("Unknown", "asc")]
    [InlineData("TaskName", "sideways")]
    public async Task GetAllForExport_InvalidParameters_ReturnsBadRequest(string sortBy, string sortDirection)
    {
        var result = Assert.IsType<BadRequestObjectResult>(
            await CreateController().GetAllForExport(sortBy, sortDirection));
        var problem = Assert.IsType<ProblemDetails>(result.Value);

        Assert.Equal(400, problem.Status);
        Assert.Equal("Parâmetros inválidos", problem.Title);
    }

    [Fact]
    public async Task GetAllForExport_UnexpectedRepositoryFailureIsRethrown()
    {
        _assignmentRepository.GetAllForExportException = new InvalidOperationException("Export failure");

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateController().GetAllForExport());

        Assert.Equal("Export failure", exception.Message);
    }

    [Fact]
    public async Task Delete_ExistingAssignment_ReturnsNoContentAndRemovesAssignment()
    {
        var assignment = AddValidAssignment();

        var result = await CreateController().Delete(assignment.Id);

        Assert.IsType<NoContentResult>(result);
        Assert.Empty(_assignmentRepository.Assignments);
    }

    [Fact]
    public async Task Delete_MissingAssignment_ReturnsNotFound()
    {
        Assert.IsType<NotFoundObjectResult>(await CreateController().Delete(Guid.NewGuid()));
    }

    private TaskAssignment AddValidAssignment()
    {
        var task = new TaskList("Lavar louça", null);
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var assignment = new TaskAssignment(task.Id, member.Id, DateOnly.FromDateTime(DateTime.Today).AddDays(1));
        _taskRepository.Tasks.Add(task);
        _memberRepository.Members.Add(member);
        _assignmentRepository.Assignments.Add(assignment);
        return assignment;
    }
}
