namespace TodoApi.DTOs;

/// <summary>
/// DTO for updating a todo item
/// </summary>
public class UpdateTodoDto
{
    public string? Title { get; set; }

    public string? Description { get; set; }

    public bool? IsCompleted { get; set; }

    public DateTime? DueDate { get; set; }

    public int? Priority { get; set; }
}
