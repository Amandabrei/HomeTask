using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Core.Interfaces;
using HomeTask.HomeTask.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace HomeTask.HomeTask.Infra.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly HomeTaskDbContext _context;

        public TaskRepository(HomeTaskDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskList>> GetAllAsync()
        {
            return await _context.Tasks
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<(IEnumerable<TaskList> Data, int TotalRecords)>
            GetPagedAsync(
                int page,
                int pageSize,
                string sortBy,
                string sortDirection,
                string? filter)
        {
            IQueryable<TaskList> query = _context.Tasks.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filter))
            {
                var search = $"%{filter.Trim()}%";

                query = query.Where(task =>
                    EF.Functions.Like(task.NameTask, search));
            }

            var totalRecords = await query.CountAsync();

            var descending = string.Equals(
                sortDirection,
                "desc",
                StringComparison.OrdinalIgnoreCase);

            IOrderedQueryable<TaskList> orderedQuery =
                (sortBy ?? string.Empty).ToLowerInvariant() switch
                {
                    "nametask" => descending
                        ? query.OrderByDescending(task => task.NameTask)
                        : query.OrderBy(task => task.NameTask),

                    "description" => descending
                        ? query.OrderByDescending(task => task.Description)
                        : query.OrderBy(task => task.Description),

                    "createdat" => descending
                        ? query.OrderByDescending(task => task.CreatedAt)
                        : query.OrderBy(task => task.CreatedAt),

                    "isactive" => descending
                        ? query.OrderByDescending(task => task.IsActive)
                        : query.OrderBy(task => task.IsActive),

                    _ => query.OrderBy(task => task.NameTask)
                };

            var data = await orderedQuery
                .ThenBy(task => task.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (data, totalRecords);
        }

        public async Task<TaskList?> GetByIdAsync(Guid id)
        {
            return await _context.Tasks
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task AddAsync(TaskList task)
        {
            await _context.Tasks.AddAsync(task);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TaskList task)
        {
            var existingTask = await _context.Tasks
                .FirstOrDefaultAsync(x => x.Id == task.Id);

            if (existingTask is null)
            {
                return;
            }

            existingTask.NameTask = task.NameTask;
            existingTask.Description = task.Description;
            existingTask.IsActive = task.IsActive;

            await _context.SaveChangesAsync();
        }

        public async Task<bool> HasAssignmentsAsync(Guid taskId)
        {
            return await _context.TaskAssignments
                .AnyAsync(assignment => assignment.TaskListId == taskId);
        }

        public async Task DeleteAsync(Guid id)
        {
            var task = await _context.Tasks
                .FirstOrDefaultAsync(x => x.Id == id);

            if (task is not null)
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
            }
        }
    }
}
