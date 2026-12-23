using HomeTask.Core.Domain.Entities;
using HomeTask.Core.Models.Responses;
using HomeTask.HomeTask.Core.Interfaces;
using HomeTask.HomeTask.Core.Services;
using HomeTask.Core.Services;
using HomeTask.Tests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace HomeTask.Tests.Core;

public class ServiceFailurePathTests
{
    [Fact]
    public async Task TaskService_GetAllAsyncRethrowsRepositoryFailure()
    {
        var service = CreateTaskService("GetAllAsync");

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetAllAsync());
    }

    [Fact]
    public async Task TaskService_GetPagedAsyncRethrowsRepositoryFailure()
    {
        var service = CreateTaskService("GetPagedAsync");

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.GetPagedAsync(1, 10, "NameTask", "asc", null));
    }

    [Fact]
    public async Task TaskService_GetByIdAsyncRethrowsRepositoryFailure()
    {
        var service = CreateTaskService("GetByIdAsync");

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetByIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task TaskService_AddAsyncRethrowsRepositoryFailure()
    {
        var service = CreateTaskService("AddAsync");

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.AddAsync(new TaskList("Tarefa", null)));
    }

    [Fact]
    public async Task TaskService_UpdateAsyncRethrowsRepositoryFailure()
    {
        var service = CreateTaskService("UpdateAsync");

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.UpdateAsync(new TaskList("Tarefa", null)));
    }

    [Fact]
    public async Task TaskAssignmentService_UpdateWithCompletionStateRethrowsRepositoryFailure()
    {
        var (service, _, member, assignment) = CreateTaskAssignmentService("UpdateAsync");

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.UpdateAsync(assignment.Id, assignment.TaskListId, member.Id, markCompleted: true));
    }

    [Fact]
    public async Task TaskService_DeleteAsyncRethrowsRepositoryFailure()
    {
        var service = CreateTaskService("DeleteAsync");

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.DeleteAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task TaskAssignmentService_GetAllAsyncRethrowsRepositoryFailure()
    {
        var (service, _, _, _) = CreateTaskAssignmentService("GetAllAsync");

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetAllAsync());
    }

    [Fact]
    public async Task TaskAssignmentService_GetByIdAsyncRethrowsRepositoryFailure()
    {
        var (service, _, _, _) = CreateTaskAssignmentService("GetByIdAsync");

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetByIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task TaskAssignmentService_GetByTaskIdAsyncRethrowsRepositoryFailure()
    {
        var (service, task, _, _) = CreateTaskAssignmentService("GetByTaskIdAsync");

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetByTaskIdAsync(task.Id));
    }

    [Fact]
    public async Task TaskAssignmentService_GetByFamilyMemberIdAsyncRethrowsRepositoryFailure()
    {
        var (service, _, member, _) = CreateTaskAssignmentService("GetByFamilyMemberIdAsync");

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetByFamilyMemberIdAsync(member.Id));
    }

    [Fact]
    public async Task TaskAssignmentService_GetPagedAsyncRethrowsRepositoryFailure()
    {
        var (service, _, _, _) = CreateTaskAssignmentService("GetPagedAsync");

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.GetPagedAsync(1, 10, null, "TaskName", "asc"));
    }

    [Fact]
    public async Task TaskAssignmentService_GetAllForExportAsyncRethrowsRepositoryFailure()
    {
        var (service, _, _, _) = CreateTaskAssignmentService("GetAllForExportAsync");

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.GetAllForExportAsync(null, "TaskName", "asc"));
    }

    [Theory]
    [InlineData(0, 10, "TaskName", "asc")]
    [InlineData(1, 0, "TaskName", "asc")]
    [InlineData(1, 101, "TaskName", "asc")]
    [InlineData(1, 10, "Unknown", "asc")]
    [InlineData(1, 10, "TaskName", "sideways")]
    public async Task TaskAssignmentService_GetPagedAsyncRejectsInvalidParameters(
        int page,
        int pageSize,
        string sortBy,
        string sortDirection)
    {
        var (service, _, _, _) = CreateTaskAssignmentService("unused");

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.GetPagedAsync(page, pageSize, sortBy, sortDirection, null));
    }

    [Theory]
    [InlineData("Unknown", "asc")]
    [InlineData("TaskName", "sideways")]
    public async Task TaskAssignmentService_GetAllForExportAsyncRejectsInvalidParameters(
        string sortBy,
        string sortDirection)
    {
        var (service, _, _, _) = CreateTaskAssignmentService("unused");

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.GetAllForExportAsync(null, sortBy, sortDirection));
    }

    [Fact]
    public async Task TaskAssignmentService_AddAsyncRethrowsRepositoryFailure()
    {
        var (service, _, _, assignment) = CreateTaskAssignmentService("AddAsync");

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.AddAsync(assignment));
    }

    [Fact]
    public async Task TaskAssignmentService_UpdateAsyncRethrowsRepositoryFailure()
    {
        var (service, _, _, assignment) = CreateTaskAssignmentService("UpdateAsync");

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.UpdateAsync(assignment));
    }

    [Fact]
    public async Task TaskAssignmentService_DeleteAsyncRethrowsRepositoryFailure()
    {
        var (service, _, _, assignment) = CreateTaskAssignmentService("DeleteAsync");

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.DeleteAsync(assignment.Id));
    }

    [Fact]
    public async Task FamilyMemberService_AddAsyncRethrowsRepositoryFailure()
    {
        var service = CreateFamilyMemberService("AddAsync");

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.AddAsync(new FamilyMember("Ana", "ana@example.com", "5511999990001")));
    }

    [Fact]
    public async Task FamilyMemberService_UpdateAsyncRethrowsRepositoryFailure()
    {
        var service = CreateFamilyMemberService("UpdateAsync");

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.UpdateAsync(new FamilyMember("Ana", "ana@example.com", "5511999990001")));
    }

    [Fact]
    public async Task FamilyMemberService_WhatsappLookupFailureIsRethrown()
    {
        var service = CreateFamilyMemberService("GetByWhatsappAsync");

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.AddAsync(new FamilyMember("Ana", "ana@example.com", "5511999990001")));
    }

    private static TaskService CreateTaskService(string failureMethod)
    {
        return new TaskService(
            new FaultingTaskRepository(failureMethod),
            NullLogger<TaskService>.Instance);
    }

    private static (TaskAssignmentService Service, TaskList Task, FamilyMember Member, TaskAssignment Assignment)
        CreateTaskAssignmentService(string failureMethod)
    {
        var task = new TaskList("Tarefa", null);
        var member = new FamilyMember("Ana", "ana@example.com", "5511999990001");
        var assignment = new TaskAssignment(
            task.Id,
            member.Id,
            DateOnly.FromDateTime(DateTime.Today).AddDays(1));
        var taskRepository = new InMemoryTaskRepository();
        var memberRepository = new InMemoryFamilyMemberRepository();
        taskRepository.Tasks.Add(task);
        memberRepository.Members.Add(member);
        var assignmentRepository = new FaultingTaskAssignmentRepository(failureMethod, assignment);
        var service = new TaskAssignmentService(
            assignmentRepository,
            taskRepository,
            memberRepository,
            NullLogger<TaskAssignmentService>.Instance);
        return (service, task, member, assignment);
    }

    private static FamilyMemberService CreateFamilyMemberService(string failureMethod)
    {
        return new FamilyMemberService(
            new FaultingFamilyMemberRepository(failureMethod),
            NullLogger<FamilyMemberService>.Instance);
    }

    private sealed class FaultingTaskRepository(string failureMethod) : ITaskRepository
    {
        private readonly TaskList _task = new("Existing", null);

        public Task<IEnumerable<TaskList>> GetAllAsync() =>
            ResultOrFailure<IEnumerable<TaskList>>("GetAllAsync", [_task]);

        public Task<(IEnumerable<TaskList> Data, int TotalRecords)> GetPagedAsync(
            int page,
            int pageSize,
            string sortBy,
            string sortDirection,
            string? filter) =>
            ResultOrFailure<(IEnumerable<TaskList>, int)>("GetPagedAsync", ([_task], 1));

        public Task<TaskList?> GetByIdAsync(Guid id) =>
            ResultOrFailure<TaskList?>("GetByIdAsync", _task);

        public Task AddAsync(TaskList task) => FailureOrCompleted("AddAsync");

        public Task UpdateAsync(TaskList task) => FailureOrCompleted("UpdateAsync");

        public Task DeleteAsync(Guid id) => FailureOrCompleted("DeleteAsync");

        public Task<bool> HasAssignmentsAsync(Guid taskId) =>
            ResultOrFailure("HasAssignmentsAsync", false);

        private Task<T> ResultOrFailure<T>(string operation, T result)
        {
            return operation == failureMethod
                ? Task.FromException<T>(CreateFailure(operation))
                : Task.FromResult(result);
        }

        private Task FailureOrCompleted(string operation)
        {
            return operation == failureMethod
                ? Task.FromException(CreateFailure(operation))
                : Task.CompletedTask;
        }
    }

    private sealed class FaultingTaskAssignmentRepository(
        string failureMethod,
        TaskAssignment existingAssignment) : ITaskAssignmentRepository
    {
        public Task<IEnumerable<TaskAssignment>> GetAllAsync() =>
            ResultOrFailure<IEnumerable<TaskAssignment>>("GetAllAsync", [existingAssignment]);

        public Task<TaskAssignment?> GetByIdAsync(Guid id) =>
            ResultOrFailure<TaskAssignment?>("GetByIdAsync", existingAssignment);

        public Task<IEnumerable<TaskAssignment>> GetByTaskIdAsync(Guid taskId) =>
            ResultOrFailure<IEnumerable<TaskAssignment>>("GetByTaskIdAsync", [existingAssignment]);

        public Task<IEnumerable<TaskAssignment>> GetByFamilyMemberIdAsync(Guid familyMemberId) =>
            ResultOrFailure<IEnumerable<TaskAssignment>>("GetByFamilyMemberIdAsync", [existingAssignment]);

        public Task AddAsync(TaskAssignment assignment) => FailureOrCompleted("AddAsync");

        public Task UpdateAsync(TaskAssignment assignment) => FailureOrCompleted("UpdateAsync");

        public Task DeleteAsync(Guid id) => FailureOrCompleted("DeleteAsync");

        public Task<(IEnumerable<TaskAssignmentPagedItem> Data, int TotalRecords)> GetPagedAsync(
            int page,
            int pageSize,
            string sortBy,
            string sortDirection,
            string? filter)
        {
            return ResultOrFailure<(IEnumerable<TaskAssignmentPagedItem>, int)>("GetPagedAsync", ([], 0));
        }

        public Task<IEnumerable<TaskAssignmentPagedItem>> GetAllForExportAsync(
            string sortBy,
            string sortDirection,
            string? filter) =>
            ResultOrFailure<IEnumerable<TaskAssignmentPagedItem>>("GetAllForExportAsync", []);

        private Task<T> ResultOrFailure<T>(string operation, T result)
        {
            return operation == failureMethod
                ? Task.FromException<T>(CreateFailure(operation))
                : Task.FromResult(result);
        }

        private Task FailureOrCompleted(string operation)
        {
            return operation == failureMethod
                ? Task.FromException(CreateFailure(operation))
                : Task.CompletedTask;
        }
    }

    private sealed class FaultingFamilyMemberRepository(string failureMethod) : IFamilyMemberRepository
    {
        public Task<IEnumerable<FamilyMember>> GetAllAsync() =>
            ResultOrFailure<IEnumerable<FamilyMember>>("GetAllAsync", []);

        public Task<FamilyMember?> GetByIdAsync(Guid id) =>
            ResultOrFailure<FamilyMember?>("GetByIdAsync", null);

        public Task<FamilyMember?> GetByNameAsync(string name) =>
            ResultOrFailure<FamilyMember?>("GetByNameAsync", null);

        public Task<FamilyMember?> GetByEmailAsync(string email) =>
            ResultOrFailure<FamilyMember?>("GetByEmailAsync", null);

        public Task<FamilyMember?> GetByWhatsappAsync(string whatsapp) =>
            ResultOrFailure<FamilyMember?>("GetByWhatsappAsync", null);

        public Task AddAsync(FamilyMember familyMember) => FailureOrCompleted("AddAsync");

        public Task UpdateAsync(FamilyMember familyMember) => FailureOrCompleted("UpdateAsync");

        public Task DeleteAsync(Guid id) => FailureOrCompleted("DeleteAsync");

        public Task<(IEnumerable<FamilyMember> Data, int TotalRecords)> GetPagedAsync(
            int page,
            int pageSize,
            string sortBy,
            string sortDirection,
            string? filter)
        {
            return ResultOrFailure<(IEnumerable<FamilyMember>, int)>("GetPagedAsync", ([], 0));
        }

        private Task<T> ResultOrFailure<T>(string operation, T result)
        {
            return operation == failureMethod
                ? Task.FromException<T>(CreateFailure(operation))
                : Task.FromResult(result);
        }

        private Task FailureOrCompleted(string operation)
        {
            return operation == failureMethod
                ? Task.FromException(CreateFailure(operation))
                : Task.CompletedTask;
        }
    }

    private static InvalidOperationException CreateFailure(string operation)
    {
        return new InvalidOperationException($"Repository failure in {operation}");
    }
}
