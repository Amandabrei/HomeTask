using HomeTask.Core.Domain.Entities;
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