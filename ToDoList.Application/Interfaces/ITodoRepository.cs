using ToDoList.Domain.DbEntities;
using ToDoList.Domain.DbEntities;

namespace ToDoList.Application.Interfaces;

public interface ITodoRepository
{
    Task<IEnumerable<TodoItem>> GetAllAsync();
    Task<TodoItem?> GetByIdAsync(int id);
    Task<TodoItem> CreateAsync(TodoItem item);
    Task<TodoItem?> UpdateAsync(int id, TodoItem item);
    Task<bool> DeleteAsync(int id);
}