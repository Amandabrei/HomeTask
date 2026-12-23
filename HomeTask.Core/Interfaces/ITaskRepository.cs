using HomeTask.Core.Domain.Entities;

namespace HomeTask.HomeTask.Core.Interfaces
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskList>> GetAllAsync();

        Task<TaskList?> GetByIdAsync(Guid id);

        Task AddAsync(TaskList task);

        Task UpdateAsync(TaskList task);

        Task DeleteAsync(Guid id);

        Task<bool> HasAssignmentsAsync(Guid taskId);

        Task<(IEnumerable<TaskList> Data, int TotalRecords)> GetPagedAsync(
            int page,
            int pageSize,
            string sortBy,
            string sortDirection,
            string? filter);
    }
}
