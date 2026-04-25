using System.Text;
using System.Text.Json;
using ToDoList.Application.DTOs;
using ToDoList.Domain.DbEntities;

namespace ToDoList.Web.Services;

public class TodoApiService : ITodoApiService
{
    private readonly HttpClient _httpClient;

    public TodoApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<TodoItem>> GetAllAsync()
    {
        var response = await _httpClient.GetAsync("api/todos");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<IEnumerable<TodoItem>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new List<TodoItem>();
    }

    public async Task<TodoItem?> GetByIdAsync(int id)
    {
        var response = await _httpClient.GetAsync($"api/todos/{id}");
        if (!response.IsSuccessStatusCode) return null;
        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<TodoItem>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
    }

    public async Task CreateAsync(CreateTodoDto dto)
    {
        var json = JsonSerializer.Serialize(dto);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("api/todos", content);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateAsync(int id, UpdateTodoDto dto)
    {
        var json = JsonSerializer.Serialize(dto);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"api/todos/{id}", content);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/todos/{id}");
        response.EnsureSuccessStatusCode();
    }
}