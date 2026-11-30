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
            return await _context.Tasks.ToListAsync();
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

            if (existingTask != null)
            {
                existingTask.NameTask = task.NameTask;
                existingTask.Description = task.Description;
                existingTask.DueDate = task.DueDate;
                existingTask.Status = task.Status;
                existingTask.IsActive = task.IsActive;

                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            var task = await _context.Tasks
                .FirstOrDefaultAsync(x => x.Id == id);

            if (task != null)
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
            }
        }
    }
}