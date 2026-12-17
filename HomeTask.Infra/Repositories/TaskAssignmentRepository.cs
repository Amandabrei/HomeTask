using HomeTask.Core.Domain.Entities;
using HomeTask.Core.Models.Responses;
using HomeTask.HomeTask.Core.Interfaces;
using HomeTask.HomeTask.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace HomeTask.HomeTask.Infra.Repositories
{
    public class TaskAssignmentRepository : ITaskAssignmentRepository
    {
        private readonly HomeTaskDbContext _context;

        public TaskAssignmentRepository(HomeTaskDbContext context)
        {
            _context = context;
        }

        public async Task<(IEnumerable<TaskAssignmentPagedItem> Data, int TotalRecords)>
            GetPagedAsync(
                int page,
                int pageSize,
                string sortBy,
                string sortDirection,
                string? filter)
                {
                var query =
                    from assignment in _context.TaskAssignments.AsNoTracking()
                    join task in _context.Tasks.AsNoTracking()
                        on assignment.TaskListId equals task.Id
                    join member in _context.FamilyMembers.AsNoTracking()
                        on assignment.FamilyMemberId equals member.Id
                    select new TaskAssignmentPagedItem
                {
                    Id = assignment.Id,
                    TaskListId = assignment.TaskListId,
                    FamilyMemberId = assignment.FamilyMemberId,
                    AssignedAt = assignment.AssignedAt,
                    CompletedAt = assignment.CompletedAt,

                    TaskName = task.NameTask,
                    TaskDescription = task.Description,
                    TaskDueDate = task.DueDate,

                    FamilyMemberName = member.Name,
                    FamilyMemberWhatsapp = member.Whatsapp
                };

            if (!string.IsNullOrWhiteSpace(filter))
            {
                var search = $"%{filter.Trim()}%";

                query = query.Where(item =>
                    EF.Functions.Like(item.TaskName!, search) ||
                    EF.Functions.Like(item.FamilyMemberName!, search));
            }

            var totalRecords = await query.CountAsync();

            var descending = sortDirection.Equals(
                "desc",
                StringComparison.OrdinalIgnoreCase);

            var orderedQuery = sortBy.ToLowerInvariant() switch
            {
                "taskname" => descending
                    ? query.OrderByDescending(x => x.TaskName)
                    : query.OrderBy(x => x.TaskName),

                "familymembername" => descending
                    ? query.OrderByDescending(x => x.FamilyMemberName)
                    : query.OrderBy(x => x.FamilyMemberName),

                "assignedat" => descending
                    ? query.OrderByDescending(x => x.AssignedAt)
                    : query.OrderBy(x => x.AssignedAt),

                "completedat" => descending
                    ? query.OrderByDescending(x => x.CompletedAt)
                    : query.OrderBy(x => x.CompletedAt),

                _ => query.OrderBy(x => x.TaskName)
            };

            var data = await orderedQuery
                .ThenBy(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (data, totalRecords);
        }

        public async Task<IEnumerable<TaskAssignmentPagedItem>> GetAllForExportAsync(
    string sortBy,
    string sortDirection,
    string? filter)
        {
            var query =
                from assignment in _context.TaskAssignments.AsNoTracking()
                join task in _context.Tasks.AsNoTracking()
                    on assignment.TaskListId equals task.Id
                join member in _context.FamilyMembers.AsNoTracking()
                    on assignment.FamilyMemberId equals member.Id
                select new TaskAssignmentPagedItem
                {
                    Id = assignment.Id,
                    TaskListId = assignment.TaskListId,
                    FamilyMemberId = assignment.FamilyMemberId,
                    AssignedAt = assignment.AssignedAt,
                    CompletedAt = assignment.CompletedAt,

                    TaskName = task.NameTask,
                    TaskDescription = task.Description,
                    TaskDueDate = task.DueDate,

                    FamilyMemberName = member.Name,
                    FamilyMemberWhatsapp = member.Whatsapp
                };

            if (!string.IsNullOrWhiteSpace(filter))
            {
                var search = $"%{filter.Trim()}%";

                query = query.Where(item =>
                    EF.Functions.Like(item.TaskName!, search) ||
                    EF.Functions.Like(item.FamilyMemberName!, search));
            }

            var descending = sortDirection.Equals(
                "desc",
                StringComparison.OrdinalIgnoreCase);

            var orderedQuery = sortBy.ToLowerInvariant() switch
            {
                "taskname" => descending
                    ? query.OrderByDescending(x => x.TaskName)
                    : query.OrderBy(x => x.TaskName),

                "familymembername" => descending
                    ? query.OrderByDescending(x => x.FamilyMemberName)
                    : query.OrderBy(x => x.FamilyMemberName),

                "assignedat" => descending
                    ? query.OrderByDescending(x => x.AssignedAt)
                    : query.OrderBy(x => x.AssignedAt),

                "completedat" => descending
                    ? query.OrderByDescending(x => x.CompletedAt)
                    : query.OrderBy(x => x.CompletedAt),

                _ => query.OrderBy(x => x.TaskName)
            };

            return await orderedQuery
                .ThenBy(x => x.Id)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskAssignment>> GetAllAsync()
        {
            return await _context.TaskAssignments.ToListAsync();
        }

        public async Task<TaskAssignment?> GetByIdAsync(Guid id)
        {
            return await _context.TaskAssignments
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<TaskAssignment>> GetByTaskIdAsync(Guid taskId)
        {
            return await _context.TaskAssignments
                .Where(x => x.TaskListId == taskId)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskAssignment>> GetByFamilyMemberIdAsync(Guid familyMemberId)
        {
            return await _context.TaskAssignments
                .Where(x => x.FamilyMemberId == familyMemberId)
                .ToListAsync();
        }

        public async Task AddAsync(TaskAssignment assignment)
        {
            await _context.TaskAssignments.AddAsync(assignment);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TaskAssignment assignment)
        {
            var existingAssignment = await _context.TaskAssignments
                .FirstOrDefaultAsync(x => x.Id == assignment.Id);

            if (existingAssignment != null)
            {
                existingAssignment.TaskListId = assignment.TaskListId;
                existingAssignment.FamilyMemberId = assignment.FamilyMemberId;
                existingAssignment.CompletedAt = assignment.CompletedAt;

                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            var assignment = await _context.TaskAssignments
                .FirstOrDefaultAsync(x => x.Id == id);

            if (assignment != null)
            {
                _context.TaskAssignments.Remove(assignment);
                await _context.SaveChangesAsync();
            }
        }
    }
}