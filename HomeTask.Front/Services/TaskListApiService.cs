using System.Net;
using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Core.Services;
using HomeTask.Front.Models;
using HomeTask.Front.Models.Tasks;

namespace HomeTask.Front.Services;

public class TaskListApiService
{
    private readonly TaskService _taskService;

    public TaskListApiService(TaskService taskService)
    {
        _taskService = taskService;
    }

    public async Task<List<TaskListResponseModel>> GetAllAsync()
    {
        var tasks = await _taskService.GetAllAsync();

        return tasks.Select(MapToResponse).ToList();
    }

    public async Task<PagedResponseModel<TaskListResponseModel>> GetPagedAsync(
        int page,
        int pageSize,
        string sortBy,
        string sortDirection,
        string? filter)
    {
        try
        {
            var result = await _taskService.GetPagedAsync(
                page,
                pageSize,
                sortBy,
                sortDirection,
                filter);

            return new PagedResponseModel<TaskListResponseModel>
            {
                Page = result.Page,
                PageSize = result.PageSize,
                TotalRecords = result.TotalRecords,
                TotalPages = result.TotalPages,
                Data = result.Data.Select(MapToResponse).ToList()
            };
        }
        catch (ArgumentException)
        {
            throw new ApiProblemException(HttpStatusCode.BadRequest);
        }
    }

    public async Task<TaskListResponseModel?> GetByIdAsync(Guid id)
    {
        var task = await _taskService.GetByIdAsync(id);

        return task == null ? null : MapToResponse(task);
    }

    public async Task<TaskListResponseModel?> CreateAsync(
        TaskListCreateModel model)
    {
        var task = new TaskList(
            model.NameTask,
            model.Description);

        try
        {
            await _taskService.AddAsync(task);

            return MapToResponse(task);
        }
        catch (ArgumentException)
        {
            throw new ApiProblemException(HttpStatusCode.BadRequest);
        }
    }

    public async Task UpdateAsync(Guid id, TaskListUpdateModel model)
    {
        var task = await _taskService.GetByIdAsync(id);

        if (task == null)
        {
            throw new ApiProblemException(HttpStatusCode.NotFound);
        }

        task.NameTask = model.NameTask;
        task.Description = model.Description;

        try
        {
            await _taskService.UpdateAsync(task);
        }
        catch (ArgumentException)
        {
            throw new ApiProblemException(HttpStatusCode.BadRequest);
        }
    }

    public async Task<bool> SetActiveAsync(Guid id, bool isActive)
    {
        var task = await _taskService.GetByIdAsync(id);

        if (task == null)
        {
            return false;
        }

        task.IsActive = isActive;

        try
        {
            await _taskService.UpdateAsync(task);
            return true;
        }
        catch (ArgumentException)
        {
            throw new ApiProblemException(HttpStatusCode.BadRequest);
        }
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        try
        {
            return await _taskService.DeleteAsync(id);
        }
        catch (KeyNotFoundException)
        {
            throw new ApiProblemException(HttpStatusCode.NotFound);
        }
    }

    private static TaskListResponseModel MapToResponse(TaskList task)
    {
        return new TaskListResponseModel
        {
            Id = task.Id,
            NameTask = task.NameTask,
            Description = task.Description,
            CreatedAt = task.CreatedAt,
            IsActive = task.IsActive
        };
    }
}
