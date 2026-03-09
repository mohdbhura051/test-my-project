using Microsoft.AspNetCore.Mvc;
using TodoApi.DTOs;
using TodoApi.Services;

namespace TodoApi.Controllers;

/// <summary>
/// Controller for managing todo items
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    private readonly ITodoService _todoService;
    private readonly ILogger<TodoController> _logger;

    public TodoController(ITodoService todoService, ILogger<TodoController> logger)
    {
        _todoService = todoService;
        _logger = logger;
    }

    /// <summary>
    /// Get all todos
    /// </summary>
    /// <returns>List of all todo items</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TodoItemDto>>> GetAll()
    {
        var todos = await _todoService.GetAllTodosAsync();
        return Ok(todos);
    }

    /// <summary>
    /// Get a specific todo by id
    /// </summary>
    /// <param name="id">The todo id</param>
    /// <returns>The todo item if found</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TodoItemDto>> GetById(int id)
    {
        var todo = await _todoService.GetTodoByIdAsync(id);
        if (todo == null)
            return NotFound(new { message = $"Todo with id {id} not found" });

        return Ok(todo);
    }

    /// <summary>
    /// Create a new todo
    /// </summary>
    /// <param name="dto">The todo creation request</param>
    /// <returns>The created todo item</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TodoItemDto>> Create(CreateTodoDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest(new { message = "Title is required" });

        var todo = await _todoService.CreateTodoAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
    }

    /// <summary>
    /// Update an existing todo
    /// </summary>
    /// <param name="id">The todo id</param>
    /// <param name="dto">The todo update request</param>
    /// <returns>The updated todo item</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TodoItemDto>> Update(int id, UpdateTodoDto dto)
    {
        var todo = await _todoService.UpdateTodoAsync(id, dto);
        if (todo == null)
            return NotFound(new { message = $"Todo with id {id} not found" });

        return Ok(todo);
    }

    /// <summary>
    /// Delete a todo
    /// </summary>
    /// <param name="id">The todo id</param>
    /// <returns>Success message</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _todoService.DeleteTodoAsync(id);
        if (!success)
            return NotFound(new { message = $"Todo with id {id} not found" });

        return NoContent();
    }
}
