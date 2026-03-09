using TodoApi.DTOs;
using TodoApi.Models;

namespace TodoApi.Services;

/// <summary>
/// Interface for todo service operations
/// </summary>
public interface ITodoService
{
    Task<IEnumerable<TodoItemDto>> GetAllTodosAsync();
    Task<TodoItemDto?> GetTodoByIdAsync(int id);
    Task<TodoItemDto> CreateTodoAsync(CreateTodoDto dto);
    Task<TodoItemDto?> UpdateTodoAsync(int id, UpdateTodoDto dto);
    Task<bool> DeleteTodoAsync(int id);
}
