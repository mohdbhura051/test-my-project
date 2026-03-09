namespace TodoApi.DTOs;

/// <summary>
/// DTO for returning a todo item
/// </summary>
public class TodoItemDto
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DueDate { get; set; }

    public int Priority { get; set; }
}
