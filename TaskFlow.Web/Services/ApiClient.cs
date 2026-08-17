using System.Net.Http.Json;
using TaskFlow.Shared.Dtos;

namespace TaskFlow.Web.Services;

public class ApiClient
{
    private readonly HttpClient _http;

    public ApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<ProjectDto>> GetProjectsAsync() =>
        await _http.GetFromJsonAsync<List<ProjectDto>>("api/projects") ?? new();

    public async Task<ProjectDto?> GetProjectAsync(int id) =>
        await _http.GetFromJsonAsync<ProjectDto>($"api/projects/{id}");

    public async Task<ProjectDto?> CreateProjectAsync(ProjectCreateDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/projects", dto);
        return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<ProjectDto>() : null;
    }

    public async Task DeleteProjectAsync(int id) => await _http.DeleteAsync($"api/projects/{id}");

    public async Task<List<TaskItemDto>> GetTasksAsync(int? projectId = null)
    {
        var url = projectId.HasValue ? $"api/tasks?projectId={projectId}" : "api/tasks";
        return await _http.GetFromJsonAsync<List<TaskItemDto>>(url) ?? new();
    }

    public async Task<bool> CreateTaskAsync(TaskCreateDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/tasks", dto);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateTaskStatusAsync(int id, TaskStatusDto status)
    {
        var response = await _http.PatchAsJsonAsync($"api/tasks/{id}/status", new TaskStatusUpdateDto { Status = status });
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/tasks/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<DashboardStatsDto?> GetDashboardStatsAsync() =>
        await _http.GetFromJsonAsync<DashboardStatsDto>("api/dashboard/stats");
}
