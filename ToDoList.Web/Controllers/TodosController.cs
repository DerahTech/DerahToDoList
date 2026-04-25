using Microsoft.AspNetCore.Mvc;
using ToDoList.Application.DTOs;
using ToDoList.Web.Services;

namespace ToDoList.Web.Controllers;

public class TodosController : Controller
{
    private readonly ITodoApiService _service;

    public TodosController(ITodoApiService service)
    {
        _service = service;
    }

    // GET /Todos
    public async Task<IActionResult> Index()
    {
        var todos = await _service.GetAllAsync();
        return View(todos);
    }

    // GET /Todos/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST /Todos/Create
    [HttpPost]
    public async Task<IActionResult> Create(CreateTodoDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        await _service.CreateAsync(dto);
        return RedirectToAction(nameof(Index));
    }

    // GET /Todos/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var todo = await _service.GetByIdAsync(id);
        if (todo is null) return NotFound();

        var dto = new UpdateTodoDto
        {
            Title = todo.Title,
            Description = todo.Description,
            IsCompleted = todo.IsCompleted
        };
        ViewBag.Id = id;
        return View(dto);
    }

    // POST /Todos/Edit/5
    [HttpPost]
    public async Task<IActionResult> Edit(int id, UpdateTodoDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        await _service.UpdateAsync(id, dto);
        return RedirectToAction(nameof(Index));
    }

    // POST /Todos/Delete/5
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    // POST /Todos/Complete/5
    [HttpPost]
    public async Task<IActionResult> Complete(int id)
    {
        var todo = await _service.GetByIdAsync(id);
        if (todo is null) return NotFound();

        await _service.UpdateAsync(id, new UpdateTodoDto
        {
            IsCompleted = true
        });
        return RedirectToAction(nameof(Index));
    }
}