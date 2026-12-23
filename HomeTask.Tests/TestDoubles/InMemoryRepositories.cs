using HomeTask.Core.Domain.Entities;
using HomeTask.Core.Models.Responses;
using HomeTask.HomeTask.Core.Interfaces;

namespace HomeTask.Tests.TestDoubles;

internal sealed class InMemoryFamilyMemberRepository : IFamilyMemberRepository
{
    public List<FamilyMember> Members { get; } = [];

    public Task<IEnumerable<FamilyMember>> GetAllAsync() => Task.FromResult<IEnumerable<FamilyMember>>(Members.ToList());

    public Task<(IEnumerable<FamilyMember> Data, int TotalRecords)> GetPagedAsync(
        int page,
        int pageSize,
        string sortBy,
        string sortDirection,
        string? filter)
    {
        IEnumerable<FamilyMember> members = Members;

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var nameFilter = filter.Trim();
            members = members.Where(member => member.Name.Contains(nameFilter, StringComparison.OrdinalIgnoreCase));
        }

        var descending = sortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase);
        var orderedMembers = sortBy.ToLowerInvariant() switch
        {
            "name" => descending ? members.OrderByDescending(member => member.Name) : members.OrderBy(member => member.Name),
            "email" => descending ? members.OrderByDescending(member => member.Email) : members.OrderBy(member => member.Email),
            "whatsapp" => descending ? members.OrderByDescending(member => member.Whatsapp) : members.OrderBy(member => member.Whatsapp),
            "createdat" => descending ? members.OrderByDescending(member => member.CreatedAt) : members.OrderBy(member => member.CreatedAt),
            "isactive" => descending ? members.OrderByDescending(member => member.IsActive) : members.OrderBy(member => member.IsActive),
            _ => members.OrderBy(member => member.Name)
        };

        var totalRecords = orderedMembers.Count();
        var data = orderedMembers.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return Task.FromResult<(IEnumerable<FamilyMember> Data, int TotalRecords)>((data, totalRecords));
    }

    public Task<FamilyMember?> GetByIdAsync(Guid id) => Task.FromResult(Members.FirstOrDefault(member => member.Id == id));

    public Task<FamilyMember?> GetByNameAsync(string name)
    {
        var normalizedName = name.Trim();
        return Task.FromResult(Members.FirstOrDefault(member =>
            string.Equals(member.Name.Trim(), normalizedName, StringComparison.OrdinalIgnoreCase)));
    }

    public Task<FamilyMember?> GetByEmailAsync(string email) => Task.FromResult(Members.FirstOrDefault(member => member.Email == email));

    public Task<FamilyMember?> GetByWhatsappAsync(string whatsapp) => Task.FromResult(Members.FirstOrDefault(member => member.Whatsapp == whatsapp));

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
    public Exception? GetPagedException { get; set; }
    public bool HasAssignments { get; set; }

    public Task<IEnumerable<TaskList>> GetAllAsync() => Task.FromResult<IEnumerable<TaskList>>(Tasks.ToList());

    public Task<(IEnumerable<TaskList> Data, int TotalRecords)> GetPagedAsync(
        int page,
        int pageSize,
        string sortBy,
        string sortDirection,
        string? filter)
    {
        if (GetPagedException is not null)
        {
            throw GetPagedException;
        }

        IEnumerable<TaskList> tasks = Tasks;

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var search = filter.Trim();
            tasks = tasks.Where(task => task.NameTask.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        var descending = sortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase);
        var orderedTasks = sortBy.ToLowerInvariant() switch
        {
            "nametask" => descending ? tasks.OrderByDescending(task => task.NameTask) : tasks.OrderBy(task => task.NameTask),
            "description" => descending ? tasks.OrderByDescending(task => task.Description) : tasks.OrderBy(task => task.Description),
            "createdat" => descending ? tasks.OrderByDescending(task => task.CreatedAt) : tasks.OrderBy(task => task.CreatedAt),
            "isactive" => descending ? tasks.OrderByDescending(task => task.IsActive) : tasks.OrderBy(task => task.IsActive),
            _ => tasks.OrderBy(task => task.NameTask)
        };

        var totalRecords = orderedTasks.Count();
        var data = orderedTasks.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return Task.FromResult<(IEnumerable<TaskList> Data, int TotalRecords)>((data, totalRecords));
    }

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

    public Task<bool> HasAssignmentsAsync(Guid taskId) => Task.FromResult(HasAssignments);
}

internal sealed class InMemoryTaskAssignmentRepository : ITaskAssignmentRepository
{
    private readonly InMemoryTaskRepository? _taskRepository;
    private readonly InMemoryFamilyMemberRepository? _familyMemberRepository;

    public InMemoryTaskAssignmentRepository(
        InMemoryTaskRepository? taskRepository = null,
        InMemoryFamilyMemberRepository? familyMemberRepository = null)
    {
        _taskRepository = taskRepository;
        _familyMemberRepository = familyMemberRepository;
    }

    public List<TaskAssignment> Assignments { get; } = [];
    public Exception? GetAllForExportException { get; set; }

    public Task<IEnumerable<TaskAssignment>> GetAllAsync() => Task.FromResult<IEnumerable<TaskAssignment>>(Assignments.ToList());

    public Task<(IEnumerable<TaskAssignmentPagedItem> Data, int TotalRecords)> GetPagedAsync(
        int page,
        int pageSize,
        string sortBy,
        string sortDirection,
        string? filter)
    {
        var tasks = _taskRepository?.Tasks ?? [];
        var familyMembers = _familyMemberRepository?.Members ?? [];
        IEnumerable<TaskAssignmentPagedItem> items =
            from assignment in Assignments
            join task in tasks on assignment.TaskListId equals task.Id
            join member in familyMembers on assignment.FamilyMemberId equals member.Id
            select new TaskAssignmentPagedItem
            {
                Id = assignment.Id,
                TaskListId = assignment.TaskListId,
                FamilyMemberId = assignment.FamilyMemberId,
                AssignedAt = assignment.AssignedAt,
                DueDate = assignment.DueDate,
                Status = assignment.Status,
                CompletedAt = assignment.CompletedAt,
                TaskName = task.NameTask,
                TaskDescription = task.Description,
                FamilyMemberName = member.Name,
                FamilyMemberWhatsapp = member.Whatsapp
            };

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var search = filter.Trim();
            items = items.Where(item =>
                (item.TaskName?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (item.FamilyMemberName?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        var totalRecords = items.Count();
        var descending = sortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase);
        var orderedItems = sortBy.ToLowerInvariant() switch
        {
            "taskname" => descending ? items.OrderByDescending(item => item.TaskName) : items.OrderBy(item => item.TaskName),
            "familymembername" => descending ? items.OrderByDescending(item => item.FamilyMemberName) : items.OrderBy(item => item.FamilyMemberName),
            "assignedat" => descending ? items.OrderByDescending(item => item.AssignedAt) : items.OrderBy(item => item.AssignedAt),
            "duedate" => descending ? items.OrderByDescending(item => item.DueDate) : items.OrderBy(item => item.DueDate),
            "status" => descending ? items.OrderByDescending(item => item.Status) : items.OrderBy(item => item.Status),
            "completedat" => descending ? items.OrderByDescending(item => item.CompletedAt) : items.OrderBy(item => item.CompletedAt),
            _ => items.OrderBy(item => item.TaskName)
        };

        var data = orderedItems
            .ThenBy(item => item.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return Task.FromResult<(IEnumerable<TaskAssignmentPagedItem> Data, int TotalRecords)>((data, totalRecords));
    }

    public Task<IEnumerable<TaskAssignmentPagedItem>> GetAllForExportAsync(
        string sortBy,
        string sortDirection,
        string? filter)
    {
        if (GetAllForExportException is not null)
        {
            throw GetAllForExportException;
        }

        var tasks = _taskRepository?.Tasks ?? [];
        var familyMembers = _familyMemberRepository?.Members ?? [];
        IEnumerable<TaskAssignmentPagedItem> items =
            from assignment in Assignments
            join task in tasks on assignment.TaskListId equals task.Id
            join member in familyMembers on assignment.FamilyMemberId equals member.Id
            select new TaskAssignmentPagedItem
            {
                Id = assignment.Id,
                TaskListId = assignment.TaskListId,
                FamilyMemberId = assignment.FamilyMemberId,
                AssignedAt = assignment.AssignedAt,
                DueDate = assignment.DueDate,
                Status = assignment.Status,
                CompletedAt = assignment.CompletedAt,
                TaskName = task.NameTask,
                TaskDescription = task.Description,
                FamilyMemberName = member.Name,
                FamilyMemberWhatsapp = member.Whatsapp
            };

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var search = filter.Trim();
            items = items.Where(item =>
                (item.TaskName?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (item.FamilyMemberName?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        var descending = sortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase);
        var orderedItems = sortBy.ToLowerInvariant() switch
        {
            "taskname" => descending ? items.OrderByDescending(item => item.TaskName) : items.OrderBy(item => item.TaskName),
            "familymembername" => descending ? items.OrderByDescending(item => item.FamilyMemberName) : items.OrderBy(item => item.FamilyMemberName),
            "assignedat" => descending ? items.OrderByDescending(item => item.AssignedAt) : items.OrderBy(item => item.AssignedAt),
            "duedate" => descending ? items.OrderByDescending(item => item.DueDate) : items.OrderBy(item => item.DueDate),
            "status" => descending ? items.OrderByDescending(item => item.Status) : items.OrderBy(item => item.Status),
            "completedat" => descending ? items.OrderByDescending(item => item.CompletedAt) : items.OrderBy(item => item.CompletedAt),
            _ => items.OrderBy(item => item.TaskName)
        };

        var data = orderedItems.ThenBy(item => item.Id).ToList();
        return Task.FromResult<IEnumerable<TaskAssignmentPagedItem>>(data);
    }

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
