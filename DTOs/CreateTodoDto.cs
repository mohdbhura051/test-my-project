namespace TodoApi.DTOs;

/// <summary>
/// DTO for creating a new todo item
/// </summary>
public class CreateTodoDto
{
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    public int Priority { get; set; } = 0;
}
