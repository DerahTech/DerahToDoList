using ToDoList.Application.DTOs;
using ToDoList.Domain.DbEntities;


namespace ToDoList.Web.Services;

public interface ITodoApiService
{
    Task<IEnumerable<TodoItem>> GetAllAsync();
    Task<TodoItem?> GetByIdAsync(int id);
    Task CreateAsync(CreateTodoDto dto);
    Task UpdateAsync(int id, UpdateTodoDto dto);
    Task DeleteAsync(int id);
}