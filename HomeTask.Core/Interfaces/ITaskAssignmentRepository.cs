using HomeTask.Core.Domain.Entities;
using HomeTask.Core.Models.Responses;

namespace HomeTask.HomeTask.Core.Interfaces
{
    public interface ITaskAssignmentRepository
    {
        Task<IEnumerable<TaskAssignment>> GetAllAsync();

        Task<TaskAssignment?> GetByIdAsync(Guid id);

        Task<IEnumerable<TaskAssignment>> GetByTaskIdAsync(Guid taskId);

        Task<IEnumerable<TaskAssignment>> GetByFamilyMemberIdAsync(Guid familyMemberId);

        Task AddAsync(TaskAssignment assignment);

        Task UpdateAsync(TaskAssignment assignment);

        Task DeleteAsync(Guid id);

        Task<(IEnumerable<TaskAssignmentPagedItem> Data, int TotalRecords)>
            GetPagedAsync(
                int page,
                int pageSize,
                string sortBy,
                string sortDirection,
                string? filter);

        Task<IEnumerable<TaskAssignmentPagedItem>> GetAllForExportAsync(
            string sortBy,
            string sortDirection,
            string? filter);
    }
}
