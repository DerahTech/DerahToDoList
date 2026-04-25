using ToDoList.Application.DTOs;
using ToDoList.Application.Interfaces;
using ToDoList.Domain.DbEntities;


namespace ToDoList.Application.Services;

public class TodoService
{
    private readonly ITodoRepository _repository;

    public TodoService(ITodoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TodoItem>> GetAllAsync()
        => await _repository.GetAllAsync();

    public async Task<TodoItem?> GetByIdAsync(int id)
        => await _repository.GetByIdAsync(id);

    public async Task<TodoItem> CreateAsync(CreateTodoDto dto)
    {
        var item = new TodoItem
        {
            Title = dto.Title,
            Description = dto.Description
        };
        return await _repository.CreateAsync(item);
    }

    public async Task<TodoItem?> UpdateAsync(int id, UpdateTodoDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null) return null;

        if (dto.Title is not null) existing.Title = dto.Title;
        if (dto.Description is not null) existing.Description = dto.Description;
        if (dto.IsCompleted.HasValue) existing.IsCompleted = dto.IsCompleted.Value;
        existing.UpdatedAt = DateTime.UtcNow;

        return await _repository.UpdateAsync(id, existing);
    }

    public async Task<bool> DeleteAsync(int id)
        => await _repository.DeleteAsync(id);
}