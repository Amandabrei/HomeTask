using System.Net.Http.Json;
using HomeTask.Front.Models;
using HomeTask.Front.Models.Tasks;

namespace HomeTask.Front.Services;

public class TaskListApiService
{
    private readonly HttpClient _httpClient;

    public TaskListApiService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("HomeTaskApi");
    }

    public async Task<List<TaskListResponseModel>> GetAllAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<TaskListResponseModel>>(
            "api/TaskList") ?? [];
    }

    public async Task<PagedResponseModel<TaskListResponseModel>> GetPagedAsync(
    int page,
    int pageSize,
    string sortBy,
    string sortDirection,
    string? filter)
    {
        var url =
            $"api/TaskList/paged" +
            $"?page={page}" +
            $"&pageSize={pageSize}" +
            $"&sortBy={Uri.EscapeDataString(sortBy)}" +
            $"&sortDirection={Uri.EscapeDataString(sortDirection)}";

        if (!string.IsNullOrWhiteSpace(filter))
        {
            url += $"&filter={Uri.EscapeDataString(filter)}";
        }

        return await _httpClient.GetFromJsonAsync<
            PagedResponseModel<TaskListResponseModel>>(url)
            ?? new PagedResponseModel<TaskListResponseModel>();
    }

    public async Task<TaskListResponseModel?> GetByIdAsync(Guid id)
    {
        return await _httpClient.GetFromJsonAsync<TaskListResponseModel>(
            $"api/TaskList/{id}");
    }

    public async Task<TaskListResponseModel?> CreateAsync(
        TaskListCreateModel model)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/TaskList", model);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TaskListResponseModel>();
    }

   public async Task UpdateAsync(
        Guid id,
        TaskListUpdateModel model)
    {
        var response = await _httpClient.PutAsJsonAsync(
            $"api/TaskList/{id}", model);

        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateStatusAsync(
        Guid id,
        UpdateTaskStatusModel model)
    {
        var response = await _httpClient.PatchAsJsonAsync(
            $"api/TaskList/{id}/status", model);

        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(Guid id)
    {
        var response = await _httpClient.DeleteAsync(
            $"api/TaskList/{id}");

        response.EnsureSuccessStatusCode();
    }
}
