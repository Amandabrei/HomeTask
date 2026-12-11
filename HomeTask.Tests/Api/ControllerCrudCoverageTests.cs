using HomeTask.Api.Controllers;
using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Api.Controllers;
using HomeTask.HomeTask.Api.DTOs.Requests;
using HomeTask.HomeTask.Core.Enums;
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
    private TaskListController CreateController() => new(new TaskService(_repository, NullLogger<TaskService>.Instance));

    [Fact]
    public async Task GetAll_ReturnsMappedTasks()
    {
        _repository.Tasks.Add(new TaskList("Lavar louça", null, DateTime.UtcNow.AddDays(1)));

        var result = Assert.IsType<OkObjectResult>(await CreateController().GetAll());
        var response = Assert.IsAssignableFrom<IEnumerable<global::HomeTask.HomeTask.Api.DTOs.Responses.TaskListResponse>>(result.Value);
        Assert.Equal("Lavar louça", Assert.Single(response).NameTask);
    }

    [Fact]
    public async Task GetById_ExistingTask_ReturnsMappedTask()
    {
        var task = new TaskList("Lavar louça", null, DateTime.UtcNow.AddDays(1));
        _repository.Tasks.Add(task);

        var result = Assert.IsType<OkObjectResult>(await CreateController().GetById(task.Id));
        var response = Assert.IsType<global::HomeTask.HomeTask.Api.DTOs.Responses.TaskListResponse>(result.Value);
        Assert.Equal(task.Id, response.Id);
    }

    [Fact]
    public async Task Update_ExistingTask_ReturnsNoContentAndPersistsChanges()
    {
        var task = new TaskList("Lavar louça", null, DateTime.UtcNow.AddDays(1));
        _repository.Tasks.Add(task);

        var result = await CreateController().Update(task.Id, new TaskListUpdateRequest
        {
            NameTask = "Limpar cozinha",
            Description = "Depois do jantar",
            DueDate = DateTime.UtcNow.AddDays(2)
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
            NameTask = "Lavar louça",
            DueDate = DateTime.UtcNow.AddDays(1)
        });

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Create_PastDueDate_ReturnsBadRequest()
    {
        var result = await CreateController().Create(new TaskListCreateRequest
        {
            NameTask = "Lavar louça",
            DueDate = DateTime.UtcNow.AddDays(-1)
        });

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Empty(_repository.Tasks);
    }

    [Fact]
    public async Task Delete_ExistingTask_ReturnsNoContentAndRemovesTask()
    {
        var task = new TaskList("Lavar louça", null, DateTime.UtcNow.AddDays(1));
        _repository.Tasks.Add(task);

        var result = await CreateController().Delete(task.Id);

        Assert.IsType<NoContentResult>(result);
        Assert.Empty(_repository.Tasks);
    }
}

public class TaskAssignmentControllerCrudTests
{
    private readonly InMemoryTaskAssignmentRepository _assignmentRepository = new();
    private readonly InMemoryTaskRepository _taskRepository = new();
    private readonly InMemoryFamilyMemberRepository _memberRepository = new();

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
    public async Task GetByTaskId_MissingTask_ReturnsNotFound()
    {
        Assert.IsType<NotFoundObjectResult>(await CreateController().GetByTaskId(Guid.NewGuid()));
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
    public async Task GetByFamilyMemberId_MissingMember_ReturnsNotFound()
    {
        Assert.IsType<NotFoundObjectResult>(await CreateController().GetByFamilyMemberId(Guid.NewGuid()));
    }

    [Fact]
    public async Task Create_MissingTaskReference_ReturnsNotFound()
    {
        var result = await CreateController().Create(new TaskAssignmentCreateRequest
        {
            TaskListId = Guid.NewGuid(),
            FamilyMemberId = Guid.NewGuid()
        });

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Create_EmptyTaskId_ReturnsBadRequest()
    {
        var result = await CreateController().Create(new TaskAssignmentCreateRequest
        {
            TaskListId = Guid.Empty,
            FamilyMemberId = Guid.NewGuid()
        });

        Assert.IsType<BadRequestObjectResult>(result);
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
        var task = new TaskList("Lavar louça", null, DateTime.UtcNow.AddDays(1));
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var assignment = new TaskAssignment(task.Id, member.Id);
        _taskRepository.Tasks.Add(task);
        _memberRepository.Members.Add(member);
        _assignmentRepository.Assignments.Add(assignment);
        return assignment;
    }
}
