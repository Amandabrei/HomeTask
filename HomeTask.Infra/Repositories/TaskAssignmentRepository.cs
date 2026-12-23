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

        private IQueryable<TaskAssignmentPagedItem> BuildQuery()
        {
            return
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
                    DueDate = assignment.DueDate,
                    Status = assignment.Status,
                    CompletedAt = assignment.CompletedAt,

                    TaskName = task.NameTask,
                    TaskDescription = task.Description,

                    FamilyMemberName = member.Name,
                    FamilyMemberWhatsapp = member.Whatsapp
                };
        }

        private static IQueryable<TaskAssignmentPagedItem> ApplyFilter(
            IQueryable<TaskAssignmentPagedItem> query,
            string? filter)
        {
            if (!string.IsNullOrWhiteSpace(filter))
            {
                var search = $"%{filter.Trim()}%";

                query = query.Where(item =>
                    EF.Functions.Like(item.TaskName!, search) ||
                    EF.Functions.Like(item.FamilyMemberName!, search));
            }

            return query;
        }

        private static IOrderedQueryable<TaskAssignmentPagedItem> ApplySorting(
            IQueryable<TaskAssignmentPagedItem> query,
            string sortBy,
            string sortDirection)
        {
            var descending = string.Equals(
                sortDirection,
                "desc",
                StringComparison.OrdinalIgnoreCase);

            return (sortBy ?? string.Empty).ToLowerInvariant() switch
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

                "duedate" => descending
                    ? query.OrderByDescending(x => x.DueDate)
                    : query.OrderBy(x => x.DueDate),

                "status" => descending
                    ? query.OrderByDescending(x => x.Status)
                    : query.OrderBy(x => x.Status),

                "completedat" => descending
                    ? query.OrderByDescending(x => x.CompletedAt)
                    : query.OrderBy(x => x.CompletedAt),

                _ => query.OrderBy(x => x.TaskName)
            };
        }

        public async Task<(IEnumerable<TaskAssignmentPagedItem> Data, int TotalRecords)>
            GetPagedAsync(
                int page,
                int pageSize,
                string sortBy,
                string sortDirection,
                string? filter)
        {
            var query = ApplyFilter(BuildQuery(), filter);

            // A contagem considera todos os registros filtrados,
            // antes de aplicar a paginação.
            var totalRecords = await query.CountAsync();

            var orderedQuery = ApplySorting(
                query,
                sortBy,
                sortDirection);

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
            var query = ApplyFilter(BuildQuery(), filter);

            var orderedQuery = ApplySorting(
                query,
                sortBy,
                sortDirection);

            return await orderedQuery
                .ThenBy(x => x.Id)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskAssignment>> GetAllAsync()
        {
            return await _context.TaskAssignments
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<TaskAssignment?> GetByIdAsync(Guid id)
        {
            return await _context.TaskAssignments
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<TaskAssignment>> GetByTaskIdAsync(
            Guid taskId)
        {
            return await _context.TaskAssignments
                .AsNoTracking()
                .Where(x => x.TaskListId == taskId)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskAssignment>> GetByFamilyMemberIdAsync(
            Guid familyMemberId)
        {
            return await _context.TaskAssignments
                .AsNoTracking()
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

            if (existingAssignment is null)
            {
                return;
            }

            existingAssignment.TaskListId = assignment.TaskListId;
            existingAssignment.FamilyMemberId = assignment.FamilyMemberId;
            existingAssignment.DueDate = assignment.DueDate;
            existingAssignment.Status = assignment.Status;
            existingAssignment.CompletedAt = assignment.CompletedAt;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var assignment = await _context.TaskAssignments
                .FirstOrDefaultAsync(x => x.Id == id);

            if (assignment is not null)
            {
                _context.TaskAssignments.Remove(assignment);
                await _context.SaveChangesAsync();
            }
        }
    }
}