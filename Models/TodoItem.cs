namespace TodoApi.Models;

/// <summary>
/// Represents a todo item in the system
/// </summary>
public class TodoItem
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DueDate { get; set; }

    public int Priority { get; set; } = 0; // 0=Low, 1=Medium, 2=High
}
