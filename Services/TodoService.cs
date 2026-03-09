using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.DTOs;
using TodoApi.Models;

namespace TodoApi.Services;

/// <summary>
/// Service for managing todo items
/// </summary>
public class TodoService : ITodoService
{
    private readonly AppDbContext _context;
    private readonly ILogger<TodoService> _logger;

    public TodoService(AppDbContext context, ILogger<TodoService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<TodoItemDto>> GetAllTodosAsync()
    {
        _logger.LogInformation("Retrieving all todos");
        var todos = await _context.TodoItems
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        return todos.Select(MapToDto);
    }

    public async Task<TodoItemDto?> GetTodoByIdAsync(int id)
    {
        _logger.LogInformation("Retrieving todo with id: {Id}", id);
        var todo = await _context.TodoItems.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
        return todo == null ? null : MapToDto(todo);
    }

    public async Task<TodoItemDto> CreateTodoAsync(CreateTodoDto dto)
    {
        _logger.LogInformation("Creating new todo: {Title}", dto.Title);
        
        var todo = new TodoItem
        {
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate,
            Priority = dto.Priority,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.TodoItems.Add(todo);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Todo created with id: {Id}", todo.Id);
        return MapToDto(todo);
    }

    public async Task<TodoItemDto?> UpdateTodoAsync(int id, UpdateTodoDto dto)
    {
        _logger.LogInformation("Updating todo with id: {Id}", id);
        
        var todo = await _context.TodoItems.FirstOrDefaultAsync(t => t.Id == id);
        if (todo == null)
        {
            _logger.LogWarning("Todo with id {Id} not found", id);
            return null;
        }

        if (!string.IsNullOrEmpty(dto.Title))
            todo.Title = dto.Title;
        
        if (dto.Description != null)
            todo.Description = dto.Description;
        
        if (dto.IsCompleted.HasValue)
            todo.IsCompleted = dto.IsCompleted.Value;
        
        if (dto.DueDate.HasValue)
            todo.DueDate = dto.DueDate;
        
        if (dto.Priority.HasValue)
            todo.Priority = dto.Priority.Value;

        todo.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Todo with id {Id} updated successfully", id);
        return MapToDto(todo);
    }

    public async Task<bool> DeleteTodoAsync(int id)
    {
        _logger.LogInformation("Deleting todo with id: {Id}", id);
        
        var todo = await _context.TodoItems.FirstOrDefaultAsync(t => t.Id == id);
        if (todo == null)
        {
            _logger.LogWarning("Todo with id {Id} not found", id);
            return false;
        }

        _context.TodoItems.Remove(todo);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Todo with id {Id} deleted successfully", id);
        return true;
    }

    private static TodoItemDto MapToDto(TodoItem todo)
    {
        return new TodoItemDto
        {
            Id = todo.Id,
            Title = todo.Title,
            Description = todo.Description,
            IsCompleted = todo.IsCompleted,
            CreatedAt = todo.CreatedAt,
            UpdatedAt = todo.UpdatedAt,
            DueDate = todo.DueDate,
            Priority = todo.Priority
        };
    }
}
