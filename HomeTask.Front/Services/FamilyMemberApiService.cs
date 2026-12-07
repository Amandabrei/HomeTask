using System.Net.Http.Json;
using HomeTask.Front.Models.FamilyMembers;

namespace HomeTask.Front.Services;

public class FamilyMemberApiService
{
    private readonly HttpClient _httpClient;

    public FamilyMemberApiService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("HomeTaskApi");
    }

    public async Task<List<FamilyMemberResponseModel>> GetAllAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<FamilyMemberResponseModel>>(
            "api/FamilyMember") ?? [];
    }

    public async Task<FamilyMemberResponseModel?> GetByIdAsync(Guid id)
    {
        return await _httpClient.GetFromJsonAsync<FamilyMemberResponseModel>(
            $"api/FamilyMember/{id}");
    }

    public async Task<FamilyMemberResponseModel?> CreateAsync(
        FamilyMemberCreateModel model)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/FamilyMember", model);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<FamilyMemberResponseModel>();
    }

    public async Task UpdateAsync(Guid id, FamilyMemberUpdateModel model)
    {
        var response = await _httpClient.PutAsJsonAsync(
            $"api/FamilyMember/{id}", model);

        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(Guid id)
    {
        var response = await _httpClient.DeleteAsync(
            $"api/FamilyMember/{id}");

        response.EnsureSuccessStatusCode();
    }
}