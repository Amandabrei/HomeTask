using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Core.Interfaces;

namespace HomeTask.Tests.TestDoubles;

internal sealed class InMemoryFamilyMemberRepository : IFamilyMemberRepository
{
    public List<FamilyMember> Members { get; } = [];

    public Task<IEnumerable<FamilyMember>> GetAllAsync() => Task.FromResult<IEnumerable<FamilyMember>>(Members.ToList());

    public Task<FamilyMember?> GetByIdAsync(Guid id) => Task.FromResult(Members.FirstOrDefault(member => member.Id == id));

    public Task<FamilyMember?> GetByEmailAsync(string email) => Task.FromResult(Members.FirstOrDefault(member => member.Email == email));

    public Task AddAsync(FamilyMember familyMember)
    {
        Members.Add(familyMember);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(FamilyMember familyMember)
    {
        var index = Members.FindIndex(member => member.Id == familyMember.Id);
        if (index >= 0)
        {
            Members[index] = familyMember;
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id)
    {
        Members.RemoveAll(member => member.Id == id);
        return Task.CompletedTask;
    }
}

internal sealed class InMemoryTaskRepository : ITaskRepository
{
    public List<TaskList> Tasks { get; } = [];

    public Task<IEnumerable<TaskList>> GetAllAsync() => Task.FromResult<IEnumerable<TaskList>>(Tasks.ToList());

    public Task<TaskList?> GetByIdAsync(Guid id) => Task.FromResult(Tasks.FirstOrDefault(task => task.Id == id));

    public Task AddAsync(TaskList task)
    {
        Tasks.Add(task);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(TaskList task)
    {
        var index = Tasks.FindIndex(existing => existing.Id == task.Id);
        if (index >= 0)
        {
            Tasks[index] = task;
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id)
    {
        Tasks.RemoveAll(task => task.Id == id);
        return Task.CompletedTask;
    }
}

internal sealed class InMemoryTaskAssignmentRepository : ITaskAssignmentRepository
{
    public List<TaskAssignment> Assignments { get; } = [];

    public Task<IEnumerable<TaskAssignment>> GetAllAsync() => Task.FromResult<IEnumerable<TaskAssignment>>(Assignments.ToList());

    public Task<TaskAssignment?> GetByIdAsync(Guid id) => Task.FromResult(Assignments.FirstOrDefault(assignment => assignment.Id == id));

    public Task<IEnumerable<TaskAssignment>> GetByTaskIdAsync(Guid taskId) => Task.FromResult<IEnumerable<TaskAssignment>>(Assignments.Where(assignment => assignment.TaskListId == taskId).ToList());

    public Task<IEnumerable<TaskAssignment>> GetByFamilyMemberIdAsync(Guid familyMemberId) => Task.FromResult<IEnumerable<TaskAssignment>>(Assignments.Where(assignment => assignment.FamilyMemberId == familyMemberId).ToList());

    public Task AddAsync(TaskAssignment assignment)
    {
        Assignments.Add(assignment);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(TaskAssignment assignment)
    {
        var index = Assignments.FindIndex(existing => existing.Id == assignment.Id);
        if (index >= 0)
        {
            Assignments[index] = assignment;
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id)
    {
        Assignments.RemoveAll(assignment => assignment.Id == id);
        return Task.CompletedTask;
    }
}
