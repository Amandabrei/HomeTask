using System.Net;
using HomeTask.Core.Domain.Entities;
using HomeTask.Core.Models.Responses;
using HomeTask.Core.Services;
using HomeTask.Front.Models;
using HomeTask.Front.Models.TaskAssignments;

namespace HomeTask.Front.Services;

public class TaskAssignmentApiService
{
    private readonly TaskAssignmentService _assignmentService;

    public TaskAssignmentApiService(
        TaskAssignmentService assignmentService)
    {
        _assignmentService = assignmentService;
    }

    public async Task<List<TaskAssignmentResponseModel>> GetAllAsync()
    {
        var assignments = await _assignmentService.GetAllAsync();

        return assignments.Select(MapToResponse).ToList();
    }

    public async Task<PagedResponseModel<TaskAssignmentResponseModel>> GetPagedAsync(
        int page,
        int pageSize,
        string sortBy,
        string sortDirection,
        string? filter)
    {
        try
        {
            var result = await _assignmentService.GetPagedAsync(
                page,
                pageSize,
                filter,
                sortBy,
                sortDirection);

            return new PagedResponseModel<TaskAssignmentResponseModel>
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

    public async Task<List<TaskAssignmentResponseModel>> GetAllForExportAsync(
        string sortBy,
        string sortDirection,
        string? filter)
    {
        try
        {
            var assignments = await _assignmentService.GetAllForExportAsync(
                filter,
                sortBy,
                sortDirection);

            return assignments.Select(MapToResponse).ToList();
        }
        catch (ArgumentException)
        {
            throw new ApiProblemException(HttpStatusCode.BadRequest);
        }
    }

    public async Task<TaskAssignmentResponseModel?> GetByIdAsync(Guid id)
    {
        var assignment = await _assignmentService.GetByIdAsync(id);

        return assignment == null ? null : MapToResponse(assignment);
    }

    public async Task<List<TaskAssignmentResponseModel>> GetByTaskIdAsync(
        Guid taskId)
    {
        try
        {
            var assignments =
                await _assignmentService.GetByTaskIdAsync(taskId);

            return assignments.Select(MapToResponse).ToList();
        }
        catch (KeyNotFoundException)
        {
            throw new ApiProblemException(HttpStatusCode.NotFound);
        }
    }

    public async Task<List<TaskAssignmentResponseModel>> GetByFamilyMemberIdAsync(
        Guid familyMemberId)
    {
        try
        {
            var assignments =
                await _assignmentService.GetByFamilyMemberIdAsync(
                    familyMemberId);

            return assignments.Select(MapToResponse).ToList();
        }
        catch (KeyNotFoundException)
        {
            throw new ApiProblemException(HttpStatusCode.NotFound);
        }
    }

    public async Task<TaskAssignmentResponseModel?> CreateAsync(
        TaskAssignmentCreateModel model)
    {
        if (!model.DueDate.HasValue)
        {
            throw new ArgumentException(
                "A data de vencimento é obrigatória.");
        }

        var assignment = new TaskAssignment(
            model.TaskListId,
            model.FamilyMemberId,
            model.DueDate.Value);

        try
        {
            await _assignmentService.AddAsync(assignment);

            return MapToResponse(assignment);
        }
        catch (ArgumentException)
        {
            throw new ApiProblemException(HttpStatusCode.BadRequest);
        }
        catch (KeyNotFoundException)
        {
            throw new ApiProblemException(HttpStatusCode.NotFound);
        }
    }

    public async Task UpdateAsync(
        Guid id,
        TaskAssignmentUpdateModel model)
    {
        try
        {
            var assignment = await _assignmentService.GetByIdAsync(id);

            if (assignment == null)
            {
                throw new ApiProblemException(HttpStatusCode.NotFound);
            }

            assignment.TaskListId = model.TaskListId;
            assignment.FamilyMemberId = model.FamilyMemberId;
            assignment.DueDate = model.DueDate;
            assignment.Status = model.Status;

            await _assignmentService.UpdateAsync(assignment);
        }
        catch (ArgumentException)
        {
            throw new ApiProblemException(HttpStatusCode.BadRequest);
        }
        catch (KeyNotFoundException)
        {
            throw new ApiProblemException(HttpStatusCode.NotFound);
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        try
        {
            await _assignmentService.DeleteAsync(id);
        }
        catch (KeyNotFoundException)
        {
            throw new ApiProblemException(HttpStatusCode.NotFound);
        }
    }

    private static TaskAssignmentResponseModel MapToResponse(
        TaskAssignment assignment)
    {
        return new TaskAssignmentResponseModel
        {
            Id = assignment.Id,
            TaskListId = assignment.TaskListId,
            FamilyMemberId = assignment.FamilyMemberId,
            AssignedAt = assignment.AssignedAt,
            DueDate = assignment.DueDate,
            Status = assignment.Status,
            CompletedAt = assignment.CompletedAt
        };
    }

    private static TaskAssignmentResponseModel MapToResponse(
        TaskAssignmentPagedItem assignment)
    {
        return new TaskAssignmentResponseModel
        {
            Id = assignment.Id,
            TaskListId = assignment.TaskListId,
            FamilyMemberId = assignment.FamilyMemberId,
            AssignedAt = assignment.AssignedAt,
            DueDate = assignment.DueDate,
            Status = assignment.Status,
            CompletedAt = assignment.CompletedAt,
            TaskName = assignment.TaskName,
            TaskDescription = assignment.TaskDescription,
            FamilyMemberName = assignment.FamilyMemberName,
            FamilyMemberWhatsapp = assignment.FamilyMemberWhatsapp
        };
    }
}
