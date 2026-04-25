using Microsoft.EntityFrameworkCore;
using ToDoList.Application.Interfaces;
using ToDoList.Domain.DbEntities;
using ToDoList.Infrastructure.Contexts;


namespace ToDoList.Infrastructure.Repositories;

public class TodoRepository : ITodoRepository
{
    private readonly AppDbContext _db;

    public TodoRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<TodoItem>> GetAllAsync()
        => await _db.Todos.OrderByDescending(t => t.CreatedAt).ToListAsync();

    public async Task<TodoItem?> GetByIdAsync(int id)
        => await _db.Todos.FindAsync(id);

    public async Task<TodoItem> CreateAsync(TodoItem item)
    {
        _db.Todos.Add(item);
        await _db.SaveChangesAsync();
        return item;
    }

    public async Task<TodoItem?> UpdateAsync(int id, TodoItem item)
    {
        _db.Todos.Update(item);
        await _db.SaveChangesAsync();
        return item;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var item = await _db.Todos.FindAsync(id);
        if (item is null) return false;

        _db.Todos.Remove(item);
        await _db.SaveChangesAsync();
        return true;
    }
}