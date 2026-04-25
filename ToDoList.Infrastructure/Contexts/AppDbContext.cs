using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using ToDoList.Domain.DbEntities;

namespace ToDoList.Infrastructure.Contexts;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<TodoItem> Todos => Set<TodoItem>();
}
