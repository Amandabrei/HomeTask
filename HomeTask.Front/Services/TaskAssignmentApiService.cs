using System.Net.Http.Json;
using HomeTask.Front.Models;
using HomeTask.Front.Models.TaskAssignments;

namespace HomeTask.Front.Services;

public class TaskAssignmentApiService
{
    private readonly HttpClient _httpClient;

    public TaskAssignmentApiService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("HomeTaskApi");
    }

    public async Task<List<TaskAssignmentResponseModel>> GetAllAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<TaskAssignmentResponseModel>>(
            "api/TaskAssignment") ?? [];
    }

    public async Task<PagedResponseModel<TaskAssignmentResponseModel>> GetPagedAsync(
        int page,
        int pageSize,
        string sortBy,
        string sortDirection,
        string? filter)
    {
        var url = $"api/TaskAssignment/paged" +
                  $"?page={page}" +
                  $"&pageSize={pageSize}" +
                  $"&sortBy={Uri.EscapeDataString(sortBy)}" +
                  $"&sortDirection={Uri.EscapeDataString(sortDirection)}";

        if (!string.IsNullOrWhiteSpace(filter))
        {
            url += $"&filter={Uri.EscapeDataString(filter)}";
        }

        return await _httpClient.GetFromJsonAsync<
            PagedResponseModel<TaskAssignmentResponseModel>>(url)
            ?? new PagedResponseModel<TaskAssignmentResponseModel>();
    }

    public async Task<List<TaskAssignmentResponseModel>> GetAllForExportAsync(
        string sortBy,
        string sortDirection,
        string? filter)
    {
        var url = $"api/TaskAssignment/export" +
                  $"?sortBy={Uri.EscapeDataString(sortBy)}" +
                  $"&sortDirection={Uri.EscapeDataString(sortDirection)}";

        if (!string.IsNullOrWhiteSpace(filter))
        {
            url += $"&filter={Uri.EscapeDataString(filter)}";
        }

        return await _httpClient.GetFromJsonAsync<
            List<TaskAssignmentResponseModel>>(url) ?? [];
    }

    public async Task<TaskAssignmentResponseModel?> GetByIdAsync(Guid id)
    {
        return await _httpClient.GetFromJsonAsync<TaskAssignmentResponseModel>(
            $"api/TaskAssignment/{id}");
    }

    public async Task<List<TaskAssignmentResponseModel>> GetByTaskIdAsync(Guid taskId)
    {
        return await _httpClient.GetFromJsonAsync<List<TaskAssignmentResponseModel>>(
            $"api/TaskAssignment/task/{taskId}") ?? [];
    }

    public async Task<List<TaskAssignmentResponseModel>> GetByFamilyMemberIdAsync(
        Guid familyMemberId)
    {
        return await _httpClient.GetFromJsonAsync<List<TaskAssignmentResponseModel>>(
            $"api/TaskAssignment/member/{familyMemberId}") ?? [];
    }

    public async Task<TaskAssignmentResponseModel?> CreateAsync(
        TaskAssignmentCreateModel model)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/TaskAssignment", model);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TaskAssignmentResponseModel>();
    }

    public async Task UpdateAsync(Guid id, TaskAssignmentUpdateModel model)
    {
        var response = await _httpClient.PutAsJsonAsync(
            $"api/TaskAssignment/{id}", model);

        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(Guid id)
    {
        var response = await _httpClient.DeleteAsync(
            $"api/TaskAssignment/{id}");

        response.EnsureSuccessStatusCode();
    }
}
